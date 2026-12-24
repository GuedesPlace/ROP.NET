# ROP.NET

Leichtgewichtige Library für Railway-Oriented Programming in C#.

## Installation

```shell
dotnet add package GuedesPlace.ROP
```

## Unterstützte Frameworks

- .NET Framework 4.8
- .NET 10

## Schnellstart

```csharp
using GuedesPlace.ROP;

var result = Result<int>.Success(5)
    .Ensure(value => value > 0, "Die Zahl muss positiv sein")
    .Map(value => value * 10)
    .Bind(value => Result<string>.Success($"Ergebnis: {value}"));

if (result.IsSuccess)
{
    Console.WriteLine(result.Value);
}
else
{
    Console.WriteLine(result.Error);
}
```

Async-Pipelines werden über `Task<Result<T>>` und async Callback-Overloads unterstützt.

## Lizenz

Apache-2.0. Siehe [LICENSE](LICENSE).
