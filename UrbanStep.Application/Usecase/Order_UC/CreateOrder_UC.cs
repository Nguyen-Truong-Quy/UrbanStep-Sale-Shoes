using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Order_DTO;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class CreateOrder_UC
    {
        private readonly IRepository<Order, int> _repo;

        public CreateOrder_UC(IRepository<Order, int> repo)
        {
            _repo = repo;
        }

        public async Task<OrderOutputDTO> HandleAsync(OrderInputDTO input, CancellationToken ct = default)
        {
            if (input.IDCustomer <= 0) throw new ArgumentException("IDCustomer không hợp lệ.");

            // Optional validate tiền
            if (input.Subtotal < 0 || input.DiscountTotal < 0 || input.ShippingFee < 0)
                throw new ArgumentException("Subtotal/DiscountTotal/ShippingFee không được âm.");

            var entity = input.ToEntity();     // dùng OrderMapping
            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
