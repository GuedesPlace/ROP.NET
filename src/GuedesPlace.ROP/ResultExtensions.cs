namespace GuedesPlace.ROP;

public static class ResultExtensions
{
    /// <summary>
    /// Führt die angegebene Funktion <paramref name="next"/> nur aus, wenn <paramref name="result"/> erfolgreich ist.
    /// Andernfalls wird das Fehlerergebnis weitergegeben.
    /// </summary>
    public static Result<TOut> Bind<TIn, TOut>(this Result<TIn> result, Func<TIn?, Result<TOut>> next)
    {
        if (!result.IsSuccess)
        {
            if (result.HasException)
            {
                return Result<TOut>.FailureWithException(result.Error, result.Exception);
            }

            return Result<TOut>.Failure(result.Error);
        }

        return next(result.Value);
    }

    /// <inheritdoc cref="Bind{TIn,TOut}(Result{TIn},Func{TIn?,Result{TOut}})"/>
    /// <remarks>Async-Überladung: <paramref name="resultTask"/> wird zuerst aufgelöst.</remarks>
    public static async Task<Result<TOut>> Bind<TIn, TOut>(this Task<Result<TIn>> resultTask, Func<TIn?, Result<TOut>> next)
    {
        var result = await resultTask;
        return result.Bind(next);
    }

    /// <inheritdoc cref="Bind{TIn,TOut}(Result{TIn},Func{TIn?,Result{TOut}})"/>
    /// <remarks>Async-Überladung: <paramref name="next"/> ist eine asynchrone Funktion.</remarks>
    public static async Task<Result<TOut>> Bind<TIn, TOut>(this Result<TIn> result, Func<TIn?, Task<Result<TOut>>> next)
    {
        if (!result.IsSuccess)
        {
            if (result.HasException)
            {
                return Result<TOut>.FailureWithException(result.Error, result.Exception);
            }

            return Result<TOut>.Failure(result.Error);
        }

        return await next(result.Value);
    }

    /// <inheritdoc cref="Bind{TIn,TOut}(Result{TIn},Func{TIn?,Result{TOut}})"/>
    /// <remarks>Async-Überladung: <paramref name="resultTask"/> wird zuerst aufgelöst und <paramref name="next"/> ist asynchron.</remarks>
    public static async Task<Result<TOut>> Bind<TIn, TOut>(this Task<Result<TIn>> resultTask, Func<TIn?, Task<Result<TOut>>> next)
    {
        var result = await resultTask;
        return await result.Bind(next);
    }

    /// <summary>
    /// Führt <paramref name="step"/> nur aus, wenn <paramref name="result"/> erfolgreich ist und die <paramref name="condition"/> für den enthaltenen Wert true ergibt.
    /// Andernfalls wird das unveränderte Ergebnis zurückgegeben.
    /// </summary>
    public static Result<T> If<T>(this Result<T> result, Func<T?, bool> condition, Func<T?, Result<T>> step)
    {
        if (!result.IsSuccess)
        {
            return result;
        }

        if (!condition(result.Value))
        {
            return result;
        }

        return step(result.Value);
    }

    /// <inheritdoc cref="If{T}(Result{T},Func{T?,bool},Func{T?,Result{T}})"/>
    /// <remarks>Async-Überladung: <paramref name="resultTask"/> wird zuerst aufgelöst.</remarks>
    public static async Task<Result<T>> If<T>(this Task<Result<T>> resultTask, Func<T?, bool> condition, Func<T?, Result<T>> step)
    {
        var result = await resultTask;
        return result.If(condition, step);
    }

    /// <inheritdoc cref="If{T}(Result{T},Func{T?,bool},Func{T?,Result{T}})"/>
    /// <remarks>Async-Überladung: <paramref name="step"/> ist eine asynchrone Funktion.</remarks>
    public static async Task<Result<T>> If<T>(this Result<T> result, Func<T?, bool> condition, Func<T?, Task<Result<T>>> step)
    {
        if (!result.IsSuccess)
        {
            return result;
        }

        if (!condition(result.Value))
        {
            return result;
        }

        return await step(result.Value);
    }

    /// <inheritdoc cref="If{T}(Result{T},Func{T?,bool},Func{T?,Result{T}})"/>
    /// <remarks>Async-Überladung: <paramref name="resultTask"/> wird zuerst aufgelöst und <paramref name="step"/> ist asynchron.</remarks>
    public static async Task<Result<T>> If<T>(this Task<Result<T>> resultTask, Func<T?, bool> condition, Func<T?, Task<Result<T>>> step)
    {
        var result = await resultTask;
        return await result.If(condition, step);
    }

