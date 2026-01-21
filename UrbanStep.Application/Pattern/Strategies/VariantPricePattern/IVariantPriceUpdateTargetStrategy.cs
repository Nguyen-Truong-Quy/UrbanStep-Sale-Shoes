using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Pattern.Strategies.VariantPricePattern
{
    public interface IVariantPriceUpdateTargetStrategy
    {
        Task<VariantPrice?> FindTargetAsync(
            IRepository<VariantPrice, int> repo,
            int variantId,
            string currency,
            CancellationToken ct);
    }
}
