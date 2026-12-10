using DaleScript.Compiler;

if (args.Length == 0 || args[0] is "-h" or "--help")
{
    Console.WriteLine("DaleScript compiler (.NET 10)");
    Console.WriteLine("Usage: dalescript <input.ds> [-o output.dll]");
    return;
}

var input = Path.GetFullPath(args[0]);
if (!File.Exists(input))
{
    Console.Error.WriteLine($"Input file not found: {input}");
    Environment.ExitCode = 1;
    return;
}

var outputArg = Array.IndexOf(args, "-o");
var output = outputArg >= 0 && outputArg + 1 < args.Length
    ? Path.GetFullPath(args[outputArg + 1])
    : Path.ChangeExtension(input, ".dll");

try
{
    var source = File.ReadAllText(input);
    var program = new Parser(source, input).ParseProgram();
    new CilCompiler().Compile(program, output);
    Console.WriteLine($"Compiled {Path.GetFileName(input)} -> {output}");
}
catch (CompileException ex)
{
    Console.Error.WriteLine(ex.Message);
    Environment.ExitCode = 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Compiler error: {ex.Message}");
    Environment.ExitCode = 1;
}
