using System.Reflection;
using DaleScript.Runtime;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace DaleScript.Compiler;

public sealed class CilCompiler
{
    private ModuleDefinition _module = null!;
    private ILProcessor _il = null!;
    private MethodDefinition _main = null!;

    private readonly Dictionary<string, Variable> _variables =
        new(StringComparer.Ordinal);

    private sealed record Variable(
        TypeReference Type,
        VariableDefinition Local);

    public void Compile(ProgramNode program, string outputPath)
    {
        string fullOutput = Path.GetFullPath(outputPath);

        Directory.CreateDirectory(
            Path.GetDirectoryName(fullOutput)!);

        var assembly = AssemblyDefinition.CreateAssembly(
            new AssemblyNameDefinition(
                Path.GetFileNameWithoutExtension(fullOutput),
                new Version(1, 0, 0, 0)),
            Path.GetFileNameWithoutExtension(fullOutput),
            ModuleKind.Console);

        _module = assembly.MainModule;
        _module.RuntimeVersion = "v4.0.30319";

        var programType = new TypeDefinition(
            "DaleScript.Generated",
            "Program",
            Mono.Cecil.TypeAttributes.Public |
            Mono.Cecil.TypeAttributes.Abstract |
            Mono.Cecil.TypeAttributes.Sealed |
            Mono.Cecil.TypeAttributes.BeforeFieldInit,
            _module.TypeSystem.Object);

        _module.Types.Add(programType);

        _main = new MethodDefinition(
            "Main",
            Mono.Cecil.MethodAttributes.Public |
            Mono.Cecil.MethodAttributes.Static |
            Mono.Cecil.MethodAttributes.HideBySig,
            _module.TypeSystem.Void);

        programType.Methods.Add(_main);

        // The entry point belongs to the assembly, not MethodDefinition.
        assembly.EntryPoint = _main;

        _main.Body.InitLocals = true;

        _il = _main.Body.GetILProcessor();

        _variables.Clear();

        foreach (var statement in program.Statements)
            EmitStatement(statement);

        _il.Append(Instruction.Create(OpCodes.Ret));

        assembly.Write(fullOutput);

        WriteRuntimeConfig(fullOutput);

        string runtimePath = typeof(DaleRuntime).Assembly.Location;

        string runtimeTarget = Path.Combine(
            Path.GetDirectoryName(fullOutput)!,
            "DaleScript.Runtime.dll");

        if (!Path.GetFullPath(runtimePath).Equals(
                Path.GetFullPath(runtimeTarget),
                StringComparison.OrdinalIgnoreCase))
        {
            File.Copy(runtimePath, runtimeTarget, true);
        }
    }

    // ------------------------------------------------------------
    // Statements
    // ------------------------------------------------------------

    private void EmitStatement(Stmt statement)
    {
        switch (statement)
        {
            case BlockStmt block:
            {
                foreach (var child in block.Statements)
                    EmitStatement(child);

                break;
            }

            case VarStmt declaration:
            {
                if (_variables.ContainsKey(declaration.Name))
                {
                    throw Error(
                        declaration.Line,
                        $"Variable '{declaration.Name}' is already declared.");
                }

                string valueType = InferType(declaration.Value);

                TypeReference declaredType =
                    declaration.DeclaredType is null
                        ? ResolveType(valueType)
                        : ResolveType(declaration.DeclaredType);

                EnsureAssignable(
                    declaredType,
                    valueType,
                    declaration.Line);

                var local = new VariableDefinition(declaredType);

                _main.Body.Variables.Add(local);

                _variables.Add(
                    declaration.Name,
                    new Variable(declaredType, local));

                EmitExpression(declaration.Value);

                ConvertIfNeeded(valueType, declaredType);

                _il.Append(Instruction.Create(OpCodes.Stloc, local));

                break;
            }

            case AssignStmt assignment:
            {
                if (!_variables.TryGetValue(
                        assignment.Name,
                        out var variable))
                {
                    throw Error(
                        assignment.Line,
                        $"Unknown variable '{assignment.Name}'.");
                }

                string valueType = InferType(assignment.Value);

                EnsureAssignable(
                    variable.Type,
                    valueType,
                    assignment.Line);

                EmitExpression(assignment.Value);

                ConvertIfNeeded(valueType, variable.Type);

                _il.Append(
                    Instruction.Create(OpCodes.Stloc, variable.Local));

                break;
            }

            case PrintStmt print:
            {
                EmitPrint(print.Value);
                break;
            }

            case ExprStmt expression:
            {
                string type = InferType(expression.Value);

                EmitExpression(expression.Value);

                if (type != "void")
                    _il.Append(Instruction.Create(OpCodes.Pop));

                break;
            }

            case IfStmt conditional:
            {
                RequireType(
                    conditional.Condition,
                    "bool",
                    conditional.Line);

                var elseLabel = Instruction.Create(OpCodes.Nop);
                var endLabel = Instruction.Create(OpCodes.Nop);

                EmitExpression(conditional.Condition);

                _il.Append(
                    Instruction.Create(OpCodes.Brfalse, elseLabel));

                EmitStatement(conditional.Then);

                if (conditional.Else is not null)
                {
                    _il.Append(
                        Instruction.Create(OpCodes.Br, endLabel));

                    _il.Append(elseLabel);

                    EmitStatement(conditional.Else);

                    _il.Append(endLabel);
                }
                else
                {
                    _il.Append(elseLabel);
                }

                break;
            }

            case WhileStmt loop:
            {
                var start = Instruction.Create(OpCodes.Nop);
                var end = Instruction.Create(OpCodes.Nop);

                _il.Append(start);

                RequireType(
                    loop.Condition,
                    "bool",
                    loop.Line);

                EmitExpression(loop.Condition);

                _il.Append(
                    Instruction.Create(OpCodes.Brfalse, end));

                EmitStatement(loop.Body);

                _il.Append(
                    Instruction.Create(OpCodes.Br, start));

                _il.Append(end);

                break;
            }

            default:
                throw Error(statement.Line, "Unsupported statement.");
        }
    }

