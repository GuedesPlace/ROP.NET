namespace GuedesPlace.ROP.Tests;

public sealed class BindExtensionsTests
{
    [Fact]
    public void Bind_OnSuccess_CallsNextAndReturnsItsResult()
    {
        var source = Result<int>.Success(5);

        var result = source.Bind(v => Result<string>.Success($"value={v}"));

        Assert.True(result.IsSuccess);
        Assert.Equal("value=5", result.Value);
    }

    [Fact]
    public void Bind_OnFailure_SkipsNextAndPropagatesFailure()
    {
        var source = Result<int>.Failure("error");
        var wasCalled = false;

        var result = source.Bind(_ =>
        {
            wasCalled = true;
            return Result<string>.Success("ok");
        });

        Assert.False(wasCalled);
        Assert.True(result.IsFailure);
        Assert.Equal("error", result.Error);
    }

    [Fact]
    public void Bind_OnFailureWithException_PropagatesExceptionAndError()
    {
        var exception = new Exception("ex");
        var source = Result<int>.FailureWithException("error", exception);

        var result = source.Bind(_ => Result<string>.Success("ok"));

        Assert.True(result.IsFailure);
        Assert.Equal("error", result.Error);
        Assert.Same(exception, result.Exception);
    }

    [Fact]
    public async Task Bind_TaskResult_OnSuccess_CallsNext()
    {
        var source = Task.FromResult(Result<int>.Success(5));

        var result = await source.Bind(v => Result<string>.Success($"value={v}"));

        Assert.True(result.IsSuccess);
        Assert.Equal("value=5", result.Value);
    }

    [Fact]
    public async Task Bind_TaskResult_OnFailure_SkipsNext()
    {
        var source = Task.FromResult(Result<int>.Failure("error"));

        var result = await source.Bind(_ => Result<string>.Success("ok"));

        Assert.True(result.IsFailure);
        Assert.Equal("error", result.Error);
    }

    [Fact]
    public async Task Bind_TaskResult_OnFailureWithException_PropagatesException()
    {
        var exception = new Exception("ex");
        var source = Task.FromResult(Result<int>.FailureWithException("error", exception));

        var result = await source.Bind(_ => Result<string>.Success("ok"));

        Assert.True(result.IsFailure);
        Assert.Same(exception, result.Exception);
    }

    [Fact]
    public async Task Bind_AsyncNext_OnSuccess_CallsNext()
    {
        var source = Result<int>.Success(5);

        var result = await source.Bind(v => Task.FromResult(Result<string>.Success($"value={v}")));

        Assert.True(result.IsSuccess);
        Assert.Equal("value=5", result.Value);
    }

    [Fact]
    public async Task Bind_AsyncNext_OnFailure_SkipsNext()
    {
        var source = Result<int>.Failure("error");
        var wasCalled = false;

        var result = await source.Bind(_ =>
        {
            wasCalled = true;
            return Task.FromResult(Result<string>.Success("ok"));
        });

        Assert.False(wasCalled);
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Bind_AsyncNext_OnFailureWithException_PropagatesException()
    {
        var exception = new Exception("ex");
        var source = Result<int>.FailureWithException("error", exception);

        var result = await source.Bind(_ => Task.FromResult(Result<string>.Success("ok")));

        Assert.True(result.IsFailure);
        Assert.Same(exception, result.Exception);
    }

    [Fact]
    public async Task Bind_TaskResultAndAsyncNext_OnSuccess_CallsNext()
    {
        var source = Task.FromResult(Result<int>.Success(5));

        var result = await source.Bind(v => Task.FromResult(Result<string>.Success($"value={v}")));

        Assert.True(result.IsSuccess);
        Assert.Equal("value=5", result.Value);
    }

    [Fact]
    public async Task Bind_TaskResultAndAsyncNext_OnFailure_SkipsNext()
    {
        var source = Task.FromResult(Result<int>.Failure("error"));

        var result = await source.Bind(_ => Task.FromResult(Result<string>.Success("ok")));

        Assert.True(result.IsFailure);
        Assert.Equal("error", result.Error);
    }

    [Fact]
    public async Task Bind_TaskResultAndAsyncNext_OnFailureWithException_PropagatesException()
    {
        var exception = new Exception("ex");
        var source = Task.FromResult(Result<int>.FailureWithException("error", exception));

        var result = await source.Bind(_ => Task.FromResult(Result<string>.Success("ok")));

        Assert.True(result.IsFailure);
        Assert.Same(exception, result.Exception);
    }
}
