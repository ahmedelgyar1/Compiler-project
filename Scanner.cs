using System;
using System.Collections.Generic;

namespace Compiler_project
{
    public class LexEntry
    {
        public string TokenValue { get; set; }
        public string TokenType { get; set; }
        public int Position { get; set; }
    }

    public class Scanner
    {
        private string _src;
        private int _pos = 0;
        
        public List<LexEntry> LexTable { get; private set; }
        public List<string> Errors { get; private set; }

        private static readonly Dictionary<string, TokenType> Keywords = new Dictionary<string, TokenType>(StringComparer.OrdinalIgnoreCase)
        {
            { "if", TokenType.KeywordIF },
            { "while", TokenType.KeywordWHILE }
        };

        public Scanner(string src)
        {
            _src = src ?? "";
            LexTable = new List<LexEntry>();
            Errors = new List<string>();
        }

        private char Peek()
        {
            return AtEnd() ? '\0' : _src[_pos];
        }

        private char Advance()
        {
            return _src[_pos++];
        }

        private bool AtEnd()
        {
            return _pos >= _src.Length;
        }

        private void SkipWhitespace()
        {
            while (!AtEnd() && char.IsWhiteSpace(Peek()))
            {
                Advance();
            }
        }

        private Token ReadNumber()
        {
            int start = _pos;
            bool isFloat = false;

            while (!AtEnd() && char.IsDigit(Peek())) Advance();

            if (!AtEnd() && Peek() == '.')
            {
                isFloat = true;
                Advance();
                while (!AtEnd() && char.IsDigit(Peek())) Advance();
            }

            if (!AtEnd() && (Peek() == 'E' || Peek() == 'e'))
            {
                isFloat = true;
                Advance();
                if (!AtEnd() && (Peek() == '+' || Peek() == '-')) Advance();
                while (!AtEnd() && char.IsDigit(Peek())) Advance();
            }

            string val = _src.Substring(start, _pos - start);
            return new Token(isFloat ? TokenType.Real : TokenType.Integer, val, start);
        }

        private Token ReadIdentOrKeyword()
        {
            int start = _pos;
            while (!AtEnd() && (char.IsLetterOrDigit(Peek()) || Peek() == '_'))
            {
                Advance();
            }

            string val = _src.Substring(start, _pos - start);
            TokenType type = Keywords.ContainsKey(val) ? Keywords[val] : TokenType.Identifier;
            return new Token(type, val, start);
        }

        private Token ReadRelop()
        {
            int start = _pos;
            char c = Advance();

            if (c == '<')
            {
                if (!AtEnd() && Peek() == '=') { Advance(); return new Token(TokenType.LessEqual, "<=", start); }
                return new Token(TokenType.LessThan, "<", start);
            }
            if (c == '>')
            {
                if (!AtEnd() && Peek() == '=') { Advance(); return new Token(TokenType.GreaterEqual, ">=", start); }
                return new Token(TokenType.GreaterThan, ">", start);
            }
            if (c == '=')
            {
                if (!AtEnd() && Peek() == '=') { Advance(); return new Token(TokenType.Equal, "==", start); }
                return new Token(TokenType.Assign, "=", start);
            }
            if (c == '!')
            {
                if (!AtEnd() && Peek() == '=') { Advance(); return new Token(TokenType.NotEqual, "!=", start); }
            }
            
            return new Token(TokenType.Unknown, c.ToString(), start);
        }

        private Token ReadSingle(TokenType t, string val)
        {
            int s = _pos++;
            return new Token(t, val, s);
        }

        public List<Token> Tokenize()
        {
            List<Token> tokens = new List<Token>();
            LexTable.Clear();
            Errors.Clear();

            while (true)
            {
                SkipWhitespace();
                if (AtEnd()) break;

                char c = Peek();
                Token tok = new Token(TokenType.Unknown, "", _pos);

                if (char.IsDigit(c))
                {
                    tok = ReadNumber();
                }
                else if (char.IsLetter(c) || c == '_')
                {
                    tok = ReadIdentOrKeyword();
                }
                else if (c == '<' || c == '>' || c == '=' || c == '!')
                {
                    tok = ReadRelop();
                }
                else
                {
                    switch (c)
                    {
                        case '+': tok = ReadSingle(TokenType.Plus, "+"); break;
                        case '-': tok = ReadSingle(TokenType.Minus, "-"); break;
                        case '*': tok = ReadSingle(TokenType.Multiply, "*"); break;
                        case '/': tok = ReadSingle(TokenType.Divide, "/"); break;
                        case '(': tok = ReadSingle(TokenType.LParen, "("); break;
                        case ')': tok = ReadSingle(TokenType.RParen, ")"); break;
                        case '{': tok = ReadSingle(TokenType.LBrace, "{"); break;
                        case '}': tok = ReadSingle(TokenType.RBrace, "}"); break;
                        case ';': tok = ReadSingle(TokenType.Semicolon, ";"); break;
                        default:
                            Errors.Add($"Unknown character '{c}' at position {_pos}");
                            Advance();
                            continue;
                    }
                }

                if (tok.Type == TokenType.Unknown)
                {
                    Errors.Add($"Unrecognised token '{tok.Value}' at position {tok.Position}");
                    continue;
                }

                tokens.Add(tok);
                LexTable.Add(new LexEntry { TokenValue = tok.Value, TokenType = tok.GetTypeName(), Position = tok.Position });
            }

            Token eof = new Token(TokenType.EOF, "EOF", _pos);
            tokens.Add(eof);
            LexTable.Add(new LexEntry { TokenValue = "EOF", TokenType = "EOF", Position = _pos });
            return tokens;
        }
    }
}
