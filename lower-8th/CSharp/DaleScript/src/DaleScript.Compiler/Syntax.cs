namespace DaleScript.Compiler;

public sealed class CompileException(string message) : Exception(message);

public enum TokenKind
{
    End, Identifier, Number, String,
    Let, Var, Int, Double, Bool, StringType, True, False,
    If, Else, While,
    LeftParen, RightParen, LeftBrace, RightBrace, Semicolon, Colon, Comma,
    Plus, Minus, Star, Slash, Percent, Bang,
    EqualEqual, BangEqual, Less, LessEqual, Greater, GreaterEqual,
    AndAnd, OrOr, Assign
}

public sealed record Token(TokenKind Kind, string Text, int Line, int Column);

public abstract record Expr(int Line);
public sealed record LiteralExpr(object Value, string Type, int AtLine) : Expr(AtLine);
public sealed record NameExpr(string Name, int AtLine) : Expr(AtLine);
public sealed record UnaryExpr(string Op, Expr Operand, int AtLine) : Expr(AtLine);
public sealed record BinaryExpr(Expr Left, string Op, Expr Right, int AtLine) : Expr(AtLine);

public abstract record Stmt(int Line);
public sealed record BlockStmt(List<Stmt> Statements, int AtLine) : Stmt(AtLine);
public sealed record VarStmt(string? DeclaredType, string Name, Expr Value, int AtLine) : Stmt(AtLine);
public sealed record AssignStmt(string Name, Expr Value, int AtLine) : Stmt(AtLine);
public sealed record PrintStmt(Expr Value, int AtLine) : Stmt(AtLine);
public sealed record ExprStmt(Expr Value, int AtLine) : Stmt(AtLine);
public sealed record IfStmt(Expr Condition, Stmt Then, Stmt? Else, int AtLine) : Stmt(AtLine);
public sealed record WhileStmt(Expr Condition, Stmt Body, int AtLine) : Stmt(AtLine);
public sealed record ProgramNode(List<Stmt> Statements);
