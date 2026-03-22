using Moq;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Usecase.VariantImage_UC.Querry;
using UrbanStep.Domain.Entity.EProduct;
using UrbanStep.Domain.Entity.EVariant;
using Xunit;

namespace UrbanStep.Application.Tests;

public class GetVariantImagesByVariantIdTests
{
    [Fact]
    public async Task HandleAsync_ReturnsOnlyRequestedVariantImages_AndSortedBySortOrderThenId()
    {
        const int requestedVariantId = 45;
        var variantRepo = new Mock<IRepository<ProductVariant, int>>();
        variantRepo
            .Setup(x => x.GetByIdAsync(requestedVariantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProductVariant { Id = requestedVariantId, ProductId = 10 });

        var imageRows = new List<VariantImage>
        {
            // Requested variant
            new() { Id = 12, ProductId = 10, VariantId = requestedVariantId, OptionalValueId = 20, SortOrder = 2, Url = "/uploads/45-2.jpg", Path = "/uploads/45-2.jpg", DescriptionImg = "a" },
            new() { Id = 9, ProductId = 10, VariantId = requestedVariantId, OptionalValueId = 20, SortOrder = 1, Url = "/uploads/45-1-b.jpg", Path = "/uploads/45-1-b.jpg", DescriptionImg = "b" },
            new() { Id = 8, ProductId = 10, VariantId = requestedVariantId, OptionalValueId = 20, SortOrder = 1, Url = "/uploads/45-1-a.jpg", Path = "/uploads/45-1-a.jpg", DescriptionImg = "c" },
            // Same product but different variant, must be excluded
            new() { Id = 7, ProductId = 10, VariantId = 46, OptionalValueId = 20, SortOrder = 0, Url = "/uploads/46-0.jpg", Path = "/uploads/46-0.jpg", DescriptionImg = "d" }
        };

        var imageRepo = new Mock<IRepository<VariantImage, int>>();
        imageRepo.Setup(x => x.Query(It.IsAny<bool>())).Returns(imageRows.AsQueryable());

        var sut = new GetVariantImagesByVariantId_UC(imageRepo.Object, variantRepo.Object);

        var result = await sut.HandleAsync(requestedVariantId, CancellationToken.None);

        Assert.NotEmpty(result);
        Assert.All(result, row => Assert.Equal(requestedVariantId, row.VariantId));
        Assert.Equal(new[] { 8, 9, 12 }, result.Select(x => x.Id).ToArray());
    }
}
