using System;
using System.Collections.Generic;

namespace Complier_Project
{
    // =====================================================
    // TOKEN TYPES
    // =====================================================
    public enum Token_class
    {
        // Reserved Keywords
        Int,
        Float,
        StringKeyword,
        read,
        write,
        repeat,
        until,
        If,
        elseif,
        Else,
        then,
        Return,
        endl,
        main,
        end,

        // Identifiers & Constants
        Identifiers,
        Number,
        StringLiteral,

        // Arithmetic Operators
        plusOP,
        minusOP,
        mulOP,
        divOP,

        // Relational Operators
        graterthanOP,
        lessthanOP,
        equalOP,
        notequalOP,

        // Boolean Operators
        AndOP,
        orOP,

        // Delimiters
        Semicolon,
        Comma,
        LParanthesis,
        RParanthesis,
        LBrace,
        RBrace,

        // Assignment Operator
        assignment_operator
    }

    // =====================================================
    // TOKEN STRUCT
    // =====================================================
    public struct Token
    {
        public string lex;
        public Token_class token_type;
    }

    // =====================================================
    // SCANNER
    // =====================================================
    public class scanner
    {
        public List<Token> Tokens =
            new List<Token>();

        Dictionary<string, Token_class> ReservedWords =
            new Dictionary<string, Token_class>();

        Dictionary<string, Token_class> Operators =
            new Dictionary<string, Token_class>();

        Token Tok = new Token();

        // =================================================
        // CONSTRUCTOR
        // =================================================
        public scanner()
        {
            // Reserved Keywords
            ReservedWords.Add("int", Token_class.Int);
            ReservedWords.Add("float", Token_class.Float);
            ReservedWords.Add("string", Token_class.StringKeyword);
            ReservedWords.Add("read", Token_class.read);
            ReservedWords.Add("write", Token_class.write);
            ReservedWords.Add("repeat", Token_class.repeat);
            ReservedWords.Add("until", Token_class.until);
            ReservedWords.Add("if", Token_class.If);
            ReservedWords.Add("elseif", Token_class.elseif);
            ReservedWords.Add("else", Token_class.Else);
            ReservedWords.Add("then", Token_class.then);
            ReservedWords.Add("return", Token_class.Return);
            ReservedWords.Add("endl", Token_class.endl);
            ReservedWords.Add("main", Token_class.main);
            ReservedWords.Add("end", Token_class.end);

            // Operators
            Operators.Add("+", Token_class.plusOP);
            Operators.Add("-", Token_class.minusOP);
            Operators.Add("*", Token_class.mulOP);
            Operators.Add("/", Token_class.divOP);

            Operators.Add(":=", Token_class.assignment_operator);

            Operators.Add("&&", Token_class.AndOP);
            Operators.Add("||", Token_class.orOP);

            Operators.Add("<", Token_class.lessthanOP);
            Operators.Add(">", Token_class.graterthanOP);
            Operators.Add("=", Token_class.equalOP);
            Operators.Add("<>", Token_class.notequalOP);

            // Delimiters
            Operators.Add(";", Token_class.Semicolon);
            Operators.Add(",", Token_class.Comma);

            Operators.Add("(", Token_class.LParanthesis);
            Operators.Add(")", Token_class.RParanthesis);

            Operators.Add("{", Token_class.LBrace);
            Operators.Add("}", Token_class.RBrace);
        }

