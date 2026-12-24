namespace GuedesPlace.ROP.Tests;

public sealed class PipelineIntegrationTests
{
    [Fact]
    public void SyncPipeline_AllStepsSucceed_ReturnsExpectedValue()
    {
        var result = Result<int>.Success(5)
            .Ensure(v => v > 0, "Must be positive")
            .Map(v => v * 10)
            .Bind(v => Result<string>.Success($"Result: {v}"))
            .Tap(v => { _ = v; });

        Assert.True(result.IsSuccess);
        Assert.Equal("Result: 50", result.Value);
    }

    [Fact]
    public void SyncPipeline_EnsureFails_ShortCircuitsRemainingSteps()
    {
        var mapCalled = false;

        var result = Result<int>.Success(-1)
            .Ensure(v => v > 0, "Must be positive")
            .Map(v =>
            {
                mapCalled = true;
                return v * 10;
            });

        Assert.False(mapCalled);
        Assert.True(result.IsFailure);
        Assert.Equal("Must be positive", result.Error);
    }

    [Fact]
    public void SyncPipeline_BindFails_ShortCircuitsRemainingSteps()
    {
        var tapCalled = false;

        var result = Result<int>.Success(5)
            .Bind(_ => Result<string>.Failure("Bind failed"))
            .Tap(_ => tapCalled = true);

        Assert.False(tapCalled);
        Assert.True(result.IsFailure);
        Assert.Equal("Bind failed", result.Error);
    }

    [Fact]
    public async Task AsyncPipeline_AllStepsSucceed_ReturnsExpectedValue()
    {
        var result = await Result<int>.Success(5)
            .Ensure(v => Task.FromResult(v > 0), "Must be positive")
            .Map(v => Task.FromResult(v * 10))
            .Bind(v => Task.FromResult(Result<string>.Success($"Result: {v}")));

        Assert.True(result.IsSuccess);
        Assert.Equal("Result: 50", result.Value);
    }

    [Fact]
    public async Task AsyncPipeline_AsyncBindFails_ShortCircuitsRemainingSteps()
    {
        var tapCalled = false;

        var result = await Result<int>.Success(5)
            .Bind(_ => Task.FromResult(Result<string>.Failure("Bind failed")))
            .Tap(_ =>
            {
                tapCalled = true;
                return Task.CompletedTask;
            });

        Assert.False(tapCalled);
        Assert.True(result.IsFailure);
        Assert.Equal("Bind failed", result.Error);
    }

    [Fact]
    public void If_ConditionalBranching_OnlyExecutesWhenConditionMet()
    {
        var largeProcessed = false;
        var smallProcessed = false;

        Result<int>.Success(100)
            .If(v => v >= 100, v =>
            {
                largeProcessed = true;
                return Result<int>.Success(v);
            });

        Result<int>.Success(5)
            .If(v => v >= 100, v =>
            {
                smallProcessed = true;
                return Result<int>.Success(v);
            });

        Assert.True(largeProcessed);
        Assert.False(smallProcessed);
    }

    [Fact]
    public void ExceptionInPipeline_PropagatesThroughAllSubsequentSteps()
    {
        var exception = new InvalidOperationException("database unavailable");

        var result = Result<int>.FailureWithException("DB error", exception)
            .Map(v => v * 2)
            .Bind(v => Result<string>.Success(v.ToString()!))
            .Tap(_ => { });

        Assert.True(result.IsFailure);
        Assert.Equal("DB error", result.Error);
        Assert.Same(exception, result.Exception);
    }
}
