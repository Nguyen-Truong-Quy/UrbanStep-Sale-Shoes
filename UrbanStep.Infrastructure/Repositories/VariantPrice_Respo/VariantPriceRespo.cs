using UrbanStep.Application.Interface.Interface_VariantPriceRespo;
using UrbanStep.Domain.Entity.EVariant;
using UrbanStep.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace UrbanStep.Infrastructure.Repositories.VariantPrice_Respo
{
    public class VariantPriceRespo : IVariantPriceRespo
    {
        private AppDbContext dbContext;

        public VariantPriceRespo(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<VariantPrice> variantGetPriceByVariantID(int idVariant , CancellationToken ct)
            => dbContext.variantPrices.AsNoTracking().FirstOrDefaultAsync(x => x.VariantId == idVariant);
    }
}
