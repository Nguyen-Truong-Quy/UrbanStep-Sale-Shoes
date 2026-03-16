namespace UrbanStep.Application.Interface.Price.Decorator.Interface
{
    public abstract class PriceDecorator : IPriceCalculator
    {
        protected readonly IPriceCalculator _inner; 
        protected PriceDecorator(IPriceCalculator inner)
        {
            _inner = inner;
        }

        public virtual decimal CalculatePrice()
        {
            return _inner.CalculatePrice();
        }
    }
}
