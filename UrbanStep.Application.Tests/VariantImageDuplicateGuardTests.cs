using System.Linq.Expressions;
using Moq;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Upload_File;
using UrbanStep.Application.UseCaseDTO.NewFolder;
using UrbanStep.Application.UseCaseDTO.VariantImage.UpdateVariantImage;
using UrbanStep.Application.Usecase.VariantImage_UC;
using UrbanStep.Domain.Entity.EOptional;
using UrbanStep.Domain.Entity.EProduct;
using UrbanStep.Domain.Entity.EVariant;
using Xunit;

namespace UrbanStep.Application.Tests;

public class VariantImageDuplicateGuardTests
{
    [Fact]
    public async Task Create_AllowsSameUrlAcrossDifferentVariant()
    {
        var imageRepo = BuildVariantImageRepo(new List<VariantImage>
        {
            new() { Id = 99, ProductId = 1, VariantId = 2, OptionalValueId = null, Url = "/uploads/shared.jpg" }
        });
        var variantRepo = BuildVariantRepo(new ProductVariant { Id = 1, ProductId = 1 });

        var sut = new CreateVariantImage_UC(
            imageRepo.Object,
            Mock.Of<IRepository<OptionalValue, int>>(),
            Mock.Of<IRepository<VariantOptionValue, (int VariantId, int OptionalValueId)>>(),
            variantRepo.Object,
            Mock.Of<IFileStorage>());

        var result = await sut.HandleAsync(
            new VariantImageInputDTO(
                VariantId: 1,
                OptionalValueId: null,
                ImageFile: null,
                Url: "/uploads/shared.jpg",
                SortOrder: 0,
                DescriptionImg: "shared"),
            CancellationToken.None);

        Assert.Equal(1, result.VariantId);
        imageRepo.Verify(
            x => x.AddAsync(It.IsAny<VariantImage>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Create_RejectsSameUrlInSameVariantAndOptionContext()
    {
        var imageRepo = BuildVariantImageRepo(new List<VariantImage>
        {
            new() { Id = 100, ProductId = 1, VariantId = 1, OptionalValueId = null, Url = "/uploads/dup.jpg" }
        });
        var variantRepo = BuildVariantRepo(new ProductVariant { Id = 1, ProductId = 1 });

        var sut = new CreateVariantImage_UC(
            imageRepo.Object,
            Mock.Of<IRepository<OptionalValue, int>>(),
            Mock.Of<IRepository<VariantOptionValue, (int VariantId, int OptionalValueId)>>(),
            variantRepo.Object,
            Mock.Of<IFileStorage>());

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            sut.HandleAsync(
                new VariantImageInputDTO(
                    VariantId: 1,
                    OptionalValueId: null,
                    ImageFile: null,
                    Url: "/uploads/dup.jpg",
                    SortOrder: 0,
                    DescriptionImg: "duplicate"),
                CancellationToken.None));

        Assert.Contains("variant va option", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Update_AllowsSameUrlAcrossDifferentVariant()
    {
        var existing = new VariantImage
        {
            Id = 1,
            ProductId = 1,
            VariantId = 1,
            OptionalValueId = null,
            Url = "/uploads/original.jpg",
            Path = "/uploads/original.jpg",
            SortOrder = 1,
            DescriptionImg = "old"
        };

        var imageRepo = BuildVariantImageRepo(new List<VariantImage>
        {
            new() { Id = 2, ProductId = 1, VariantId = 2, OptionalValueId = null, Url = "/uploads/shared.jpg" }
        }, existing);
        var variantRepo = BuildVariantRepo(new ProductVariant { Id = 1, ProductId = 1 });

        var sut = new UpdateVariantImage_UC(
            imageRepo.Object,
            Mock.Of<IRepository<OptionalValue, int>>(),
            Mock.Of<IRepository<VariantOptionValue, (int VariantId, int OptionalValueId)>>(),
            variantRepo.Object);

        var result = await sut.HandleAsync(
            1,
            new UpdateVariantImageInput(
                VariantId: 1,
                OptionalValueId: null,
                Url: "/uploads/shared.jpg",
                SortOrder: 2,
                DescriptionImg: "updated"),
            CancellationToken.None);

        Assert.Equal("/uploads/shared.jpg", result.Url);
        Assert.Equal(1, result.VariantId);
    }

    [Fact]
    public async Task Update_RejectsSameUrlInSameVariantAndOptionContext()
    {
        var existing = new VariantImage
        {
            Id = 1,
            ProductId = 1,
            VariantId = 1,
            OptionalValueId = null,
            Url = "/uploads/original.jpg",
            Path = "/uploads/original.jpg",
            SortOrder = 1,
            DescriptionImg = "old"
        };

        var imageRepo = BuildVariantImageRepo(new List<VariantImage>
        {
            new() { Id = 2, ProductId = 1, VariantId = 1, OptionalValueId = null, Url = "/uploads/dup.jpg" }
        }, existing);
        var variantRepo = BuildVariantRepo(new ProductVariant { Id = 1, ProductId = 1 });

        var sut = new UpdateVariantImage_UC(
            imageRepo.Object,
            Mock.Of<IRepository<OptionalValue, int>>(),
            Mock.Of<IRepository<VariantOptionValue, (int VariantId, int OptionalValueId)>>(),
            variantRepo.Object);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            sut.HandleAsync(
                1,
                new UpdateVariantImageInput(
                    VariantId: 1,
                    OptionalValueId: null,
                    Url: "/uploads/dup.jpg",
                    SortOrder: 2,
                    DescriptionImg: "updated"),
                CancellationToken.None));

        Assert.Contains("variant va option", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    private static Mock<IRepository<ProductVariant, int>> BuildVariantRepo(ProductVariant variant)
    {
        var repo = new Mock<IRepository<ProductVariant, int>>();
        repo.Setup(x => x.GetByIdAsync(variant.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(variant);
        repo.Setup(x => x.Query(It.IsAny<bool>()))
            .Returns(new List<ProductVariant> { variant }.AsQueryable());
        return repo;
    }

    private static Mock<IRepository<VariantImage, int>> BuildVariantImageRepo(
        List<VariantImage> existingRows,
        VariantImage? entityById = null)
    {
        var repo = new Mock<IRepository<VariantImage, int>>();

        repo.Setup(x => x.Query(It.IsAny<bool>()))
            .Returns(existingRows.AsQueryable());

        repo.Setup(x => x.AnyAsync(
                It.IsAny<Expression<Func<VariantImage, bool>>>(),
                It.IsAny<CancellationToken>()))
            .Returns<Expression<Func<VariantImage, bool>>, CancellationToken>((predicate, _) =>
                Task.FromResult(existingRows.AsQueryable().Any(predicate)));

        repo.Setup(x => x.AddAsync(It.IsAny<VariantImage>(), It.IsAny<CancellationToken>()))
            .Callback<VariantImage, CancellationToken>((entity, _) =>
            {
                existingRows.Add(entity);
            })
            .Returns(Task.CompletedTask);

        repo.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        if (entityById != null)
        {
            repo.Setup(x => x.GetByIdAsync(entityById.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(entityById);
        }

        return repo;
    }
}
