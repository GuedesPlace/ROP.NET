namespace GuedesPlace.ROP.Tests;

public sealed class ResultEdgeCaseTests
{
    [Fact]
    public void Tap_OnSuccess_ReturnsSameInstance()
    {
        var source = Result<int>.Success(42);

        var result = source.Tap(_ => { });

        Assert.Same(source, result);
    }

    [Fact]
    public void Tap_OnFailure_ReturnsSameInstance()
    {
        var source = Result<int>.Failure("error");

        var result = source.Tap(_ => { });

        Assert.Same(source, result);
    }

    [Fact]
    public void Ensure_OnFailure_ReturnsSameInstance()
    {
        var source = Result<int>.Failure("error");

        var result = source.Ensure(_ => false, "new error");

        Assert.Same(source, result);
    }

    [Fact]
    public void If_OnFailure_ReturnsSameInstance()
    {
        var source = Result<int>.Failure("error");

        var result = source.If(_ => true, v => Result<int>.Success(v * 2));

        Assert.Same(source, result);
    }

    [Fact]
    public void If_OnSuccess_ConditionFalse_ReturnsSameInstance()
    {
        var source = Result<int>.Success(1);

        var result = source.If(_ => false, v => Result<int>.Success(v * 2));

        Assert.Same(source, result);
    }

    [Fact]
    public void Ensure_Chained_FirstFailureMessageWins()
    {
        var result = Result<int>.Success(5)
            .Ensure(_ => false, "erster Fehler")
            .Ensure(_ => false, "zweiter Fehler");

        Assert.True(result.IsFailure);
        Assert.Equal("erster Fehler", result.Error);
    }

    [Fact]
    public void Ensure_Chained_SuccessAfterFailureIsNeverEvaluated()
    {
        var secondPredicateCalled = false;

        Result<int>.Success(5)
            .Ensure(_ => false, "erster Fehler")
            .Ensure(_ =>
            {
                secondPredicateCalled = true;
                return true;
            }, "zweiter");

        Assert.False(secondPredicateCalled);
    }

    [Fact]
    public void Bind_ThrowingCallback_PropagatesExceptionUnchanged()
    {
        var source = Result<int>.Success(1);
        var shouldThrow = true;

        Assert.Throws<InvalidOperationException>(() =>
            source.Bind(v => shouldThrow
                ? throw new InvalidOperationException("boom")
                : Result<string>.Success("")));
    }

    [Fact]
    public void Map_ThrowingMapper_PropagatesExceptionUnchanged()
    {
        var source = Result<int>.Success(1);
        var shouldThrow = true;

        Assert.Throws<InvalidOperationException>(() =>
            source.Map(v => shouldThrow
                ? throw new InvalidOperationException("boom")
                : ""));
    }

    [Fact]
    public void Tap_ThrowingAction_PropagatesExceptionUnchanged()
    {
        var source = Result<int>.Success(1);

        Assert.Throws<ArgumentException>(() =>
            source.Tap(new Action<int>(v => throw new ArgumentException("tap boom"))));
    }

    [Fact]
    public void Ensure_ThrowingPredicate_PropagatesExceptionUnchanged()
    {
        var source = Result<int>.Success(1);
        var shouldThrow = true;

        Assert.Throws<DivideByZeroException>(() =>
            source.Ensure(v => shouldThrow
                ? throw new DivideByZeroException()
                : false, "error"));
    }

    [Fact]
    public void Success_WithNullReferenceType_IsValidSuccessResult()
    {
        var result = Result<string?>.Success(null);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    [Fact]
    public void Map_MappingToNull_ProducesSuccessWithNullValue()
    {
        var source = Result<int>.Success(42);

        var result = source.Map(_ => (string?)null);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    [Fact]
    public void Bind_ChainedTypeConversions_PreserveErrorAcrossAllSteps()
    {
        var result = Result<int>.Failure("ursprünglicher Fehler")
            .Bind(v => Result<string>.Success(v.ToString()))
            .Bind(v => Result<double>.Success(double.Parse(v!)))
            .Map(v => (int)v);

        Assert.True(result.IsFailure);
        Assert.Equal("ursprünglicher Fehler", result.Error);
    }
}