    /// <summary>
    /// Transformiert den enthaltenen Wert mit <paramref name="mapper"/> und gibt ein neues <see cref="Result{TOut}"/> zurück.
    /// Bei einem Fehler wird dieser unverändert weitergegeben.
    /// </summary>
    public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn?, TOut> mapper)
    {
        if (!result.IsSuccess)
        {
            if (result.HasException)
            {
                return Result<TOut>.FailureWithException(result.Error, result.Exception);
            }

            return Result<TOut>.Failure(result.Error);
        }

        return Result<TOut>.Success(mapper(result.Value));
    }

    /// <inheritdoc cref="Map{TIn,TOut}(Result{TIn},Func{TIn?,TOut})"/>
    /// <remarks>Async-Überladung: <paramref name="resultTask"/> wird zuerst aufgelöst.</remarks>
    public static async Task<Result<TOut>> Map<TIn, TOut>(this Task<Result<TIn>> resultTask, Func<TIn?, TOut> mapper)
    {
        var result = await resultTask;
        return result.Map(mapper);
    }

    /// <inheritdoc cref="Map{TIn,TOut}(Result{TIn},Func{TIn?,TOut})"/>
    /// <remarks>Async-Überladung: <paramref name="mapper"/> ist eine asynchrone Funktion.</remarks>
    public static async Task<Result<TOut>> Map<TIn, TOut>(this Result<TIn> result, Func<TIn?, Task<TOut>> mapper)
    {
        if (!result.IsSuccess)
        {
            if (result.HasException)
            {
                return Result<TOut>.FailureWithException(result.Error, result.Exception);
            }

            return Result<TOut>.Failure(result.Error);
        }

        return Result<TOut>.Success(await mapper(result.Value));
    }

    /// <inheritdoc cref="Map{TIn,TOut}(Result{TIn},Func{TIn?,TOut})"/>
    /// <remarks>Async-Überladung: <paramref name="resultTask"/> wird zuerst aufgelöst und <paramref name="mapper"/> ist asynchron.</remarks>
    public static async Task<Result<TOut>> Map<TIn, TOut>(this Task<Result<TIn>> resultTask, Func<TIn?, Task<TOut>> mapper)
    {
        var result = await resultTask;
        return await result.Map(mapper);
    }

    /// <summary>
    /// Überprüft mit <paramref name="predicate"/>, ob der enthaltene Wert eine Bedingung erfüllt.
    /// Bei Nichterfüllung wird ein Fehler mit der angegebenen Fehlermeldung zurückgegeben.
    /// </summary>
    public static Result<T> Ensure<T>(this Result<T> result, Func<T?, bool> predicate, string error)
    {
        if (!result.IsSuccess)
        {
            return result;
        }

        if (!predicate(result.Value))
        {
            return Result<T>.Failure(error);
        }

        return result;
    }

    /// <inheritdoc cref="Ensure{T}(Result{T},Func{T?,bool},string)"/>
    /// <remarks>Async-Überladung: <paramref name="resultTask"/> wird zuerst aufgelöst.</remarks>
    public static async Task<Result<T>> Ensure<T>(this Task<Result<T>> resultTask, Func<T?, bool> predicate, string error)
    {
        var result = await resultTask;
        return result.Ensure(predicate, error);
    }

    /// <inheritdoc cref="Ensure{T}(Result{T},Func{T?,bool},string)"/>
    /// <remarks>Async-Überladung: <paramref name="predicate"/> ist eine asynchrone Funktion.</remarks>
    public static async Task<Result<T>> Ensure<T>(this Result<T> result, Func<T?, Task<bool>> predicate, string error)
    {
        if (!result.IsSuccess)
        {
            return result;
        }

        if (!await predicate(result.Value))
        {
            return Result<T>.Failure(error);
        }

        return result;
    }

    /// <inheritdoc cref="Ensure{T}(Result{T},Func{T?,bool},string)"/>
    /// <remarks>Async-Überladung: <paramref name="resultTask"/> wird zuerst aufgelöst und <paramref name="predicate"/> ist asynchron.</remarks>
    public static async Task<Result<T>> Ensure<T>(this Task<Result<T>> resultTask, Func<T?, Task<bool>> predicate, string error)
    {
        var result = await resultTask;
        return await result.Ensure(predicate, error);
    }

    /// <summary>
    /// Führt die Prüfung mit <paramref name="predicate"/> nur aus, wenn <paramref name="condition"/> für den enthaltenen Wert true ergibt.
    /// Bei Nichterfüllung der Bedingung bleibt das Ergebnis unverändert.
    /// </summary>
    public static Result<T> ConditionalEnsure<T>(
        this Result<T> result,
        Func<T?, bool> condition,
        Func<T?, bool> predicate,
        string error)
    {
        if (!result.IsSuccess)
        {
            return result;
        }

        if (!condition(result.Value))
        {
            return result;
        }

        return result.Ensure(predicate, error);
    }

    public static async Task<Result<T>> ConditionalEnsure<T>(
        this Task<Result<T>> resultTask,
        Func<T?, bool> condition,
        Func<T?, bool> predicate,
        string error)
    {
        var result = await resultTask;
        return result.ConditionalEnsure(condition, predicate, error);
    }

    public static async Task<Result<T>> ConditionalEnsure<T>(
        this Result<T> result,
        Func<T?, Task<bool>> condition,
        Func<T?, bool> predicate,
        string error)
    {
        if (!result.IsSuccess)
        {
            return result;
        }

        if (!await condition(result.Value))
        {
            return result;
        }

        return result.Ensure(predicate, error);
    }

    public static async Task<Result<T>> ConditionalEnsure<T>(
        this Task<Result<T>> resultTask,
        Func<T?, Task<bool>> condition,
        Func<T?, bool> predicate,
        string error)
    {
        var result = await resultTask;
        return await result.ConditionalEnsure(condition, predicate, error);
    }

    public static async Task<Result<T>> ConditionalEnsure<T>(
        this Result<T> result,
        Func<T?, bool> condition,
        Func<T?, Task<bool>> predicate,
        string error)
    {
        if (!result.IsSuccess)
        {
            return result;
        }

        if (!condition(result.Value))
        {
            return result;
        }

        return await result.Ensure(predicate, error);
    }

    public static async Task<Result<T>> ConditionalEnsure<T>(
        this Task<Result<T>> resultTask,
        Func<T?, bool> condition,
        Func<T?, Task<bool>> predicate,
        string error)
    {
        var result = await resultTask;
        return await result.ConditionalEnsure(condition, predicate, error);
    }

    public static async Task<Result<T>> ConditionalEnsure<T>(
        this Result<T> result,
        Func<T?, Task<bool>> condition,
        Func<T?, Task<bool>> predicate,
        string error)
    {
        if (!result.IsSuccess)
        {
            return result;
        }

        if (!await condition(result.Value))
        {
            return result;
        }

        return await result.Ensure(predicate, error);
    }

    public static async Task<Result<T>> ConditionalEnsure<T>(
        this Task<Result<T>> resultTask,
        Func<T?, Task<bool>> condition,
        Func<T?, Task<bool>> predicate,
        string error)
    {
        var result = await resultTask;
        return await result.ConditionalEnsure(condition, predicate, error);
    }

    /// <summary>
    /// Führt eine Nebenwirkung <paramref name="action"/> auf dem enthaltenen Wert aus, falls das Ergebnis erfolgreich ist.
    /// Das Ergebnis selbst bleibt unverändert erhalten.
    /// </summary>
    public static Result<T> Tap<T>(this Result<T> result, Action<T?> action)
    {
        if (!result.IsSuccess)
        {
            return result;
        }

        action(result.Value);

        return result;
    }

    /// <inheritdoc cref="Tap{T}(Result{T},Action{T?})"/>
    /// <remarks>Async-Überladung: <paramref name="resultTask"/> wird zuerst aufgelöst.</remarks>
    public static async Task<Result<T>> Tap<T>(this Task<Result<T>> resultTask, Action<T?> action)
    {
        var result = await resultTask;
        return result.Tap(action);
    }

    /// <inheritdoc cref="Tap{T}(Result{T},Action{T?})"/>
    /// <remarks>Async-Überladung: <paramref name="action"/> ist eine asynchrone Funktion.</remarks>
    public static async Task<Result<T>> Tap<T>(this Result<T> result, Func<T?, Task> action)
    {
        if (!result.IsSuccess)
        {
            return result;
        }

        await action(result.Value);

        return result;
    }

    /// <inheritdoc cref="Tap{T}(Result{T},Action{T?})"/>
    /// <remarks>Async-Überladung: <paramref name="resultTask"/> wird zuerst aufgelöst und <paramref name="action"/> ist asynchron.</remarks>
    public static async Task<Result<T>> Tap<T>(this Task<Result<T>> resultTask, Func<T?, Task> action)
    {
        var result = await resultTask;
        return await result.Tap(action);
    }
}
