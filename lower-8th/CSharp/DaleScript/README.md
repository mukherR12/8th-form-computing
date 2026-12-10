# DaleScript

A small statically typed language with JavaScript-like control flow and a CIL backend for .NET 10.

## Requirements
- .NET 10 SDK
- NuGet access on first build (Mono.Cecil is restored automatically)

## Build
```sh
dotnet build DaleScript.sln -c Release
```

## Compile and run
```sh
dotnet run --project src/DaleScript.Compiler -- examples/hello.dale -o out/hello.dll
dotnet out/hello.dll
```

The compiler emits a real .NET assembly containing CIL. `DaleScript.Runtime.dll` is copied beside the output assembly.

## DaleScript syntax

```js
int score: 32;
string greeting: "Hello";
bool passed: score > 20;

score: score + 10;

if (passed) {
    MailDale(greeting);
} else {
    MailDale("Try again");
}

int i: 0;
while (i < 3) {
    MailDale(i);
    i: i + 1;
}
```

- Typed declarations use `type name: expression;`.
- `name: expression;` assigns to an existing variable.
- `var name: expression;` infers the type.
- Statements end with semicolons, except block statements.
- `MailDale(value)` prints values.
- Operators: `+ - * / %`, comparisons, `== !=`, `&& ||`, unary `- !`.
- Types in this first version: `int`, `double`, `bool`, `string`.
- `if` / `else` and `while` are supported.
- `//` starts a line comment.

## Collection formatting

The runtime's `DaleFormatter` recursively formats arrays, lists, dictionaries and other `IEnumerable` values. Strings are treated as strings, not enumerables. For example, a `List<int>` is rendered as `[1, 2, 3]`, and dictionaries as `{key: value}`.

The first language version intentionally keeps collection construction and .NET interop out of the parser. The formatter is already usable from C# libraries and is the planned basis for future DaleScript collection literals and .NET interop.

## Current limitations
This is an initial compiler: no functions, classes, imports, arrays/lists in the language, `for`, exceptions, nullable types, or user-defined types yet. Variables are method-local and statically typed. Numeric promotion supports `int` to `double` in mixed arithmetic and comparisons.
