using System;
using System.Collections.Generic;

namespace Compiler_project
{
    public class Parser
    {
        private List<Token> _tokens;
        private int _pos = 0;
        public bool Success { get; private set; } = true;
        public string ErrorMsg { get; private set; } = "";

        public Parser(List<Token> tokens)
        {
            _tokens = tokens;
        }

        private Token Current()
        {
            if (_pos < _tokens.Count) return _tokens[_pos];
            return new Token(TokenType.EOF, "EOF", -1);
        }

        private Token Consume()
        {
            Token t = Current();
            if (_pos < _tokens.Count) _pos++;
            return t;
        }

        private Token Match(TokenType t)
        {
            if (Current().Type == t)
            {
                return Consume();
            }
            SyntaxError($"Expected '{t}' but got '{Current().Value}'");
            return new Token(t, "", -1);
        }

        private bool Check(TokenType t)
        {
            return Current().Type == t;
        }

        private bool AtEnd()
        {
            return Check(TokenType.EOF);
        }

        private void SyntaxError(string msg)
        {
            Success = false;
            ErrorMsg = $"Syntax Error at position {Current().Position}: {msg}";
            throw new Exception(ErrorMsg);
        }

        private bool IsRelOp(TokenType t)
        {
            return t == TokenType.LessThan || t == TokenType.LessEqual ||
                   t == TokenType.GreaterThan || t == TokenType.GreaterEqual ||
                   t == TokenType.Equal || t == TokenType.NotEqual;
        }

        private bool IsFirstOfStmt()
        {
            TokenType t = Current().Type;
            return t == TokenType.Identifier || t == TokenType.KeywordIF || t == TokenType.KeywordWHILE || t == TokenType.LBrace;
        }

        public ParseNode Parse()
        {
            try
            {
                var root = ParseProgram();
                if (!AtEnd())
                {
                    SyntaxError($"Unexpected token '{Current().Value}' after program end");
                }
                return root;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // Program -> StmtList
        private ParseNode ParseProgram()
        {
            var node = new ParseNode("Program");
            node.AddChild(ParseStmtList());
            return node;
        }

        // StmtList -> Stmt StmtList | ε
        private ParseNode ParseStmtList()
        {
            var node = new ParseNode("StmtList");
            while (!AtEnd() && Current().Type != TokenType.RBrace && IsFirstOfStmt())
            {
                node.AddChild(ParseStmt());
            }
            if (node.Children.Count == 0)
            {
                node.AddChild(new ParseNode("ε"));
            }
            return node;
        }

        // Stmt -> id = Expr ; | IF ( LogicExpr ) Stmt | WHILE ( LogicExpr ) { StmtList } | { StmtList }
        private ParseNode ParseStmt()
        {
            var node = new ParseNode("Stmt");

            if (Check(TokenType.Identifier))
            {
                Token id = Consume();
                node.AddChild(new ParseNode($"id:{id.Value}"));
                Match(TokenType.Assign);
                node.AddChild(new ParseNode("="));
                node.AddChild(ParseExpr());
                Match(TokenType.Semicolon);
                node.AddChild(new ParseNode(";"));
            }
            else if (Check(TokenType.KeywordIF))
            {
                Consume();
                node.AddChild(new ParseNode("IF"));
                Match(TokenType.LParen);
                node.AddChild(new ParseNode("("));
                node.AddChild(ParseLogicExpr());
                Match(TokenType.RParen);
                node.AddChild(new ParseNode(")"));
                node.AddChild(ParseStmt());
            }
            else if (Check(TokenType.KeywordWHILE))
            {
                Consume();
                node.AddChild(new ParseNode("WHILE"));
                Match(TokenType.LParen);
                node.AddChild(new ParseNode("("));
                node.AddChild(ParseLogicExpr());
                Match(TokenType.RParen);
                node.AddChild(new ParseNode(")"));
                Match(TokenType.LBrace);
                node.AddChild(new ParseNode("{"));
                node.AddChild(ParseStmtList());
                Match(TokenType.RBrace);
                node.AddChild(new ParseNode("}"));
            }
            else if (Check(TokenType.LBrace))
            {
                Consume();
                node.AddChild(new ParseNode("{"));
                node.AddChild(ParseStmtList());
                Match(TokenType.RBrace);
                node.AddChild(new ParseNode("}"));
            }
            else
            {
                SyntaxError($"Expected statement (id, IF, WHILE, or '{{') but got '{Current().Value}'");
            }
            return node;
        }

        // Expr -> Term ExprPrime
        private ParseNode ParseExpr()
        {
            var node = new ParseNode("Expr");
            node.AddChild(ParseTerm());
            return ParseExprPrime(node);
        }

        // ExprPrime -> + Term ExprPrime | - Term ExprPrime | ε
        private ParseNode ParseExprPrime(ParseNode parent)
        {
            if (Check(TokenType.Plus) || Check(TokenType.Minus))
            {
                var node = new ParseNode("Expr");
                node.AddChild(parent);
                Token op = Consume();
                node.AddChild(new ParseNode(op.Value));
                node.AddChild(ParseTerm());
                return ParseExprPrime(node);
            }
            return parent; // ε
        }

        // Term -> Factor TermPrime
        private ParseNode ParseTerm()
        {
            var node = new ParseNode("Term");
            node.AddChild(ParseFactor());
            return ParseTermPrime(node);
        }

        // TermPrime -> * Factor TermPrime | / Factor TermPrime | ε
        private ParseNode ParseTermPrime(ParseNode parent)
        {
            if (Check(TokenType.Multiply) || Check(TokenType.Divide))
            {
                var node = new ParseNode("Term");
                node.AddChild(parent);
                Token op = Consume();
                node.AddChild(new ParseNode(op.Value));
                node.AddChild(ParseFactor());
                return ParseTermPrime(node);
            }
            return parent;
        }

        // Factor -> number | id | ( Expr )
        private ParseNode ParseFactor()
        {
            var node = new ParseNode("Factor");

            if (Check(TokenType.Integer) || Check(TokenType.Real))
            {
                Token num = Consume();
                node.AddChild(new ParseNode($"num:{num.Value}"));
            }
            else if (Check(TokenType.Identifier))
            {
                Token id = Consume();
                node.AddChild(new ParseNode($"id:{id.Value}"));
            }
            else if (Check(TokenType.LParen))
            {
                Consume();
                node.AddChild(new ParseNode("("));
                node.AddChild(ParseExpr());
                Match(TokenType.RParen);
                node.AddChild(new ParseNode(")"));
            }
            else
            {
                SyntaxError($"Expected number, identifier, or '(' in expression, got '{Current().Value}'");
            }
            return node;
        }

        // LogicExpr -> Expr RelOp Expr
        private ParseNode ParseLogicExpr()
        {
            var node = new ParseNode("LogicExpr");
            node.AddChild(ParseExpr());
            node.AddChild(ParseRelOp());
            node.AddChild(ParseExpr());
            return node;
        }

        // RelOp
        private ParseNode ParseRelOp()
        {
            if (!IsRelOp(Current().Type))
            {
                SyntaxError($"Expected relational operator, got '{Current().Value}'");
            }
            Token op = Consume();
            return new ParseNode($"relop:{op.Value}");
        }
    }
}
