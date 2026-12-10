namespace DaleScript.Compiler;

public sealed class Lexer(string source, string fileName)
{
    private int _position;
    private int _line = 1;
    private int _column = 1;

    private char Current =>
        _position < source.Length ? source[_position] : '\0';

    private char Peek(int offset) =>
        _position + offset < source.Length
            ? source[_position + offset]
            : '\0';

    public List<Token> Lex()
    {
        var tokens = new List<Token>();

        while (Current != '\0')
        {
            if (char.IsWhiteSpace(Current))
            {
                Advance();
                continue;
            }

            if (Current == '/' && Peek(1) == '/')
            {
                while (Current != '\n' && Current != '\0')
                    Advance();

                continue;
            }

            int line = _line;
            int column = _column;

            if (char.IsLetter(Current) || Current == '_')
            {
                int start = _position;

                while (char.IsLetterOrDigit(Current) || Current == '_')
                    Advance();

                string word = source[start.._position];

                tokens.Add(new Token(
                    Keyword(word),
                    word,
                    line,
                    column));

                continue;
            }

            if (char.IsDigit(Current))
            {
                int start = _position;
                bool floating = false;

                while (char.IsDigit(Current))
                    Advance();

                if (Current == '.' && char.IsDigit(Peek(1)))
                {
                    floating = true;
                    Advance();

                    while (char.IsDigit(Current))
                        Advance();
                }

                string number = source[start.._position];

                tokens.Add(new Token(
                    TokenKind.Number,
                    (floating ? "d:" : "i:") + number,
                    line,
                    column));

                continue;
            }

            if (Current == '"')
            {
                Advance();

                var value = new System.Text.StringBuilder();

                while (Current != '"' && Current != '\0')
                {
                    if (Current == '\\')
                    {
                        Advance();

                        value.Append(Current switch
                        {
                            'n' => '\n',
                            'r' => '\r',
                            't' => '\t',
                            '"' => '"',
                            '\\' => '\\',
                            _ => Current
                        });

                        if (Current != '\0')
                            Advance();
                    }
                    else
                    {
                        value.Append(Current);
                        Advance();
                    }
                }

                if (Current != '"')
                    throw Error("Unterminated string literal", line, column);

                Advance();

                tokens.Add(new Token(
                    TokenKind.String,
                    value.ToString(),
                    line,
                    column));

                continue;
            }

            var kind = Current switch
            {
                '(' => TokenKind.LeftParen,
                ')' => TokenKind.RightParen,
                '{' => TokenKind.LeftBrace,
                '}' => TokenKind.RightBrace,

                ';' => TokenKind.Semicolon,
                ':' => TokenKind.Colon,
                ',' => TokenKind.Comma,

                '+' => TokenKind.Plus,
                '-' => TokenKind.Minus,
                '*' => TokenKind.Star,
                '/' => TokenKind.Slash,
                '%' => TokenKind.Percent,

                '!' when Peek(1) == '=' => TokenKind.BangEqual,
                '!' => TokenKind.Bang,

                '=' when Peek(1) == '=' => TokenKind.EqualEqual,
                '=' => TokenKind.Assign,

                '<' when Peek(1) == '=' => TokenKind.LessEqual,
                '<' => TokenKind.Less,

                '>' when Peek(1) == '=' => TokenKind.GreaterEqual,
                '>' => TokenKind.Greater,

                '&' when Peek(1) == '&' => TokenKind.AndAnd,
                '|' when Peek(1) == '|' => TokenKind.OrOr,

                _ => throw Error(
                    $"Unexpected character '{Current}'",
                    line,
                    column)
            };

            bool twoCharacters = kind is
                TokenKind.BangEqual or
                TokenKind.EqualEqual or
                TokenKind.LessEqual or
                TokenKind.GreaterEqual or
                TokenKind.AndAnd or
                TokenKind.OrOr;

            int width = twoCharacters ? 2 : 1;
            string text = source.Substring(_position, width);

            for (int i = 0; i < width; i++)
                Advance();

            tokens.Add(new Token(kind, text, line, column));
        }

        tokens.Add(new Token(
            TokenKind.End,
            "",
            _line,
            _column));

        return tokens;
    }

    private void Advance()
    {
        if (Current == '\n')
        {
            _line++;
            _column = 1;
        }
        else
        {
            _column++;
        }

        _position++;
    }

    private CompileException Error(
        string message,
        int line,
        int column)
    {
        return new CompileException(
            $"{fileName}({line},{column}): {message}");
    }

    private static TokenKind Keyword(string word) => word switch
    {
        "let" => TokenKind.Let,
        "var" => TokenKind.Var,

        "int" => TokenKind.Int,
        "double" => TokenKind.Double,
        "bool" => TokenKind.Bool,
        "string" => TokenKind.StringType,

        "true" => TokenKind.True,
        "false" => TokenKind.False,

        "if" => TokenKind.If,
        "else" => TokenKind.Else,
        "while" => TokenKind.While,

        _ => TokenKind.Identifier
    };
}