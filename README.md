# JASON Compiler

A Windows Forms-based compiler for the JASON programming language, a lightweight imperative language designed for educational purposes. This project implements a complete compiler pipeline including lexical analysis (scanning), syntax analysis (parsing), and error reporting.

## Project Overview

The JASON Compiler is a desktop application built in C# using Windows Forms (.NET Framework 4.8) that demonstrates core compiler concepts including:

- **Lexical Analysis (Scanner)** - Tokenizes source code
- **Syntax Analysis (Parser)** - Builds an abstract syntax tree (AST)
- **Error Detection & Reporting** - Identifies and reports syntax and semantic errors
- **Visual Output** - Displays tokens, parse tree, and compilation results

## Features

- ✅ **Token Stream Visualization** - View all recognized tokens with their types in a data grid
- ✅ **Parse Tree Display** - Visual tree representation of the program structure
- ✅ **Error Reporting** - Comprehensive error messages for syntax violations
- ✅ **Real-time Compilation** - Immediate feedback on source code
- ✅ **User-Friendly GUI** - Clean Windows Forms interface for code input and output

## JASON Language Syntax

### Basic Structure

```
program <name> ;
declare
  <declarations>
begin
  <statements>
end.
```

### Data Types

- `integer` - Integer variable declaration
- `real` - Floating-point variable declaration
- `string` - String variable declaration

### Keywords & Statements

| Keyword | Purpose |
|---------|---------|
| `set` | Variable assignment |
| `read` | Read input |
| `write` | Output a value |
| `endl` | Output newline |
| `if...then...endif` | Conditional statement |
| `repeat...until` | Loop statement |
| `return` | Function return |
| `main` | Main function entry point |

### Operators

- **Arithmetic**: `+`, `-`, `*`, `/`, `%`
- **Comparison**: `<`, `>`, `<=`, `>=`, `==`, `!=`
- **Logical**: `&&`, `||`, `!`

## Example Program

```
program xyz ;
declare
integer x,y;
real z;
begin
set x=10;
set y=5;
write y;
write endl;
set x = y;
if x<y then
set x=10;
endif;
write x;
set x=x-1;
write endl;
write x;
end.
```

## Project Structure

### Core Components

| File | Purpose |
|------|---------|
| **Form1.cs** | Main UI window - input area, token display, parse tree view |
| **Form2.cs** | Secondary form (details TBD) |
| **Tiny_compiler.cs** | Main compiler orchestrator - coordinates scanner and parser |
| **Scanner.cs** | Lexical analyzer - tokenizes source code |
| **Parser.cs** | Syntax analyzer - builds parse tree from tokens |
| **Errors.cs** | Error handling and reporting |
| **Program.cs** | Application entry point |

### Configuration & Resources

| File | Purpose |
|------|---------|
| **App.config** | Application configuration |
| **AssemblyInfo.cs** | Assembly metadata |
| **Resources.resx** | Application resources |

## Compilation Process

1. **Input**: User enters JASON source code in the GUI text area
2. **Scanning**: `Scanner` tokenizes the input, creating a token stream
3. **Error Check**: If scanning errors exist, compilation stops
4. **Parsing**: `Parser` processes tokens to build a parse tree
5. **Output**: 
   - Token list displayed in data grid
   - Parse tree shown in tree view
   - Errors listed in error panel

## Building & Running

### Prerequisites

- Visual Studio 2022 or later (Community Edition works)
- .NET Framework 4.8 or later
- C# compiler

### Build Instructions

1. Open `JASON_Compiler.sln` in Visual Studio
2. Build the solution:
   - **Visual Studio**: Build → Build Solution (Ctrl+Shift+B)
   - **Command Line**: 
	 ```powershell
	 msbuild JASON_Compiler.sln
	 ```

### Running the Application

1. Press F5 in Visual Studio, or
2. Navigate to the build output directory and run `JASON_Compiler.exe`

## Usage

1. **Enter Code**: Paste or type JASON code in the input text box
2. **Compile**: Click the "Compile" button
3. **View Results**:
   - **Tokens Tab**: See all recognized tokens and their classifications
   - **Parse Tree Tab**: Visual representation of program structure
   - **Errors Tab**: Any compilation errors encountered

## Error Handling

The compiler detects and reports:

- **Lexical Errors**: Invalid characters, unrecognized symbols
- **Syntax Errors**: Missing keywords, incorrect structure
- **Type Errors**: Invalid type declarations
- **Semantic Errors**: Undefined variables, duplicate declarations

Each error includes line and column information for easy debugging.

## Architecture

### Token System

The `Token_class` enum defines all recognized token types:
- Reserved keywords (int, float, read, write, if, repeat, etc.)
- Identifiers and numeric constants
- Operators and delimiters

### Node-Based Parse Tree

The `Node` class represents AST nodes with:
- `Name`: Node label (statement type, expression, etc.)
- `Children`: List of child nodes

### Parser Strategy

The parser uses recursive descent parsing to:
1. Match tokens against grammar rules
2. Build hierarchical tree structure
3. Track parsing errors

## Limitations & Future Enhancements

- **Current**: Educational compiler for syntax validation only
- **Future Enhancements**:
  - Code generation (intermediate code or machine code)
  - Symbol table for semantic analysis
  - Semantic checks (type checking, scope analysis)
  - Runtime interpretation of compiled code
  - Support for functions and procedures

## Testing

Test cases are provided in `JasonTestCase.txt` and can be copied into the compiler GUI for testing.

## Requirements

- **Framework**: .NET Framework 4.8
- **Language**: C# 7.0+
- **IDE**: Visual Studio 2019 or later (optional, for development)
- **Runtime**: .NET Framework 4.8 Runtime

## License

This project is provided as-is for educational purposes.

## Author Notes

This is Milestone 2 of a compiler project demonstrating core compiler concepts through a practical implementation of the JASON language compiler.

---

**Last Updated**: 2024  
**Status**: Active Development
