//using UrbanStep.Application.Interface.InterFace_ProductOptionalType_Respository;
//using UrbanStep.Domain.Entity.EProduct;
//using UrbanStep.Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;

//namespace UrbanStep.Infrastructure.Repositories.ProductOptionalType_Respository
//{
//    public class ProdcutOptionalType_Respository : IProductOptionalTypeRespositorycs
//    {
//        private AppDbContext _dbContext;
//public ProdcutOptionalType_Respository(AppDbContext dbContext)
//        {
//            _dbContext = dbContext;
//        }

//        public async Task<ProductOptionType?> GetByTwoIdAsync(long productId, int optionalTypeId, CancellationToken ct)
//        {
//            return await _dbContext.
//                productOptionTypes.
//                FirstOrDefaultAsync(x => x.ProductId == productId && x.OptionTypeId == optionalTypeId, ct);
//        }
//    }
//}
