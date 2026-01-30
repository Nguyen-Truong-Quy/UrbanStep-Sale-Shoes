using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Interface.Price.Strategy
{
    public interface IPriceStrategy
    {
        decimal GetBasePrice(VariantPrice entity);

    }
}
