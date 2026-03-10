namespace UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility
{
    public interface IProductVariantValidationHandler<TContext>
    {
        IProductVariantValidationHandler<TContext> SetNext(IProductVariantValidationHandler<TContext> next);
        Task HandleAsync(TContext context, CancellationToken ct = default);
    }
}