    private void EmitPrint(Expr expression)
    {
        string type = InferType(expression);

        EmitExpression(expression);

        if (type is "int" or "double" or "bool")
        {
            _il.Append(
                Instruction.Create(
                    OpCodes.Box,
                    ResolveType(type)));
        }

        var method = typeof(DaleRuntime).GetMethod(
            nameof(DaleRuntime.MailDale),
            BindingFlags.Public | BindingFlags.Static)!;

        _il.Append(
            Instruction.Create(
                OpCodes.Call,
                _module.ImportReference(method)));
    }

    // ------------------------------------------------------------
    // Type inference
    // ------------------------------------------------------------

    private string InferType(Expr expression)
    {
        return expression switch
        {
            LiteralExpr literal => literal.Type,

            NameExpr name when
                _variables.TryGetValue(name.Name, out var variable)
                    => TypeName(variable.Type),

            NameExpr name => throw Error(
                name.Line,
                $"Unknown variable '{name.Name}'."),

            UnaryExpr unary when unary.Op == "!"
                => RequireAndReturn(
                    unary.Operand,
                    "bool",
                    unary.Line,
                    "bool"),

            UnaryExpr unary
                => RequireNumeric(unary.Operand, unary.Line),

            BinaryExpr binary
                => InferBinary(binary),

            CallExpr call
                when call.Name == "MailDale" &&
                     call.Arguments.Count == 1
                    => "void",

            CallExpr call => throw Error(
                call.Line,
                $"Unknown function or invalid call '{call.Name}'."),

            _ => throw Error(
                expression.Line,
                "Unsupported expression.")
        };
    }

    private string InferBinary(BinaryExpr binary)
    {
        string left = InferType(binary.Left);
        string right = InferType(binary.Right);

        switch (binary.Op)
        {
            case "+":
                if (left == "string" || right == "string")
                    return "string";

                return NumericResult(left, right, binary.Line);

            case "-" or "*" or "/" or "%":
                return NumericResult(left, right, binary.Line);

            case "<" or "<=" or ">" or ">=":
                NumericResult(left, right, binary.Line);
                return "bool";

            case "==" or "!=":
                if (left != right &&
                    !(IsNumeric(left) && IsNumeric(right)))
                {
                    throw Error(
                        binary.Line,
                        $"Cannot compare {left} with {right}.");
                }

                return "bool";

            case "&&" or "||":
                if (left != "bool" || right != "bool")
                {
                    throw Error(
                        binary.Line,
                        "Logical operators require bool operands.");
                }

                return "bool";

            default:
                throw Error(
                    binary.Line,
                    $"Unknown operator '{binary.Op}'.");
        }
    }

    // ------------------------------------------------------------
    // Expression generation
    // ------------------------------------------------------------