        // =================================================
        // START SCANNING
        // =================================================
        public void StartScanning(string SourceCode)
        {
            Tokens.Clear();
            Tiny_compiler.Error_List.Clear();

            for (int i = 0; i < SourceCode.Length; i++)
            {
                char CurrentChar = SourceCode[i];

                // Ignore spaces/new lines/tabs
                if (char.IsWhiteSpace(CurrentChar))
                    continue;

                string CurrentLexeme =
                    CurrentChar.ToString();

                // =============================================
                // IDENTIFIERS & RESERVED WORDS
                // =============================================
                if (char.IsLetter(CurrentChar))
                {
                    int j = i + 1;

                    while (j < SourceCode.Length &&
                           char.IsLetterOrDigit(SourceCode[j]))
                    {
                        CurrentLexeme += SourceCode[j];
                        j++;
                    }

                    FindTokenClass(CurrentLexeme);

                    i = j - 1;
                }

                // =============================================
                // NUMBERS
                // =============================================
                else if (char.IsDigit(CurrentChar))
                {
                    int j = i + 1;

                    bool hasDot = false;
                    bool invalidIdentifier = false;

                    while (j < SourceCode.Length)
                    {
                        // digits
                        if (char.IsDigit(SourceCode[j]))
                        {
                            CurrentLexeme += SourceCode[j];
                        }

                        // decimal point
                        else if (SourceCode[j] == '.')
                        {
                            if (hasDot)
                            {
                                invalidIdentifier = true;
                            }

                            hasDot = true;
                            CurrentLexeme += SourceCode[j];
                        }

                        // invalid identifier
                        else if (char.IsLetter(SourceCode[j]))
                        {
                            invalidIdentifier = true;

                            CurrentLexeme += SourceCode[j];

                            j++;

                            while (j < SourceCode.Length &&
                                   char.IsLetterOrDigit(SourceCode[j]))
                            {
                                CurrentLexeme += SourceCode[j];
                                j++;
                            }

                            break;
                        }

                        else
                        {
                            break;
                        }

                        j++;
                    }

                    if (invalidIdentifier)
                    {
                        Tiny_compiler.Error_List.Add(
                            "Invalid Identifier: " +
                            CurrentLexeme);
                    }
                    else if (isConstant(CurrentLexeme))
                    {
                        Tok.lex = CurrentLexeme;
                        Tok.token_type =
                            Token_class.Number;

                        Tokens.Add(Tok);
                    }
                    else
                    {
                        Tiny_compiler.Error_List.Add(
                            "Invalid Number: " +
                            CurrentLexeme);
                    }

                    i = j - 1;
                }

                // =============================================
                // COMMENTS
                // =============================================
                else if (i + 1 < SourceCode.Length &&
                         SourceCode[i] == '/' &&
                         SourceCode[i + 1] == '*')
                {
                    int j = i + 2;

                    bool closed = false;

                    while (j + 1 < SourceCode.Length)
                    {
                        if (SourceCode[j] == '*' &&
                            SourceCode[j + 1] == '/')
                        {
                            closed = true;
                            break;
                        }

                        j++;
                    }

                    if (!closed)
                    {
                        Tiny_compiler.Error_List.Add(
                            "Lexical Error: Unclosed Comment");

                        return;
                    }

                    i = j + 1;
                }

                // =============================================
                // STRINGS
                // =============================================
                else if (CurrentChar == '"')
                {
                    int j = i + 1;

                    string text = "";

                    bool closed = false;

                    while (j < SourceCode.Length)
                    {
                        if (SourceCode[j] == '"')
                        {
                            closed = true;
                            break;
                        }

                        text += SourceCode[j];
                        j++;
                    }

                    if (!closed)
                    {
                        Tiny_compiler.Error_List.Add(
                            "Lexical Error: Unclosed String");

                        return;
                    }

                    Tok.lex = text;
                    Tok.token_type =
                        Token_class.StringLiteral;

                    Tokens.Add(Tok);

                    i = j;
                }

                // =============================================
                // TWO CHARACTER OPERATORS
                // =============================================
                else if (i + 1 < SourceCode.Length &&
                         Operators.ContainsKey(
                             CurrentLexeme +
                             SourceCode[i + 1]))
                {
                    string op =
                        CurrentLexeme +
                        SourceCode[i + 1];

                    FindTokenClass(op);

                    i++;
                }

                // =============================================
                // SINGLE CHARACTER TOKENS
                // =============================================
                else if (Operators.ContainsKey(CurrentLexeme))
                {
                    FindTokenClass(CurrentLexeme);
                }

                // =============================================
                // INVALID TOKENS
                // =============================================
                else
                {
                    Tiny_compiler.Error_List.Add(
                        "Unidentified Token: " +
                        CurrentLexeme);
                }
            }

            Tiny_compiler.TokenStream = Tokens;
        }

        // =================================================
        // TOKEN CLASSIFICATION
        // =================================================
        void FindTokenClass(string Lex)
        {
            Tok.lex = Lex;

            // Reserved Word
            if (ReservedWords.ContainsKey(Lex))
            {
                Tok.token_type =
                    ReservedWords[Lex];

                Tokens.Add(Tok);
            }

            // Identifier
            else if (isIdentifier(Lex))
            {
                Tok.token_type =
                    Token_class.Identifiers;

                Tokens.Add(Tok);
            }

            // Operator
            else if (Operators.ContainsKey(Lex))
            {
                Tok.token_type =
                    Operators[Lex];

                Tokens.Add(Tok);
            }

            // Number
            else if (isConstant(Lex))
            {
                Tok.token_type =
                    Token_class.Number;

                Tokens.Add(Tok);
            }

            // Invalid Token
            else
            {
                Tiny_compiler.Error_List.Add(
                    "Unidentified Token: " + Lex);
            }
        }

        // =================================================
        // IDENTIFIER CHECK
        // =================================================
        bool isIdentifier(string lex)
        {
            if (string.IsNullOrEmpty(lex))
                return false;

            // first char must be letter
            if (!char.IsLetter(lex[0]))
                return false;

            // remaining chars
            for (int i = 1; i < lex.Length; i++)
            {
                if (!char.IsLetterOrDigit(lex[i]))
                    return false;
            }

            return true;
        }

        // =================================================
        // NUMBER CHECK
        // =================================================
        bool isConstant(string lex)
        {
            if (string.IsNullOrEmpty(lex))
                return false;

            bool hasDot = false;

            for (int i = 0; i < lex.Length; i++)
            {
                if (lex[i] == '.')
                {
                    if (hasDot)
                        return false;

                    hasDot = true;
                }
                else if (!char.IsDigit(lex[i]))
                {
                    return false;
                }
            }

            // reject only dot
            if (lex == ".")
                return false;

            return true;
        }
    }
}