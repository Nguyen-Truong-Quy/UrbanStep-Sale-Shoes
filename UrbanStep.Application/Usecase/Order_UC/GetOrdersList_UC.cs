using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Order_DTO;
using UrbanStep.Application.UseCaseDTO.Order_DTO.GetOrdersList;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class GetOrdersList_UC
    {
        private readonly IRepository<Order, int> _repo;

        public GetOrdersList_UC(IRepository<Order, int> repo)
        {
            _repo = repo;
        }

        public async Task<GetOrdersListResultDTO> HandleAsync(InputGetOrdersList input, CancellationToken ct = default)
        {
            if (input.PageNumber <= 0) throw new ArgumentException("PageNumber phải >= 1.");
            if (input.PageSize <= 0) throw new ArgumentException("PageSize phải >= 1.");

            var query = _repo.Query(asNoTracking: true);

            if (input.StatusFilter.HasValue)
                query = query.Where(x => x.OrderStatus == input.StatusFilter.Value);

            // Optional: chỉ lấy đơn còn Status=true
            // query = query.Where(x => x.Status == true);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(x => x.OrderTime)
                .Skip(input.Skip)
                .Take(input.Take)
                .Select(x => x.ToResult())
                .ToListAsync(ct);

            return new GetOrdersListResultDTO
            {
                items = items,
                TotalCount = totalCount,
                PageNumber = input.PageNumber,
                PageSize = input.PageSize
            };
        }
    }
}
