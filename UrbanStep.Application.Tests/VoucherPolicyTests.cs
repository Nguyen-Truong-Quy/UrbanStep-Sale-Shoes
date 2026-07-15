using Xunit;
using UrbanStep.Application.Usecase.Voucher_UC;
using UrbanStep.Application.Usecase.Review_UC;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.EVoucher;

namespace UrbanStep.Application.Tests;

public sealed class VoucherPolicyTests
{
    private readonly VoucherPolicy _policy = new();

    [Fact]
    public void CalculateDiscount_ShouldCapPercentageDiscountAtSubtotal()
    {
        var campaign = new VoucherCampaign
        {
            DiscountType = VoucherDiscountType.Percentage,
            DiscountValue = 150m
        };

        var discount = _policy.CalculateDiscount(campaign, 200_000m);

        Assert.Equal(200_000m, discount);
    }

    [Fact]
    public void EnsureCustomerCanRedeem_ShouldThrow_WhenAvailablePointInsufficient()
    {
        var campaign = new VoucherCampaign
        {
            IsActive = true,
            StartAtUtc = DateTime.UtcNow.AddDays(-1),
            EndAtUtc = DateTime.UtcNow.AddDays(7),
            PointCost = 300,
            TotalQuantity = 10,
            RedeemedQuantity = 1
        };

        var customer = new Customer
        {
            AvailablePoint = 120,
            Rank = CustomerRank.Standard
        };

        Assert.Throws<InvalidOperationException>(() =>
            _policy.EnsureCustomerCanRedeem(customer, campaign, DateTime.UtcNow));
    }

    [Fact]
    public void EnsureVoucherCanApply_ShouldThrow_WhenSubtotalBelowMinimumOrder()
    {
        var campaign = new VoucherCampaign
        {
            IsActive = true,
            StartAtUtc = DateTime.UtcNow.AddDays(-1),
            EndAtUtc = DateTime.UtcNow.AddDays(7),
            MinimumOrderAmount = 500_000m
        };

        var voucher = new CustomerVoucher
        {
            CustomerId = 10,
            Status = CustomerVoucherStatus.Unused,
            ExpiredAtUtc = DateTime.UtcNow.AddDays(3)
        };

        Assert.Throws<InvalidOperationException>(() =>
            _policy.EnsureVoucherCanApply(voucher, campaign, customerId: 10, subtotal: 320_000m, nowUtc: DateTime.UtcNow));
    }
}

public sealed class ProductReviewPolicyTests
{
    private readonly ProductReviewPolicy _policy = new();

    [Fact]
    public void GetRewardPoint_ShouldReturnFixedReward()
    {
        Assert.Equal(20, _policy.GetRewardPoint());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void ValidateRating_ShouldThrow_ForOutOfRangeRating(int rating)
    {
        Assert.Throws<ArgumentException>(() => _policy.ValidateRating(rating));
    }
}
