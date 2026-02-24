using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.OrderDTO.UpdateOrder;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class UpdateOrderStatusUc
    {
        private readonly IRepository<Order, int> _orderRepo;

        public UpdateOrderStatusUc(IRepository<Order, int> orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task ExecuteAsync(UpdateOrderStatusRequest req, CancellationToken ct = default)
        {
            var order = await _orderRepo.GetByIdAsync(req.OrderID, ct);
            if (order is null)
                throw new KeyNotFoundException($"Order '{req.OrderID}' not found.");

            // nếu bạn coi Status=false là ẩn/khóa đơn hàng
            if (!order.Status)
                throw new InvalidOperationException("Order is inactive, cannot update.");

            // khóa trạng thái cuối
            if (order.OrderStatus is OrderStatus.DaGiaoThanhCong or OrderStatus.DaHuy)
                throw new InvalidOperationException($"Order is '{order.OrderStatus}', cannot change status.");

            if (order.OrderStatus == req.NewStatus) return;

            order.OrderStatus = req.NewStatus;

            if (!string.IsNullOrWhiteSpace(req.Note))
            {
                var stamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                order.OrderNote = string.IsNullOrWhiteSpace(order.OrderNote)
                    ? $"[{stamp}] Status -> {req.NewStatus}. Note: {req.Note}"
                    : $"{order.OrderNote}\n[{stamp}] Status -> {req.NewStatus}. Note: {req.Note}";
            }

            _orderRepo.Update(order);
            await _orderRepo.SaveChangesAsync(ct);
        }
    }
}
