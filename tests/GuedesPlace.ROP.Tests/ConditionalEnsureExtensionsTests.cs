namespace GuedesPlace.ROP.Tests;

public sealed class ConditionalEnsureExtensionsTests
{
    private enum OrderStatus
    {
        Draft,
        Submitted
    }

    private sealed class Order
    {
        public OrderStatus Status { get; init; }
        public string? Reference { get; init; }
    }

    [Fact]
    public void ConditionalEnsure_ConditionTrue_PredicateFalse_ReturnsFailure()
    {
        var source = Result<Order>.Success(new Order
        {
            Status = OrderStatus.Submitted,
            Reference = null
        });

        var result = source.ConditionalEnsure(
            order => order?.Status == OrderStatus.Submitted,
            order => !string.IsNullOrWhiteSpace(order?.Reference),
            "Reference is required");

        Assert.True(result.IsFailure);
        Assert.Equal("Reference is required", result.Error);
    }

    [Fact]
    public void ConditionalEnsure_ConditionFalse_SkipsPredicateAndReturnsSameInstance()
    {
        var source = Result<Order>.Success(new Order
        {
            Status = OrderStatus.Draft,
            Reference = null
        });
        var predicateCalled = false;

        var result = source.ConditionalEnsure(
            order => order?.Status == OrderStatus.Submitted,
            _ =>
            {
                predicateCalled = true;
                return false;
            },
            "Reference is required");

        Assert.True(result.IsSuccess);
        Assert.Same(source, result);
        Assert.False(predicateCalled);
    }

    [Fact]
    public void ConditionalEnsure_ConditionTrue_PredicateTrue_ReturnsSameInstance()
    {
        var source = Result<Order>.Success(new Order
        {
            Status = OrderStatus.Submitted,
            Reference = "REF-42"
        });

        var result = source.ConditionalEnsure(
            order => order?.Status == OrderStatus.Submitted,
            order => !string.IsNullOrWhiteSpace(order?.Reference),
            "Reference is required");

        Assert.True(result.IsSuccess);
        Assert.Same(source, result);
    }

    [Fact]
    public void ConditionalEnsure_OnFailure_SkipsBothCallbacks()
    {
        var source = Result<Order>.Failure("original error");
        var conditionCalled = false;
        var predicateCalled = false;

        var result = source.ConditionalEnsure(
            _ =>
            {
                conditionCalled = true;
                return true;
            },
            _ =>
            {
                predicateCalled = true;
                return true;
            },
            "new error");

        Assert.Same(source, result);
        Assert.False(conditionCalled);
        Assert.False(predicateCalled);
        Assert.Equal("original error", result.Error);
    }

    [Fact]
    public async Task ConditionalEnsure_TaskResult_ConditionAndPredicateSync()
    {
        var source = Task.FromResult(Result<Order>.Success(new Order
        {
            Status = OrderStatus.Submitted,
            Reference = null
        }));

        var result = await source.ConditionalEnsure(
            order => order?.Status == OrderStatus.Submitted,
            order => !string.IsNullOrWhiteSpace(order?.Reference),
            "Reference is required");

        Assert.True(result.IsFailure);
        Assert.Equal("Reference is required", result.Error);
    }

    [Fact]
    public async Task ConditionalEnsure_AsyncCondition_SyncPredicate()
    {
        var source = Result<Order>.Success(new Order
        {
            Status = OrderStatus.Submitted,
            Reference = "REF-42"
        });

        var result = await source.ConditionalEnsure(
            order => Task.FromResult(order?.Status == OrderStatus.Submitted),
            order => !string.IsNullOrWhiteSpace(order?.Reference),
            "Reference is required");

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task ConditionalEnsure_SyncCondition_AsyncPredicate()
    {
        var source = Result<Order>.Success(new Order
        {
            Status = OrderStatus.Submitted,
            Reference = null
        });

        var result = await source.ConditionalEnsure(
            order => order?.Status == OrderStatus.Submitted,
            order => Task.FromResult(!string.IsNullOrWhiteSpace(order?.Reference)),
            "Reference is required");

        Assert.True(result.IsFailure);
        Assert.Equal("Reference is required", result.Error);
    }

    [Fact]
    public async Task ConditionalEnsure_AsyncConditionAndAsyncPredicate()
    {
        var source = Task.FromResult(Result<Order>.Success(new Order
        {
            Status = OrderStatus.Submitted,
            Reference = "REF-42"
        }));

        var result = await source.ConditionalEnsure(
            order => Task.FromResult(order?.Status == OrderStatus.Submitted),
            order => Task.FromResult(!string.IsNullOrWhiteSpace(order?.Reference)),
            "Reference is required");

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task ConditionalEnsure_AsyncConditionFalse_SkipsAsyncPredicate()
    {
        var source = Result<Order>.Success(new Order
        {
            Status = OrderStatus.Draft,
            Reference = null
        });
        var predicateCalled = false;

        var result = await source.ConditionalEnsure(
            order => Task.FromResult(order?.Status == OrderStatus.Submitted),
            _ =>
            {
                predicateCalled = true;
                return Task.FromResult(false);
            },
            "Reference is required");

        Assert.True(result.IsSuccess);
        Assert.Same(source, result);
        Assert.False(predicateCalled);
    }

    [Fact]
    public void ConditionalEnsure_ThrowingConditionPropagatesException()
    {
        var source = Result<Order>.Success(new Order());

        Assert.Throws<InvalidOperationException>(() =>
            source.ConditionalEnsure(
                new Func<Order?, bool>(_ => throw new InvalidOperationException("condition boom")),
                new Func<Order?, bool>(_ => true),
                "error"));
    }

    [Fact]
    public void ConditionalEnsure_ThrowingPredicatePropagatesException()
    {
        var source = Result<Order>.Success(new Order
        {
            Status = OrderStatus.Submitted
        });

        Assert.Throws<InvalidOperationException>(() =>
            source.ConditionalEnsure(
                new Func<Order?, bool>(_ => true),
                new Func<Order?, bool>(_ => throw new InvalidOperationException("predicate boom")),
                "error"));
    }
}
