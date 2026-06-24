using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Complier_Project
{
    // =====================================================
    // NODE
    // =====================================================
    public class Node
    {
        public List<Node> Children =
            new List<Node>();

        public string Name;

        public Node(string N)
        {
            Name = N;
        }
    }

    // =====================================================
    // PARSER
    // =====================================================
    public class Parser
    {
        int InputPointer = 0;

        List<Token> TokenStream;

        public Node root;

        // =================================================
        // START PARSING
        // =================================================
        public Node StartParsing(List<Token> TokenStream)
        {
            this.InputPointer = 0;

            this.TokenStream = TokenStream;

            root = Program();

            MessageBox.Show("Parsing Finished");

            return root;
        }

        // =================================================
        // PROGRAM
        // Program -> FunctionStatements MainFunction
        // =================================================
        Node Program()
        {
            Node program =
                new Node("Program");

            // FUNCTIONS BEFORE MAIN
            while (InputPointer < TokenStream.Count &&
                  !IsMainFunction())
            {
                program.Children.Add(
                    FunctionStatement());
            }

            // MAIN FUNCTION
            if (InputPointer < TokenStream.Count)
            {
                program.Children.Add(
                    MainFunction());
            }
            else
            {
                Tiny_compiler.Error_List.Add(
                    "Parsing Error: Expected main function");
            }

            return program;
        }

        // =================================================
        // CHECK MAIN FUNCTION
        // =================================================
        bool IsMainFunction()
        {
            if (InputPointer + 1 >= TokenStream.Count)
                return false;

            return
                (TokenStream[InputPointer].token_type
                 == Token_class.Int ||
                 TokenStream[InputPointer].token_type
                 == Token_class.Float ||
                 TokenStream[InputPointer].token_type
                 == Token_class.StringKeyword)
                 &&
                 TokenStream[InputPointer + 1].token_type
                 == Token_class.main;
        }

        // =================================================
        // MAIN FUNCTION
        // =================================================
        Node MainFunction()
        {
            Node main =
                new Node("MainFunction");

            main.Children.Add(
                DataType());

            main.Children.Add(
                match(Token_class.main));

            main.Children.Add(
                match(Token_class.LParanthesis));

            main.Children.Add(
                match(Token_class.RParanthesis));

            main.Children.Add(
                FunctionBody());

            return main;
        }

        // =================================================
        // FUNCTION STATEMENT
        // =================================================
        Node FunctionStatement()
        {
            Node function =
                new Node("FunctionStatement");

            function.Children.Add(
                FunctionDeclaration());

            function.Children.Add(
                FunctionBody());

            return function;
        }

        // =================================================
        // FUNCTION DECLARATION
        // =================================================
        Node FunctionDeclaration()
        {
            Node declaration =
                new Node("FunctionDeclaration");

            declaration.Children.Add(
                DataType());

            declaration.Children.Add(
                match(Token_class.Identifiers));

            declaration.Children.Add(
                match(Token_class.LParanthesis));

            // PARAMETERS
            if (InputPointer < TokenStream.Count &&
                TokenStream[InputPointer].token_type
                != Token_class.RParanthesis)
            {
                declaration.Children.Add(
                    Parameters());
            }

            declaration.Children.Add(
                match(Token_class.RParanthesis));

            return declaration;
        }

        // =================================================
        // PARAMETERS
        // =================================================
        Node Parameters()
        {
            Node parameters =
                new Node("Parameters");

            parameters.Children.Add(
                Parameter());

            while (InputPointer < TokenStream.Count &&
                  TokenStream[InputPointer].token_type
                  == Token_class.Comma)
            {
                parameters.Children.Add(
                    match(Token_class.Comma));

                parameters.Children.Add(
                    Parameter());
            }

            return parameters;
        }

        // =================================================
        // PARAMETER
        // =================================================
        Node Parameter()
        {
            Node parameter =
                new Node("Parameter");

            parameter.Children.Add(
                DataType());

            parameter.Children.Add(
                match(Token_class.Identifiers));

            return parameter;
        }

        // =================================================
        // FUNCTION BODY
        // =================================================
        Node FunctionBody()
        {
            Node body =
                new Node("FunctionBody");

            body.Children.Add(
                match(Token_class.LBrace));

            body.Children.Add(
                Statements());

            body.Children.Add(
                ReturnStatement());

            body.Children.Add(
                match(Token_class.RBrace));

            return body;
        }

        // =================================================
        // STATEMENTS
        // =================================================
        Node Statements()
        {
            Node statements =
                new Node("Statements");

            while (InputPointer < TokenStream.Count &&
                  TokenStream[InputPointer].token_type
                  != Token_class.Return &&
                  TokenStream[InputPointer].token_type
                  != Token_class.RBrace &&
                  TokenStream[InputPointer].token_type
                  != Token_class.until &&
                  TokenStream[InputPointer].token_type
                  != Token_class.end &&
                  TokenStream[InputPointer].token_type
                  != Token_class.Else &&
                  TokenStream[InputPointer].token_type
                  != Token_class.elseif)
            {
                statements.Children.Add(
                    Statement());
            }

            return statements;
        }

        // =================================================
        // STATEMENT
        // =================================================
        Node Statement()
        {
            Node stmt =
                new Node("Statement");

            if (InputPointer >= TokenStream.Count)
            {
                Tiny_compiler.Error_List.Add(
                    "Unexpected End Of Input");
                return stmt;
            }

            Token_class current =
                TokenStream[InputPointer].token_type;

            // DECLARATION
            if (current == Token_class.Int ||
                current == Token_class.Float ||
                current == Token_class.StringKeyword)
            {
                stmt.Children.Add(
                    DeclarationStatement());
            }

            // ASSIGNMENT
            else if (current ==
                     Token_class.Identifiers)
            {
                stmt.Children.Add(
                    AssignmentStatement());
            }

            // READ
            else if (current ==
                     Token_class.read)
            {
                stmt.Children.Add(
                    ReadStatement());
            }

            // WRITE
            else if (current ==
                     Token_class.write)
            {
                stmt.Children.Add(
                    WriteStatement());
            }

            // REPEAT
            else if (current ==
                     Token_class.repeat)
            {
                stmt.Children.Add(
                    RepeatStatement());
            }

            // IF
            else if (current ==
                     Token_class.If)
            {
                stmt.Children.Add(
                    IfStatement());
            }

            else
            {
                Tiny_compiler.Error_List.Add(
                    "Invalid Statement");

                InputPointer++;
            }

            return stmt;
        }

        // =================================================
        // DECLARATION
        // =================================================
        Node DeclarationStatement()
        {
            Node declaration =
                new Node("DeclarationStatement");

            declaration.Children.Add(
                DataType());

            declaration.Children.Add(
                match(Token_class.Identifiers));

            // OPTIONAL ASSIGNMENT
            if (InputPointer < TokenStream.Count &&
                TokenStream[InputPointer].token_type
                == Token_class.assignment_operator)
            {
                declaration.Children.Add(
                    match(Token_class.assignment_operator));

                declaration.Children.Add(
                    Expression());
            }

            // MULTIPLE VARIABLES
            while (InputPointer < TokenStream.Count &&
                  TokenStream[InputPointer].token_type
                  == Token_class.Comma)
            {
                declaration.Children.Add(
                    match(Token_class.Comma));

                declaration.Children.Add(
                    match(Token_class.Identifiers));

                if (InputPointer < TokenStream.Count &&
                    TokenStream[InputPointer].token_type
                    == Token_class.assignment_operator)
                {
                    declaration.Children.Add(
                        match(Token_class.assignment_operator));

                    declaration.Children.Add(
                        Expression());
                }
            }

            declaration.Children.Add(
                match(Token_class.Semicolon));

            return declaration;
        }

        // =================================================
        // ASSIGNMENT
        // =================================================
        Node AssignmentStatement()
        {
            Node assignment =
                new Node("AssignmentStatement");

            assignment.Children.Add(
                match(Token_class.Identifiers));

            assignment.Children.Add(
                match(Token_class.assignment_operator));

            assignment.Children.Add(
                Expression());

            assignment.Children.Add(
                match(Token_class.Semicolon));

            return assignment;
        }

        // =================================================
        // READ
        // =================================================
        Node ReadStatement()
        {
            Node read =
                new Node("ReadStatement");

            read.Children.Add(
                match(Token_class.read));

            read.Children.Add(
                match(Token_class.Identifiers));

            read.Children.Add(
                match(Token_class.Semicolon));

            return read;
        }

        // =================================================
        // WRITE
        // =================================================
        Node WriteStatement()
        {
            Node write =
                new Node("WriteStatement");

            write.Children.Add(
                match(Token_class.write));

            if (InputPointer < TokenStream.Count &&
                TokenStream[InputPointer].token_type
                == Token_class.endl)
            {
                write.Children.Add(
                    match(Token_class.endl));
            }
            else if (InputPointer < TokenStream.Count)
            {
                write.Children.Add(
                    Expression());
            }

            write.Children.Add(
                match(Token_class.Semicolon));

            return write;
        }

        // =================================================
        // RETURN
        // =================================================
        Node ReturnStatement()
        {
            Node ret =
                new Node("ReturnStatement");

            ret.Children.Add(
                match(Token_class.Return));

            ret.Children.Add(
                Expression());

            ret.Children.Add(
                match(Token_class.Semicolon));

            return ret;
        }

        // =================================================
        // REPEAT
        // =================================================
        Node RepeatStatement()
        {
            Node repeat =
                new Node("RepeatStatement");

            repeat.Children.Add(
                match(Token_class.repeat));

            repeat.Children.Add(
                Statements());

            repeat.Children.Add(
                match(Token_class.until));

            repeat.Children.Add(
                ConditionStatement());

            return repeat;
        }

        // =================================================
        // IF
        // =================================================
        Node IfStatement()
        {
            Node ifstmt =
                new Node("IfStatement");

            ifstmt.Children.Add(
                match(Token_class.If));

            ifstmt.Children.Add(
                ConditionStatement());

            ifstmt.Children.Add(
                match(Token_class.then));

            ifstmt.Children.Add(
                Statements());

            // ELSEIF
            while (InputPointer < TokenStream.Count &&
                  TokenStream[InputPointer].token_type
                  == Token_class.elseif)
            {
                ifstmt.Children.Add(
                    ElseIfStatement());
            }

            // ELSE
            if (InputPointer < TokenStream.Count &&
                TokenStream[InputPointer].token_type
                == Token_class.Else)
            {
                ifstmt.Children.Add(
                    ElseStatement());
            }

            ifstmt.Children.Add(
                match(Token_class.end));

            return ifstmt;
        }

        // =================================================
        // ELSEIF
        // =================================================
        Node ElseIfStatement()
        {
            Node elseif =
                new Node("ElseIfStatement");

            elseif.Children.Add(
                match(Token_class.elseif));

            elseif.Children.Add(
                ConditionStatement());

            elseif.Children.Add(
                match(Token_class.then));

            elseif.Children.Add(
                Statements());

            return elseif;
        }

        // =================================================
        // ELSE
        // =================================================
        Node ElseStatement()
        {
            Node elsestmt =
                new Node("ElseStatement");

            elsestmt.Children.Add(
                match(Token_class.Else));

            elsestmt.Children.Add(
                Statements());

            return elsestmt;
        }

        // =================================================
        // CONDITION STATEMENT
        // =================================================
        Node ConditionStatement()
        {
            Node condition =
                new Node("ConditionStatement");

            condition.Children.Add(
                Condition());

            while (InputPointer < TokenStream.Count &&
                  (TokenStream[InputPointer].token_type
                   == Token_class.AndOP ||
                   TokenStream[InputPointer].token_type
                   == Token_class.orOP))
            {
                condition.Children.Add(
                    BooleanOperator());

                condition.Children.Add(
                    Condition());
            }

            return condition;
        }

        // =================================================
        // CONDITION
        // =================================================
        Node Condition()
        {
            Node condition =
                new Node("Condition");

            condition.Children.Add(
                match(Token_class.Identifiers));

            condition.Children.Add(
                ConditionOperator());

            condition.Children.Add(
                Term());

            return condition;
        }

        // =================================================
        // CONDITION OPERATOR
        // =================================================
        Node ConditionOperator()
        {
            Node op =
                new Node("ConditionOperator");

            if (InputPointer >= TokenStream.Count)
            {
                Tiny_compiler.Error_List.Add(
                    "Unexpected End Of Input");
                return op;
            }

            Token_class current =
                TokenStream[InputPointer].token_type;

            if (current ==
                Token_class.graterthanOP)
            {
                op.Children.Add(
                    match(Token_class.graterthanOP));
            }

            else if (current ==
                     Token_class.lessthanOP)
            {
                op.Children.Add(
                    match(Token_class.lessthanOP));
            }

            else if (current ==
                     Token_class.equalOP)
            {
                op.Children.Add(
                    match(Token_class.equalOP));
            }

            else if (current ==
                     Token_class.notequalOP)
            {
                op.Children.Add(
                    match(Token_class.notequalOP));
            }

            return op;
        }

        // =================================================
        // BOOLEAN OPERATOR
        // =================================================
        Node BooleanOperator()
        {
            Node op =
                new Node("BooleanOperator");

            if (InputPointer >= TokenStream.Count)
            {
                Tiny_compiler.Error_List.Add(
                    "Unexpected End Of Input");
                return op;
            }

            if (TokenStream[InputPointer].token_type
                == Token_class.AndOP)
            {
                op.Children.Add(
                    match(Token_class.AndOP));
            }
            else
            {
                op.Children.Add(
                    match(Token_class.orOP));
            }

            return op;
        }

        // =================================================
        // EXPRESSION
        // =================================================
        Node Expression()
        {
            Node expression =
                new Node("Expression");

            if (InputPointer >= TokenStream.Count)
            {
                Tiny_compiler.Error_List.Add(
                    "Unexpected End Of Input");
                return expression;
            }

            if (TokenStream[InputPointer].token_type
                == Token_class.StringLiteral)
            {
                expression.Children.Add(
                    match(Token_class.StringLiteral));
            }
            else
            {
                expression.Children.Add(
                    Equation());
            }

            return expression;
        }

        // =================================================
        // EQUATION
        // =================================================
        Node Equation()
        {
            Node equation =
                new Node("Equation");

            equation.Children.Add(
                Term());

            while (InputPointer < TokenStream.Count &&
                  IsArithmeticOperator(
                  TokenStream[InputPointer].token_type))
            {
                equation.Children.Add(
                    ArithmeticOperator());

                equation.Children.Add(
                    Term());
            }

            return equation;
        }

        // =================================================
        // TERM
        // =================================================
        Node Term()
        {
            Node term =
                new Node("Term");

            if (InputPointer >= TokenStream.Count)
            {
                Tiny_compiler.Error_List.Add(
                    "Unexpected End Of Input");
                return term;
            }

            Token_class current =
                TokenStream[InputPointer].token_type;

            // NUMBER
            if (current == Token_class.Number)
            {
                term.Children.Add(
                    match(Token_class.Number));
            }

            // IDENTIFIER OR FUNCTION CALL
            else if (current ==
                     Token_class.Identifiers)
            {
                if (InputPointer + 1 < TokenStream.Count &&
                    TokenStream[InputPointer + 1].token_type
                    == Token_class.LParanthesis)
                {
                    term.Children.Add(
                        FunctionCall());
                }
                else
                {
                    term.Children.Add(
                        match(Token_class.Identifiers));
                }
            }

            // ( EQUATION )
            else if (current ==
                     Token_class.LParanthesis)
            {
                term.Children.Add(
                    match(Token_class.LParanthesis));

                term.Children.Add(
                    Equation());

                term.Children.Add(
                    match(Token_class.RParanthesis));
            }

            else
            {
                Tiny_compiler.Error_List.Add(
                    "Invalid Term");

                InputPointer++;
            }

            return term;
        }

        // =================================================
        // FUNCTION CALL
        // =================================================
        Node FunctionCall()
        {
            Node call =
                new Node("FunctionCall");

            call.Children.Add(
                match(Token_class.Identifiers));

            call.Children.Add(
                match(Token_class.LParanthesis));

            if (InputPointer < TokenStream.Count &&
                TokenStream[InputPointer].token_type
                != Token_class.RParanthesis)
            {
                call.Children.Add(
                    Arguments());
            }

            call.Children.Add(
                match(Token_class.RParanthesis));

            return call;
        }

        // =================================================
        // ARGUMENTS
        // =================================================
        Node Arguments()
        {
            Node args =
                new Node("Arguments");

            args.Children.Add(
                Expression());

            while (InputPointer < TokenStream.Count &&
                  TokenStream[InputPointer].token_type
                  == Token_class.Comma)
            {
                args.Children.Add(
                    match(Token_class.Comma));

                args.Children.Add(
                    Expression());
            }

            return args;
        }

        // =================================================
        // ARITHMETIC OPERATOR
        // =================================================
        Node ArithmeticOperator()
        {
            Node op =
                new Node("ArithmeticOperator");

            Token_class current =
                TokenStream[InputPointer].token_type;

            if (current == Token_class.plusOP)
            {
                op.Children.Add(
                    match(Token_class.plusOP));
            }

            else if (current ==
                     Token_class.minusOP)
            {
                op.Children.Add(
                    match(Token_class.minusOP));
            }

            else if (current ==
                     Token_class.mulOP)
            {
                op.Children.Add(
                    match(Token_class.mulOP));
            }

            else if (current ==
                     Token_class.divOP)
            {
                op.Children.Add(
                    match(Token_class.divOP));
            }

            return op;
        }

        // =================================================
        // DATATYPE
        // =================================================
        Node DataType()
        {
            Node datatype =
                new Node("DataType");

            if (InputPointer >= TokenStream.Count)
            {
                Tiny_compiler.Error_List.Add(
                    "Unexpected End Of Input");
                return datatype;
            }

            Token_class current =
                TokenStream[InputPointer].token_type;

            if (current == Token_class.Int)
            {
                datatype.Children.Add(
                    match(Token_class.Int));
            }

            else if (current ==
                     Token_class.Float)
            {
                datatype.Children.Add(
                    match(Token_class.Float));
            }

            else if (current ==
                     Token_class.StringKeyword)
            {
                datatype.Children.Add(
                    match(Token_class.StringKeyword));
            }

            return datatype;
        }

        // =================================================
        // CHECK ARITHMETIC OPERATOR
        // =================================================
        bool IsArithmeticOperator(Token_class token)
        {
            return token == Token_class.plusOP ||
                   token == Token_class.minusOP ||
                   token == Token_class.mulOP ||
                   token == Token_class.divOP;
        }

        // =================================================
        // MATCH
        // =================================================
        public Node match(Token_class ExpectedToken)
        {
            if (InputPointer < TokenStream.Count)
            {
                if (ExpectedToken ==
                    TokenStream[InputPointer].token_type)
                {
                    Node newNode =
                        new Node(ExpectedToken.ToString());

                    InputPointer++;

                    return newNode;
                }

                else
                {
                    Tiny_compiler.Error_List.Add(
                        "Parsing Error: Expected "
                        + ExpectedToken.ToString()
                        + " and "
                        + TokenStream[InputPointer]
                        .token_type.ToString()
                        + " found");

                    InputPointer++;

                    return null;
                }
            }

            else
            {
                Tiny_compiler.Error_List.Add(
                    "Parsing Error: Expected "
                    + ExpectedToken.ToString());

                return null;
            }
        }

        // =================================================
        // PRINT TREE
        // =================================================
        public static TreeNode PrintParseTree(Node root)
        {
            TreeNode tree =
                new TreeNode("Parse Tree");

            TreeNode treeRoot =
                PrintTree(root);

            if (treeRoot != null)
                tree.Nodes.Add(treeRoot);

            return tree;
        }

        static TreeNode PrintTree(Node root)
        {
            if (root == null ||
                root.Name == null)
                return null;

            TreeNode tree =
                new TreeNode(root.Name);

            foreach (Node child in root.Children)
            {
                if (child == null)
                    continue;

                tree.Nodes.Add(
                    PrintTree(child));
            }

            return tree;
        }
    }
}