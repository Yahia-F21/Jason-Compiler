# JASON Compiler

A WinForms front end for a compiler of **JASON**, a small teaching language (a variant of the classic TINY language). You paste source code into a text box, press a button, and the app scans it into tokens, prints the token table, parses the token stream and draws the parse tree. Scanning errors stop the parse.

Written in C# for .NET Framework 4.8, Windows Forms.

## Was this built here?

No. This README was written from the source, in a Linux sandbox with no .NET Framework, no Mono and no Windows. Nothing in this repo was compiled or run while writing it, so there are no screenshots or sample output below. What follows is what the code does, read from the code.

## Pipeline

```
Form1.textBox1 (source text)
      |
      v
Tiny_compiler.Start_Compiling(Code)      Tiny_compiler.cs
      |  lowercases the whole program, then
      v
scanner.scan()                            Scanner.cs
      |  fills Tiny_compiler.TokenStream and Tiny_compiler.Error_List
      v
Parser.StartParsing(TokenStream)          Parser.cs
      |  builds a Node tree, calls match() for each expected token
      v
Parser.PrintParseTree(root) -> TreeNode   shown in Form1.treeView1
```

`Form1.button1_Click` clears the output, runs the scanner, prints the token table, and only if `Tiny_compiler.Error_List` is empty does it parse and fill the tree view. `Form2` holds a second data grid view (a design leftover; the visible work happens on `Form1`).

## Structure

| File | Lines | Role |
| --- | --- | --- |
| `Scanner.cs` | 471 | Token types (`Token_class` enum), reserved-word and operator tables, the `scanner` class and `scan()` |
| `Parser.cs` | 1080 | `Node` tree class, recursive-descent `Parser` with `StartParsing`, `match`, and `PrintParseTree` (Node → `TreeNode`) |
| `Tiny_compiler.cs` | 24 | Static entry point: holds `TokenStream` and `Error_List`, runs the scanner |
| `Errors.cs` | 13 | Static `Error_List` holder |
| `Form1.cs` | 76 | The main window: source box, compile button, token grid, parse tree view |
| `Form2.cs` | 25 | Secondary window with a data grid |
| `Program.cs` | 22 | `Application.Run(new Form1())` |
| `Tiny PL _ Language description_ (1).docx` | — | The language description the compiler was written against |

## The language it scans

The scanner's reserved-word table (`Scanner.cs`, lines 92-106) accepts exactly these keywords:

`int`, `float`, `string`, `read`, `write`, `repeat`, `until`, `if`, `elseif`, `else`, `then`, `return`, `endl`, `main`, `end`

Plus identifiers, numbers and string literals, the arithmetic operators `+ - * /`, the relational operators `< > == !=` and the boolean operators `and` / `or`, and `;` as a delimiter. `Form1` lowercases the source before scanning, so the language is case-insensitive as used.

The full grammar lives in `Tiny PL _ Language description_ (1).docx`; `Parser.cs` implements it statement by statement.

## Build and run

Requires Windows and **Visual Studio 2019/2022 with the ".NET desktop development" workload** (.NET Framework 4.8 targeting pack).

```powershell
# from the repo root
msbuild JASON_Compiler.sln /p:Configuration=Release
# or open JASON_Compiler.sln in Visual Studio and press F5
```

The built executable lands in `JASON_Compiler\bin\Release\JASON_Compiler.exe`. `dotnet build` will not work: this is an old-style .NET Framework project (`ToolsVersion`, `packages`-free but WinForms designer files), not an SDK-style project.

## Known rough edges

- `Form1` mixes `Complier_Project` (scanner/parser) and `JASON_Compiler` (UI) namespaces; the scanner and parser live in `Complier_Project`.
- `Errors.cs` and `Tiny_compiler.Error_List` are two separate static lists; the parser reports into the one in `Tiny_compiler`.
- The `.docx` language description is committed alongside the code, so the grammar reference ships with the repo.
