namespace DaleScript.Compiler;

public sealed class Parser
{
    private readonly List<Token> _tokens;
    private readonly string _file;
    private int _current;

    public Parser(string source, string file)
    {
        _file = file;
        _tokens = new Lexer(source, file).Lex();
    }

    public ProgramNode ParseProgram()
    {
        var statements = new List<Stmt>();
        while (!Check(TokenKind.End)) statements.Add(ParseStatement());
        return new ProgramNode(statements);
    }

    private Stmt ParseStatement()
    {
        if (Match(TokenKind.LeftBrace))
        {
            var statements = new List<Stmt>();
            while (!Check(TokenKind.RightBrace) && !Check(TokenKind.End))
                statements.Add(ParseStatement());
            Consume(TokenKind.RightBrace, "Expected '}' after block");
            return new BlockStmt(statements, Previous.Line);
        }

        if (Match(TokenKind.If))
        {
            int line = Previous.Line;
            Consume(TokenKind.LeftParen, "Expected '(' after if");
            var condition = ParseExpression();
            Consume(TokenKind.RightParen, "Expected ')' after condition");
            var then = ParseStatement();
            Stmt? otherwise = Match(TokenKind.Else) ? ParseStatement() : null;
            return new IfStmt(condition, then, otherwise, line);
        }

        if (Match(TokenKind.While))
        {
            int line = Previous.Line;
            Consume(TokenKind.LeftParen, "Expected '(' after while");
            var condition = ParseExpression();
            Consume(TokenKind.RightParen, "Expected ')' after condition");
            return new WhileStmt(condition, ParseStatement(), line);
        }

        if (Match(TokenKind.Int, TokenKind.Double, TokenKind.Bool, TokenKind.StringType))
        {
            var type = Previous.Kind switch
            {
                TokenKind.Int => "int", TokenKind.Double => "double",
                TokenKind.Bool => "bool", _ => "string"
            };
            int line = Previous.Line;
            var name = Consume(TokenKind.Identifier, "Expected variable name").Text;
            Consume(TokenKind.Colon, "Expected ':' between variable name and initial value");
            var value = ParseExpression();
            Consume(TokenKind.Semicolon, "Expected ';' after declaration");
            return new VarStmt(type, name, value, line);
        }

        if (Match(TokenKind.Let, TokenKind.Var))
        {
            int line = Previous.Line;
            var name = Consume(TokenKind.Identifier, "Expected variable name").Text;
            Consume(TokenKind.Colon, "Expected ':' between variable name and initial value");
            var value = ParseExpression();
            Consume(TokenKind.Semicolon, "Expected ';' after declaration");
            return new VarStmt(null, name, value, line);
        }

        if (Check(TokenKind.Identifier) && Peek(1).Kind == TokenKind.Colon)
        {
            var name = Advance().Text;
            int line = Previous.Line;
            Advance(); // colon
            var value = ParseExpression();
            Consume(TokenKind.Semicolon, "Expected ';' after assignment");
            return new AssignStmt(name, value, line);
        }

        if (Check(TokenKind.Identifier) && Peek(1).Kind == TokenKind.LeftParen &&
            Peek(2).Text == "MailDale")
        {
            // Deliberately not used; handled by the generic call expression below.
        }

        var expression = ParseExpression();
        Consume(TokenKind.Semicolon, "Expected ';' after expression");
        if (expression is CallPlaceholderExpr)
            throw Error("Internal parser error");
        return expression is NameExpr n && n.Name == "MailDale"
            ? new ExprStmt(expression, expression.Line)
            : expression is CallExpr call && call.Name == "MailDale" && call.Arguments.Count == 1
                ? new PrintStmt(call.Arguments[0], expression.Line)
                : new ExprStmt(expression, expression.Line);
    }

