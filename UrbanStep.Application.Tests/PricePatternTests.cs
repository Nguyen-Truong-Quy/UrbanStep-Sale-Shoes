using UrbanStep.Application.Interface.Price.Decorator;
using UrbanStep.Application.Interface.Price.Decorator.Caculate;
using UrbanStep.Application.Interface.Price.Strategy.Caculate;
using UrbanStep.Application.Patterns.Price.Decorator.Interface;
using UrbanStep.Application.Patterns.Price.Strategy;
using UrbanStep.Domain.Entity.EVariant;
using Xunit;

namespace UrbanStep.Application.Tests;

public class PricePatternTests
{
    [Fact]
    public void StandardPriceStrategy_Returns_ListPrice()
    {
        var entity = NewPrice(price: 100m, discountPrice: 20m, status: PriceStatus.Active);
        var strategy = new StandardPriceStrategy();

        var result = strategy.GetBasePrice(entity);

        Assert.Equal(100m, result);
    }

    [Fact]
    public void DiscountPriceStrategy_Returns_PriceMinusDiscount()
    {
        var entity = NewPrice(price: 100m, discountPrice: 20m, status: PriceStatus.Active);
        var strategy = new DiscountPriceStrategy();

        var result = strategy.GetBasePrice(entity);

        Assert.Equal(80m, result);
    }

    [Fact]
    public void Selector_Chooses_DiscountStrategy_WhenActiveAndInWindow()
    {
        var now = new DateTime(2026, 03, 15, 10, 00, 00, DateTimeKind.Utc);
        var entity = NewPrice(
            price: 100m,
            discountPrice: 20m,
            status: PriceStatus.Active,
            validFrom: now.AddHours(-1),
            validTo: now.AddHours(1));

        var selector = new DefaultPriceStrategySelector();

        var strategy = selector.Select(entity, now);

        Assert.IsType<DiscountPriceStrategy>(strategy);
    }

    [Fact]
    public void Selector_Chooses_StandardStrategy_WhenOutOfWindow()
    {
        var now = new DateTime(2026, 03, 15, 10, 00, 00, DateTimeKind.Utc);
        var entity = NewPrice(
            price: 100m,
            discountPrice: 20m,
            status: PriceStatus.Active,
            validFrom: now.AddHours(2),
            validTo: now.AddHours(4));

        var selector = new DefaultPriceStrategySelector();

        var strategy = selector.Select(entity, now);

        Assert.IsType<StandardPriceStrategy>(strategy);
    }

    [Fact]
    public void MemberRankDecorator_Applies_RankDiscount()
    {
        var baseCalculator = new BaseVariantPriceCalculator(
            NewPrice(price: 100m, discountPrice: 0m, status: PriceStatus.Active));
        var decorator = new MemberRankDecorator(baseCalculator, 0.10m);

        var result = decorator.CalculatePrice();

        Assert.Equal(90m, result);
    }

    [Fact]
    public void StrategyAndDecorator_Pipeline_Computes_FinalPrice()
    {
        var entity = NewPrice(price: 200m, discountPrice: 50m, status: PriceStatus.Active);
        IPriceCalculator calculator = new StrategyBasedPriceCalculator(new DiscountPriceStrategy(), entity);
        calculator = new MemberRankDecorator(calculator, 0.10m);

        var result = calculator.CalculatePrice();

        Assert.Equal(135m, result);
    }

    private static VariantPrice NewPrice(
        decimal price,
        decimal discountPrice,
        PriceStatus status,
        DateTime? validFrom = null,
        DateTime? validTo = null)
    {
        return new VariantPrice
        {
            Price = price,
            DiscountPrice = discountPrice,
            Status = status,
            ValidFrom = validFrom,
            ValidTo = validTo,
            Currency = "VND"
        };
    }
}
