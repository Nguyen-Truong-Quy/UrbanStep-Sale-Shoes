using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Order_DTO;
using UrbanStep.Application.UseCaseDTO.Order_DTO.CancelOrder;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class CancelOrder_UC
    {
        private readonly IRepository<Order, int> _repo;

        public CancelOrder_UC(IRepository<Order, int> repo)
        {
            _repo = repo;
        }

        public async Task<CancelOrderResultDTO> HandleAsync(InputCancelOrder input, CancellationToken ct = default)
        {
            if (input.OrderID <= 0)
                return new CancelOrderResultDTO { Success = false, Message = "OrderID không hợp lệ." };

            var order = await _repo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(x => x.OrderID == input.OrderID, ct);

            if (order is null)
                return new CancelOrderResultDTO { Success = false, Message = $"Không tìm thấy Order với ID = {input.OrderID}" };

            // Nếu đã huỷ rồi
            if (order.OrderStatus == OrderStatus.DaHuy) // đổi member enum nếu khác
                return new CancelOrderResultDTO
                {
                    Success = true,
                    Message = "Đơn hàng đã ở trạng thái huỷ.",
                    Order = order.ToResult()
                };

            // Rule tuỳ bạn: nếu đã giao/hoàn tất thì không cho huỷ
            // if (order.OrderStatus == OrderStatus.Delivered || order.OrderStatus == OrderStatus.Completed) ...

            order.OrderStatus = OrderStatus.DaGiaoThanhCong; // đổi member enum nếu khác

            var reason = input.CancelReason?.Trim();
            if (!string.IsNullOrWhiteSpace(reason))
            {
                var prefix = "[CANCEL] ";
                order.OrderNote = string.IsNullOrWhiteSpace(order.OrderNote)
                    ? $"{prefix}{reason}"
                    : $"{order.OrderNote}\n{prefix}{reason}";
            }

            order.Status = false;

            _repo.Update(order);
            await _repo.SaveChangesAsync(ct);

            return new CancelOrderResultDTO
            {
                Success = true,
                Message = "Huỷ đơn hàng thành công.",
                Order = order.ToResult()
            };
        }
    }
}
