namespace UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility
{
    public abstract class ProductVariantValidationHandlerBase<TContext> : IProductVariantValidationHandler<TContext>
    {
        private IProductVariantValidationHandler<TContext>? _next;

        public IProductVariantValidationHandler<TContext> SetNext(IProductVariantValidationHandler<TContext> next)
        {
            _next = next;
            return next;
        }

        public async Task HandleAsync(TContext context, CancellationToken ct = default)
        {
            await ValidateAsync(context, ct);

            if (_next is not null)
            {
                await _next.HandleAsync(context, ct);
            }
        }

        protected abstract Task ValidateAsync(TContext context, CancellationToken ct);
    }
}
