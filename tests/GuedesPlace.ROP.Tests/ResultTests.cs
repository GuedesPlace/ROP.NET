namespace GuedesPlace.ROP.Tests;

public sealed class ResultTests
{
    [Fact]
    public void Success_SetsIsSuccessTrue()
    {
        var result = Result<int>.Success(42);

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(42, result.Value);
        Assert.Null(result.Error);
        Assert.Null(result.Exception);
        Assert.False(result.HasException);
    }

    [Fact]
    public void Success_WithNullValue_SetsIsSuccessTrue()
    {
        var result = Result<string?>.Success(null);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    [Fact]
    public void Failure_SetsIsFailureTrue()
    {
        const string error = "Something went wrong";

        var result = Result<int>.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
        Assert.Equal(default, result.Value);
        Assert.Null(result.Exception);
        Assert.False(result.HasException);
    }

    [Fact]
    public void Failure_WithNullError_SetsIsFailureTrue()
    {
        var result = Result<int>.Failure(null);

        Assert.True(result.IsFailure);
        Assert.Null(result.Error);
    }

    [Fact]
    public void FailureWithException_SetsExceptionAndError()
    {
        var exception = new InvalidOperationException("inner");

        var result = Result<int>.FailureWithException("Error occurred", exception);

        Assert.True(result.IsFailure);
        Assert.Equal("Error occurred", result.Error);
        Assert.Same(exception, result.Exception);
        Assert.True(result.HasException);
    }

    [Fact]
    public void FailureWithException_WithNullException_HasExceptionIsFalse()
    {
        var result = Result<int>.FailureWithException("Error", null);

        Assert.True(result.IsFailure);
        Assert.False(result.HasException);
        Assert.Null(result.Exception);
    }
}