    private Expr ParseExpression() => ParseOr();
    private Expr ParseOr()
    {
        var expr = ParseAnd();
        while (Match(TokenKind.OrOr)) { var op = Previous; expr = new BinaryExpr(expr, op.Text, ParseAnd(), op.Line); }
        return expr;
    }
    private Expr ParseAnd()
    {
        var expr = ParseEquality();
        while (Match(TokenKind.AndAnd)) { var op = Previous; expr = new BinaryExpr(expr, op.Text, ParseEquality(), op.Line); }
        return expr;
    }
    private Expr ParseEquality()
    {
        var expr = ParseComparison();
        while (Match(TokenKind.EqualEqual, TokenKind.BangEqual))
        { var op = Previous; expr = new BinaryExpr(expr, op.Text, ParseComparison(), op.Line); }
        return expr;
    }
    private Expr ParseComparison()
    {
        var expr = ParseTerm();
        while (Match(TokenKind.Less, TokenKind.LessEqual, TokenKind.Greater, TokenKind.GreaterEqual))
        { var op = Previous; expr = new BinaryExpr(expr, op.Text, ParseTerm(), op.Line); }
        return expr;
    }
    private Expr ParseTerm()
    {
        var expr = ParseFactor();
        while (Match(TokenKind.Plus, TokenKind.Minus))
        { var op = Previous; expr = new BinaryExpr(expr, op.Text, ParseFactor(), op.Line); }
        return expr;
    }
    private Expr ParseFactor()
    {
        var expr = ParseUnary();
        while (Match(TokenKind.Star, TokenKind.Slash, TokenKind.Percent))
        { var op = Previous; expr = new BinaryExpr(expr, op.Text, ParseUnary(), op.Line); }
        return expr;
    }
    private Expr ParseUnary()
    {
        if (Match(TokenKind.Bang, TokenKind.Minus))
        { var op = Previous; return new UnaryExpr(op.Text, ParseUnary(), op.Line); }
        return ParsePrimary();
    }
    private Expr ParsePrimary()
    {
        if (Match(TokenKind.True)) return new LiteralExpr(true, "bool", Previous.Line);
        if (Match(TokenKind.False)) return new LiteralExpr(false, "bool", Previous.Line);
        if (Match(TokenKind.String)) return new LiteralExpr(Previous.Text, "string", Previous.Line);
        if (Match(TokenKind.Number))
        {
            var token = Previous;
            if (token.Text.StartsWith("d:"))
                return new LiteralExpr(double.Parse(token.Text[2..], System.Globalization.CultureInfo.InvariantCulture), "double", token.Line);
            return new LiteralExpr(int.Parse(token.Text[2..], System.Globalization.CultureInfo.InvariantCulture), "int", token.Line);
        }
        if (Match(TokenKind.LeftParen))
        {
            var expr = ParseExpression();
            Consume(TokenKind.RightParen, "Expected ')' after expression");
            return expr;
        }
        if (Match(TokenKind.Identifier))
        {
            var name = Previous;
            if (Match(TokenKind.LeftParen))
            {
                var args = new List<Expr>();
                if (!Check(TokenKind.RightParen))
                {
                    do { args.Add(ParseExpression()); } while (Match(TokenKind.Comma));
                }
                Consume(TokenKind.RightParen, "Expected ')' after arguments");
                return new CallExpr(name.Text, args, name.Line);
            }
            return new NameExpr(name.Text, name.Line);
        }
        throw ErrorAt(Current, "Expected expression");
    }

    private bool Match(params TokenKind[] kinds)
    {
        foreach (var kind in kinds) if (Check(kind)) { Advance(); return true; }
        return false;
    }
    private bool Check(TokenKind kind) => Current.Kind == kind;
    private Token Advance() { if (!Check(TokenKind.End)) _current++; return Previous; }
    private bool IsAtEnd => Check(TokenKind.End);
    private Token Consume(TokenKind kind, string message) =>
        Check(kind) ? Advance() : throw ErrorAt(Current, message);
    private Token Current => _tokens[_current];
    private Token Previous => _tokens[_current - 1];
    private Token Peek(int n) => _tokens[Math.Min(_current + n, _tokens.Count - 1)];
    private CompileException Error(string message) => ErrorAt(Previous, message);
    private CompileException ErrorAt(Token token, string message) =>
        new($"{_file}({token.Line},{token.Column}): {message}");
}

// Calls are kept explicit in the AST so semantic analysis can restrict built-ins.
public sealed record CallExpr(string Name, List<Expr> Arguments, int AtLine) : Expr(AtLine);
public sealed record CallPlaceholderExpr(int AtLine) : Expr(AtLine);
