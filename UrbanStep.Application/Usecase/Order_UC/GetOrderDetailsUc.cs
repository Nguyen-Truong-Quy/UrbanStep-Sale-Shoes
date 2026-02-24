using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.OrderDetailsDTO;
using UrbanStep.Application.UseCaseDTO.OrderDTO;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class GetOrderDetailsUc
    {
        private readonly IRepository<Order, int> _orderRepo;

        public GetOrderDetailsUc(IRepository<Order, int> orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task<OrderDtoInput> ExecuteAsync(int orderId, CancellationToken ct = default)
        {
            var order = await _orderRepo.Query(asNoTracking: true)
                .Include(o => o.Details)
                .FirstOrDefaultAsync(o => o.OrderID == orderId, ct);

            if (order is null)
                throw new KeyNotFoundException($"Order '{orderId}' not found.");

            var dto = new OrderDtoInput
            {
                OrderID = order.OrderID,
                OrderTime = order.OrderTime,
                IDCustomer = order.IDCustomer,
                PaymentID = order.PaymentID,
                OrderNote = order.OrderNote,
                OrderStatus = order.OrderStatus,
                Subtotal = order.Subtotal,
                DiscountTotal = order.DiscountTotal,
                ShippingFee = order.ShippingFee,
                GrandTotal = order.GrandTotal,
                Status = order.Status
            };

            foreach (var d in order.Details)
            {
                dto.Details.Add(new OrderDetailsDtoInput
                {
                    ProductID = d.ProductID,
                    ProductVariantID = d.ProductVariantID,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    Discount = d.Discount,
                    TotalPrice = d.TotalPrice,
                    SKU = d.SKU,
                    Name = d.Name,
                    OptionSummary = d.OptionSummary,
                    ImageUrl = d.ImageUrl
                });
            }

            return dto;
        }
    }
}