    private void EmitExpression(Expr expression)
    {
        switch (expression)
        {
            case LiteralExpr literal:
            {
                switch (literal.Type)
                {
                    case "int":
                        EmitInt((int)literal.Value);
                        break;

                    case "double":
                        _il.Append(
                            Instruction.Create(
                                OpCodes.Ldc_R8,
                                (double)literal.Value));
                        break;

                    case "bool":
                        _il.Append(
                            Instruction.Create(
                                (bool)literal.Value
                                    ? OpCodes.Ldc_I4_1
                                    : OpCodes.Ldc_I4_0));
                        break;

                    case "string":
                        _il.Append(
                            Instruction.Create(
                                OpCodes.Ldstr,
                                (string)literal.Value));
                        break;

                    default:
                        throw Error(
                            literal.Line,
                            $"Unsupported literal type '{literal.Type}'.");
                }

                break;
            }

            case NameExpr name:
            {
                if (!_variables.TryGetValue(
                        name.Name,
                        out var variable))
                {
                    throw Error(
                        name.Line,
                        $"Unknown variable '{name.Name}'.");
                }

                _il.Append(
                    Instruction.Create(OpCodes.Ldloc, variable.Local));

                break;
            }

            case UnaryExpr unary:
            {
                EmitExpression(unary.Operand);

                if (unary.Op == "!")
                {
                    _il.Append(
                        Instruction.Create(OpCodes.Ldc_I4_0));

                    _il.Append(
                        Instruction.Create(OpCodes.Ceq));
                }
                else
                {
                    _il.Append(
                        Instruction.Create(OpCodes.Neg));
                }

                break;
            }

            case BinaryExpr binary:
                EmitBinary(binary);
                break;

            case CallExpr call
                when call.Name == "MailDale" &&
                     call.Arguments.Count == 1:
            {
                EmitPrint(call.Arguments[0]);
                break;
            }

            case CallExpr call:
                throw Error(
                    call.Line,
                    $"Unknown function '{call.Name}'.");

            default:
                throw Error(
                    expression.Line,
                    "Unsupported expression.");
        }
    }

    private void EmitBinary(BinaryExpr binary)
    {
        string leftType = InferType(binary.Left);
        string rightType = InferType(binary.Right);

        // Short-circuit logical operators.
        if (binary.Op is "&&" or "||")
        {
            EmitLogical(binary);
            return;
        }

        // String concatenation.
        if (binary.Op == "+" &&
            (leftType == "string" || rightType == "string"))
        {
            EmitStringConcat(binary);
            return;
        }

        // String equality.
        if (leftType == "string" && rightType == "string")
        {
            EmitStringComparison(binary);
            return;
        }

        // Convert mixed numeric operands to double.
        bool useDouble =
            leftType == "double" || rightType == "double";

        EmitExpression(binary.Left);

        if (useDouble && leftType == "int")
            _il.Append(Instruction.Create(OpCodes.Conv_R8));

        EmitExpression(binary.Right);

        if (useDouble && rightType == "int")
            _il.Append(Instruction.Create(OpCodes.Conv_R8));

        switch (binary.Op)
        {
            case "+":
                _il.Append(Instruction.Create(OpCodes.Add));
                break;

            case "-":
                _il.Append(Instruction.Create(OpCodes.Sub));
                break;

            case "*":
                _il.Append(Instruction.Create(OpCodes.Mul));
                break;

            case "/":
                _il.Append(Instruction.Create(OpCodes.Div));
                break;

            case "%":
                _il.Append(Instruction.Create(OpCodes.Rem));
                break;

            case "==":
                _il.Append(Instruction.Create(OpCodes.Ceq));
                break;

            case "!=":
                _il.Append(Instruction.Create(OpCodes.Ceq));
                InvertBoolean();
                break;

            case "<":
                _il.Append(Instruction.Create(OpCodes.Clt));
                break;

            case ">":
                _il.Append(Instruction.Create(OpCodes.Cgt));
                break;

            case "<=":
                _il.Append(Instruction.Create(OpCodes.Cgt));
                InvertBoolean();
                break;

            case ">=":
                _il.Append(Instruction.Create(OpCodes.Clt));
                InvertBoolean();
                break;

            default:
                throw Error(
                    binary.Line,
                    $"Unsupported operator '{binary.Op}'.");
        }
    }

    private void EmitStringConcat(BinaryExpr binary)
    {
        string leftType = InferType(binary.Left);
        string rightType = InferType(binary.Right);

        EmitExpression(binary.Left);
        BoxIfNecessary(leftType);

        EmitExpression(binary.Right);
        BoxIfNecessary(rightType);

        var concat = typeof(string).GetMethod(
            nameof(string.Concat),
            new[] { typeof(object), typeof(object) })!;

        _il.Append(
            Instruction.Create(
                OpCodes.Call,
                _module.ImportReference(concat)));
    }

    private void EmitStringComparison(BinaryExpr binary)
    {
        if (binary.Op is not "==" and not "!=")
        {
            throw Error(
                binary.Line,
                "String values only support == and != comparisons.");
        }

        EmitExpression(binary.Left);
        EmitExpression(binary.Right);

        var equals = typeof(string).GetMethod(
            nameof(string.Equals),
            new[]
            {
                typeof(string),
                typeof(string),
                typeof(StringComparison)
            })!;

        _il.Append(
            Instruction.Create(
                OpCodes.Ldc_I4,
                (int)StringComparison.Ordinal));

        // Stack order needs to be: string, string, StringComparison.
        // The call is emitted after the third argument.
        // Reorder by using the three-argument overload directly.
        _il.Append(
            Instruction.Create(
                OpCodes.Call,
                _module.ImportReference(equals)));

        if (binary.Op == "!=")
            InvertBoolean();
    }

