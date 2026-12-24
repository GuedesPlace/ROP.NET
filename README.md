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

## Erweiterungsmethoden

Alle Erweiterungsmethoden arbeiten nur mit erfolgreichen Ergebnissen. Bei einem
Fehler werden nachfolgende Operationen nicht ausgeführt und der Fehler sowie eine
vorhandene Exception werden weitergegeben.

### `Ensure`

Prüft den enthaltenen Wert gegen eine Bedingung und erzeugt bei Nichterfüllung
einen Fehler:

```csharp
var result = Result<int>.Success(10)
    .Ensure(value => value > 0, "Der Wert muss positiv sein");
```

### `ConditionalEnsure`

Prüft zuerst eine Bedingung. Nur wenn diese erfüllt ist, wird mit `Ensure` eine
zusätzliche Prüfung ausgewertet. Das ist beispielsweise sinnvoll, wenn Felder
eines Business-Objekts je nach Status unterschiedlich erforderlich sind:

```csharp
var result = Result<Order>.Success(order)
    .ConditionalEnsure(
        value => value.Status == OrderStatus.Submitted,
        value => !string.IsNullOrWhiteSpace(value.Reference),
        "Eine Referenz ist für eingereichte Aufträge erforderlich");
```

Ist die Bedingung nicht erfüllt, bleibt das Ergebnis unverändert und das
Prädikat wird nicht ausgeführt.

Die Bedingung und das Sicherungsprädikat können jeweils synchron oder asynchron
ausgeführt werden:

```csharp
var result = await Task.FromResult(Result<Order>.Success(order))
    .ConditionalEnsure(
        value => Task.FromResult(value.Status == OrderStatus.Submitted),
        value => Task.FromResult(
            !string.IsNullOrWhiteSpace(value.Reference)),
        "Eine Referenz ist für eingereichte Aufträge erforderlich");
```

### `Map`

Transformiert den erfolgreichen Wert in einen anderen Wert oder Typ:

```csharp
var result = Result<int>.Success(5)
    .Map(value => $"Ergebnis: {value * 10}");
```

### `Bind`

Verknüpft eine Operation, die selbst ein `Result<T>` zurückgibt. `Bind` eignet
sich insbesondere für Operationen, die fehlschlagen können:

```csharp
var result = Result<int>.Success(5)
    .Bind(value => value < 100
        ? Result<string>.Success(value.ToString())
        : Result<string>.Failure("Der Wert ist zu groß"));
```

### `If`

Führt eine Operation nur aus, wenn die Bedingung erfüllt ist. Bei einer nicht
erfüllten Bedingung wird dasselbe Ergebnis unverändert zurückgegeben:

```csharp
var result = Result<int>.Success(100)
    .If(
        value => value >= 100,
        value => Result<int>.Success(value * 2));
```

### `Tap`

Führt eine Nebenwirkung auf dem erfolgreichen Wert aus, ohne das Ergebnis zu
verändern:

```csharp
var result = Result<string>.Success("Gespeichert")
    .Tap(value => Console.WriteLine(value));
```

## Asynchrone Pipelines

Jede Methode unterstützt die Kombination aus einem asynchronen Ergebnis und
einem synchronen oder asynchronen Callback:

```csharp
var result = await Task.FromResult(Result<int>.Success(5))
    .Ensure(
        value => Task.FromResult(value > 0),
        "Der Wert muss positiv sein")
    .Map(value => Task.FromResult(value * 10))
    .Bind(value => Task.FromResult(
        Result<string>.Success($"Ergebnis: {value}")))
    .Tap(value =>
    {
        Console.WriteLine(value);
        return Task.CompletedTask;
    });
```

Ausnahmen in Callbacks werden nicht abgefangen. Sie werden unverändert ausgelöst.
Im Feld `Exception` gespeicherte Exceptions bleiben beim Weiterreichen eines
fehlgeschlagenen Ergebnisses erhalten.

## Lizenz

Apache-2.0. Siehe [LICENSE](LICENSE).
