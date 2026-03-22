using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.getAllPrice_ByVariantId;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.getVariantPriceById;
using UrbanStep.Application.Usecase.VariantPrice_UC;
using UrbanStep.Domain.Entity.EVariant;
using Xunit;

namespace UrbanStep.Application.Tests;

public class VariantPriceUseCaseValidationTests
{
    [Fact]
    public async Task GetById_ThrowsArgumentException_WhenIdIsInvalid()
    {
        var repo = new Mock<IRepository<VariantPrice, int>>();
        var sut = new GetVariantPriceById_UC(repo.Object);

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            sut.HandleAsync(new getVariantPriceById_Input(0), CancellationToken.None));

        Assert.Equal("Id không hợp lệ.", ex.Message);
    }

    [Fact]
    public async Task GetById_ThrowsKeyNotFoundException_WhenEntityDoesNotExist()
    {
        const int id = 999;
        var repo = new Mock<IRepository<VariantPrice, int>>();
        repo.Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((VariantPrice?)null);

        var sut = new GetVariantPriceById_UC(repo.Object);

        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            sut.HandleAsync(new getVariantPriceById_Input(id), CancellationToken.None));

        Assert.Equal($"VariantPrice id={id} không tồn tại.", ex.Message);
    }

    [Fact]
    public async Task GetById_ReturnsDto_WhenEntityExists()
    {
        const int id = 10;
        var entity = new VariantPrice
        {
            Id = id,
            VariantId = 3,
            Currency = "VND",
            Price = 200_000m,
            DiscountPrice = 20_000m,
            Status = PriceStatus.Active,
            ValidFrom = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
            ValidTo = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        var repo = new Mock<IRepository<VariantPrice, int>>();
        repo.Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        var sut = new GetVariantPriceById_UC(repo.Object);

        var result = await sut.HandleAsync(new getVariantPriceById_Input(id), CancellationToken.None);

        Assert.Equal(entity.Id, result.Id);
        Assert.Equal(entity.VariantId, result.VariantId);
        Assert.Equal(entity.Currency, result.Currency);
        Assert.Equal(entity.Price, result.Price);
        Assert.Equal(entity.DiscountPrice, result.DiscountPrice);
        Assert.Equal(entity.Status, result.Status);
        Assert.Equal(entity.ValidFrom, result.ValidFrom);
        Assert.Equal(entity.ValidTo, result.ValidTo);
    }

    [Fact]
    public async Task GetAll_ThrowsArgumentException_WhenVariantIdIsInvalid()
    {
        var repo = new Mock<IRepository<VariantPrice, int>>();
        var sut = new GetAllPriceByVariantId_UC(repo.Object);

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            sut.HandleAsync(new getAll_VariantPrice_ByVariantId(0), CancellationToken.None));

        Assert.Equal("Vui lòng cung cấp variantId hợp lệ.", ex.Message);
    }

    [Fact]
    public async Task GetAll_ReturnsVariantRows_SortedByValidFromDescending()
    {
        const int targetVariantId = 3;
        var rows = new List<VariantPrice>
        {
            new()
            {
                Id = 1,
                VariantId = targetVariantId,
                Currency = "VND",
                Price = 100_000m,
                DiscountPrice = 0m,
                Status = PriceStatus.Active,
                ValidFrom = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Id = 2,
                VariantId = targetVariantId,
                Currency = "VND",
                Price = 120_000m,
                DiscountPrice = 10_000m,
                Status = PriceStatus.Active,
                ValidFrom = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Id = 3,
                VariantId = targetVariantId,
                Currency = "VND",
                Price = 90_000m,
                DiscountPrice = 0m,
                Status = PriceStatus.Inactive,
                ValidFrom = null
            },
            new()
            {
                Id = 4,
                VariantId = 99,
                Currency = "USD",
                Price = 50m,
                DiscountPrice = 0m,
                Status = PriceStatus.Active,
                ValidFrom = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        };

        var repo = new Mock<IRepository<VariantPrice, int>>();
        repo.Setup(x => x.Query(It.IsAny<bool>()))
            .Returns(new TestAsyncEnumerable<VariantPrice>(rows));

        var sut = new GetAllPriceByVariantId_UC(repo.Object);

        var result = await sut.HandleAsync(new getAll_VariantPrice_ByVariantId(targetVariantId), CancellationToken.None);

        Assert.Equal(3, result.Count);
        Assert.Equal(new[] { 2, 1, 3 }, result.Select(x => x.Id).ToArray());
    }

    private sealed class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
    {
        private readonly IQueryProvider _inner;

        public TestAsyncQueryProvider(IQueryProvider inner)
        {
            _inner = inner;
        }

        public IQueryable CreateQuery(Expression expression)
        {
            return new TestAsyncEnumerable<TEntity>(expression);
        }

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            return new TestAsyncEnumerable<TElement>(expression);
        }

        public object? Execute(Expression expression)
        {
            return _inner.Execute(expression);
        }

        public TResult Execute<TResult>(Expression expression)
        {
            return _inner.Execute<TResult>(expression);
        }

        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
        {
            var expectedResultType = typeof(TResult).GetGenericArguments()[0];
            var executionResult = typeof(IQueryProvider)
                .GetMethods()
                .First(m => m.Name == nameof(IQueryProvider.Execute) && m.IsGenericMethod)
                .MakeGenericMethod(expectedResultType)
                .Invoke(_inner, new object[] { expression });

            return (TResult)typeof(Task)
                .GetMethod(nameof(Task.FromResult))!
                .MakeGenericMethod(expectedResultType)
                .Invoke(null, new[] { executionResult })!;
        }
    }

    private sealed class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
    {
        public TestAsyncEnumerable(IEnumerable<T> enumerable)
            : base(enumerable)
        {
        }

        public TestAsyncEnumerable(Expression expression)
            : base(expression)
        {
        }

        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
        }

        IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
    }

    private sealed class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
    {
        private readonly IEnumerator<T> _inner;

        public TestAsyncEnumerator(IEnumerator<T> inner)
        {
            _inner = inner;
        }

        public T Current => _inner.Current;

        public ValueTask DisposeAsync()
        {
            _inner.Dispose();
            return ValueTask.CompletedTask;
        }

        public ValueTask<bool> MoveNextAsync()
        {
            return new ValueTask<bool>(_inner.MoveNext());
        }
    }
}
