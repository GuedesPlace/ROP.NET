namespace GuedesPlace.ROP.Tests;

public sealed class EnsureExtensionsTests
{
    // --- Sync: Result<T> + sync predicate ---

    [Fact]
    public void Ensure_OnSuccess_PredicateTrue_ReturnsSameResult()
    {
        var source = Result<int>.Success(10);

        var result = source.Ensure(v => v > 0, "must be positive");

        Assert.True(result.IsSuccess);
        Assert.Equal(10, result.Value);
    }

    [Fact]
    public void Ensure_OnSuccess_PredicateFalse_ReturnsFailureWithError()
    {
        var source = Result<int>.Success(-1);

        var result = source.Ensure(v => v > 0, "must be positive");

        Assert.True(result.IsFailure);
        Assert.Equal("must be positive", result.Error);
    }

    [Fact]
    public void Ensure_OnFailure_SkipsPredicateAndPropagatesOriginalError()
    {
        var source = Result<int>.Failure("original error");
        var wasCalled = false;

        var result = source.Ensure(_ =>
        {
            wasCalled = true;
            return false;
        }, "new error");

        Assert.False(wasCalled);
        Assert.True(result.IsFailure);
        Assert.Equal("original error", result.Error);
    }

    // --- Async overload 1: Task<Result<T>> + sync predicate ---

    [Fact]
    public async Task Ensure_TaskResult_OnSuccess_PredicateTrue_ReturnsSuccess()
    {
        var source = Task.FromResult(Result<int>.Success(10));

        var result = await source.Ensure(v => v > 0, "must be positive");

        Assert.True(result.IsSuccess);
        Assert.Equal(10, result.Value);
    }

    [Fact]
    public async Task Ensure_TaskResult_OnSuccess_PredicateFalse_ReturnsFailure()
    {
        var source = Task.FromResult(Result<int>.Success(-1));

        var result = await source.Ensure(v => v > 0, "must be positive");

        Assert.True(result.IsFailure);
        Assert.Equal("must be positive", result.Error);
    }

    [Fact]
    public async Task Ensure_TaskResult_OnFailure_SkipsPredicate()
    {
        var source = Task.FromResult(Result<int>.Failure("original error"));
        var wasCalled = false;

        var result = await source.Ensure(_ =>
        {
            wasCalled = true;
            return false;
        }, "new error");

        Assert.False(wasCalled);
        Assert.True(result.IsFailure);
        Assert.Equal("original error", result.Error);
    }

    // --- Async overload 2: Result<T> + async predicate ---

    [Fact]
    public async Task Ensure_AsyncPredicate_OnSuccess_PredicateTrue_ReturnsSuccess()
    {
        var source = Result<int>.Success(10);

        var result = await source.Ensure(v => Task.FromResult(v > 0), "must be positive");

        Assert.True(result.IsSuccess);
        Assert.Equal(10, result.Value);
    }

    [Fact]
    public async Task Ensure_AsyncPredicate_OnSuccess_PredicateFalse_ReturnsFailure()
    {
        var source = Result<int>.Success(-1);

        var result = await source.Ensure(v => Task.FromResult(v > 0), "must be positive");

        Assert.True(result.IsFailure);
        Assert.Equal("must be positive", result.Error);
    }

    [Fact]
    public async Task Ensure_AsyncPredicate_OnFailure_SkipsPredicate()
    {
        var source = Result<int>.Failure("original error");
        var wasCalled = false;

        var result = await source.Ensure(_ =>
        {
            wasCalled = true;
            return Task.FromResult(false);
        }, "new error");

        Assert.False(wasCalled);
        Assert.True(result.IsFailure);
        Assert.Equal("original error", result.Error);
    }

    // --- Async overload 3: Task<Result<T>> + async predicate ---

    [Fact]
    public async Task Ensure_TaskResultAndAsyncPredicate_OnSuccess_PredicateTrue_ReturnsSuccess()
    {
        var source = Task.FromResult(Result<int>.Success(10));

        var result = await source.Ensure(v => Task.FromResult(v > 0), "must be positive");

        Assert.True(result.IsSuccess);
        Assert.Equal(10, result.Value);
    }

    [Fact]
    public async Task Ensure_TaskResultAndAsyncPredicate_OnSuccess_PredicateFalse_ReturnsFailure()
    {
        var source = Task.FromResult(Result<int>.Success(-1));

        var result = await source.Ensure(v => Task.FromResult(v > 0), "must be positive");

        Assert.True(result.IsFailure);
        Assert.Equal("must be positive", result.Error);
    }

    [Fact]
    public async Task Ensure_TaskResultAndAsyncPredicate_OnFailure_SkipsPredicate()
    {
        var source = Task.FromResult(Result<int>.Failure("original error"));
        var wasCalled = false;

        var result = await source.Ensure(_ =>
        {
            wasCalled = true;
            return Task.FromResult(false);
        }, "new error");

        Assert.False(wasCalled);
        Assert.True(result.IsFailure);
        Assert.Equal("original error", result.Error);
    }
}