    private void EmitLogical(BinaryExpr binary)
    {
        var shortCircuit = Instruction.Create(OpCodes.Nop);
        var end = Instruction.Create(OpCodes.Nop);

        EmitExpression(binary.Left);

        if (binary.Op == "&&")
        {
            _il.Append(
                Instruction.Create(OpCodes.Brfalse, shortCircuit));
        }
        else
        {
            _il.Append(
                Instruction.Create(OpCodes.Brtrue, shortCircuit));
        }

        EmitExpression(binary.Right);

        _il.Append(
            Instruction.Create(OpCodes.Br, end));

        _il.Append(shortCircuit);

        _il.Append(
            Instruction.Create(
                binary.Op == "&&"
                    ? OpCodes.Ldc_I4_0
                    : OpCodes.Ldc_I4_1));

        _il.Append(end);
    }

    private void BoxIfNecessary(string type)
    {
        if (type is "int" or "double" or "bool")
        {
            _il.Append(
                Instruction.Create(
                    OpCodes.Box,
                    ResolveType(type)));
        }
    }

    private void InvertBoolean()
    {
        _il.Append(
            Instruction.Create(OpCodes.Ldc_I4_0));

        _il.Append(
            Instruction.Create(OpCodes.Ceq));
    }

    // ------------------------------------------------------------
    // Types and conversions
    // ------------------------------------------------------------

    private void EmitInt(int value)
    {
        _il.Append(
            Instruction.Create(OpCodes.Ldc_I4, value));
    }

    private void ConvertIfNeeded(
        string from,
        TypeReference to)
    {
        if (from == "int" && TypeName(to) == "double")
        {
            _il.Append(
                Instruction.Create(OpCodes.Conv_R8));
        }
    }

    private TypeReference ResolveType(string name)
    {
        return name switch
        {
            "int" => _module.TypeSystem.Int32,
            "double" => _module.TypeSystem.Double,
            "bool" => _module.TypeSystem.Boolean,
            "string" => _module.TypeSystem.String,

            _ => throw new InvalidOperationException(
                $"Unknown type '{name}'.")
        };
    }

    private static string TypeName(TypeReference type)
    {
        return type.MetadataType switch
        {
            MetadataType.Int32 => "int",
            MetadataType.Double => "double",
            MetadataType.Boolean => "bool",
            MetadataType.String => "string",

            _ => "object"
        };
    }

    private static bool IsNumeric(string type)
    {
        return type is "int" or "double";
    }

    private string NumericResult(
        string left,
        string right,
        int line)
    {
        if (!IsNumeric(left) || !IsNumeric(right))
        {
            throw Error(
                line,
                $"Expected numeric operands, got {left} and {right}.");
        }

        return left == "double" || right == "double"
            ? "double"
            : "int";
    }

    private string RequireNumeric(Expr expression, int line)
    {
        string type = InferType(expression);

        if (!IsNumeric(type))
        {
            throw Error(
                line,
                $"Expected numeric expression, got {type}.");
        }

        return type;
    }

    private string RequireAndReturn(
        Expr expression,
        string expected,
        int line,
        string result)
    {
        RequireType(expression, expected, line);
        return result;
    }

    private void RequireType(
        Expr expression,
        string expected,
        int line)
    {
        string actual = InferType(expression);

        if (actual != expected)
        {
            throw Error(
                line,
                $"Expected {expected}, got {actual}.");
        }
    }

    private void EnsureAssignable(
        TypeReference target,
        string source,
        int line)
    {
        string targetType = TypeName(target);

        if (targetType != source &&
            !(targetType == "double" && source == "int"))
        {
            throw Error(
                line,
                $"Cannot assign {source} to {targetType}.");
        }
    }

    private CompileException Error(int line, string message)
    {
        return new CompileException($"Line {line}: {message}");
    }

    // ------------------------------------------------------------
    // Runtime configuration
    // ------------------------------------------------------------

    private void WriteRuntimeConfig(string output)
    {
        string runtimeConfig = Path.ChangeExtension(
            output,
            ".runtimeconfig.json");

        File.WriteAllText(
            runtimeConfig,
            """
            {
              "runtimeOptions": {
                "tfm": "net10.0",
                "framework": {
                  "name": "Microsoft.NETCore.App",
                  "version": "10.0.0"
                }
              }
            }
            """);
    }
}