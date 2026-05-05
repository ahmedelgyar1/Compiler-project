namespace Compiler_project
{
    public enum TokenType
    {
        // Literals
        Integer,
        Real,
        
        // Identifiers / Keywords
        Identifier,
        KeywordIF,
        KeywordWHILE,
        
        // Operators
        Assign,       // =
        Plus,         // +
        Minus,        // -
        Multiply,     // *
        Divide,       // /
        
        // Relational
        LessThan,     // <
        LessEqual,    // <=
        GreaterThan,  // >
        GreaterEqual, // >=
        Equal,        // ==
        NotEqual,     // !=
        
        // Symbols
        LParen,       // (
        RParen,       // )
        LBrace,       // {
        RBrace,       // }
        Semicolon,    // ;
        
        // Special
        EOF,
        Unknown
    }
}
