using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Common.User;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.Payment.Factory.Creator;
using UrbanStep.Application.Payment.Model;
using UrbanStep.Application.UseCaseDTO.OrderDTO.CheckoutCod;
using UrbanStep.Domain.Entity.ECart;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.EPayment;
using UrbanStep.Domain.Entity.EProduct;
using UrbanStep.Domain.Entity.E_Order;
using UrbanStep.Domain.Entity.EVoucher;
using Microsoft.AspNetCore.Http;
using UrbanStep.Application.Usecase.Voucher_UC;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class CheckoutCodUc
    {
        private readonly IRepository<Cart, int> _cartRepo;
        private readonly IRepository<CartItem, int> _cartItemRepo;
        private readonly IRepository<Customer, int> _customerRepo;
        private readonly IRepository<PaymentMethod, int> _paymentMethodRepo;
        private readonly IRepository<ProductVariant, int> _productVariantRepo;
        private readonly IRepository<Order, int> _orderRepo;
        private readonly IRepository<CustomerVoucher, int> _customerVoucherRepo;
        private readonly IRepository<VoucherCampaign, int> _voucherCampaignRepo;
        private readonly IPaymentGatewayFactory _paymentGatewayFactory;
        private readonly ICurrentUser _currentUser;
        private readonly IUnitOfWorkApplication _uow;
        private readonly VoucherPolicy _voucherPolicy;

        public CheckoutCodUc(
            IRepository<Cart, int> cartRepo,
            IRepository<CartItem, int> cartItemRepo,
            IRepository<Customer, int> customerRepo,
            IRepository<PaymentMethod, int> paymentMethodRepo,
            IRepository<ProductVariant, int> productVariantRepo,
            IRepository<Order, int> orderRepo,
            IRepository<CustomerVoucher, int> customerVoucherRepo,
            IRepository<VoucherCampaign, int> voucherCampaignRepo,
            IPaymentGatewayFactory paymentGatewayFactory,
            ICurrentUser currentUser,
            IUnitOfWorkApplication uow,
            VoucherPolicy voucherPolicy)
        {
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
            _customerRepo = customerRepo;
            _paymentMethodRepo = paymentMethodRepo;
            _productVariantRepo = productVariantRepo;
            _orderRepo = orderRepo;
            _customerVoucherRepo = customerVoucherRepo;
            _voucherCampaignRepo = voucherCampaignRepo;
            _paymentGatewayFactory = paymentGatewayFactory;
            _currentUser = currentUser;
            _uow = uow;
            _voucherPolicy = voucherPolicy;
        }

        public async Task<CheckoutCodResultDTO> ExecuteAsync(
            string? orderNote,
            string? paymentCode,
            int? customerVoucherId,
            HttpContext httpContext,
            CancellationToken ct = default)
        {
            await _uow.BeginTransactionAsync(ct);
            try
            {
                var normalizedPaymentCode = NormalizePaymentCode(paymentCode);
                var userId = _currentUser.UserId;

                var cart = await _cartRepo.Query(asNoTracking: false)
                    .Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.UserID == userId && c.Status == 0, ct);

                var selectedItems = (cart?.Items ?? Enumerable.Empty<CartItem>())
                    .Where(i => i.IsSelected)
                    .ToList();

                if (selectedItems.Count == 0)
                {
                    throw new ArgumentException("Khong co san pham duoc chon de thanh toan.");
                }

                if (selectedItems.Any(i => i.ProductVariantID is null || i.Quantity <= 0))
                {
                    throw new ArgumentException("Du lieu gio hang khong hop le de tao don hang.");
                }

                var customer = await _customerRepo.Query(asNoTracking: true)
                    .FirstOrDefaultAsync(c => c.IDAccount == userId, ct);
                if (customer is null)
                {
                    throw new KeyNotFoundException("Khong tim thay thong tin khach hang.");
                }

                var paymentMethod = await _paymentMethodRepo.Query(asNoTracking: true)
                    .FirstOrDefaultAsync(p => p.Code == normalizedPaymentCode && p.IsActive, ct);
                if (paymentMethod is null)
                {
                    throw new InvalidOperationException($"Phuong thuc thanh toan '{normalizedPaymentCode}' khong kha dung.");
                }

                var variantIds = selectedItems
                    .Select(i => i.ProductVariantID!.Value)
                    .Distinct()
                    .ToList();

                var requestedQtyByVariant = selectedItems
                    .GroupBy(i => i.ProductVariantID!.Value)
                    .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

                var variantMap = await _productVariantRepo.Query(asNoTracking: true)
                    .Where(v => variantIds.Contains(v.Id))
                    .Select(v => new { v.Id, v.ProductId, v.SKU, v.Quantity })
                    .ToDictionaryAsync(v => v.Id, ct);

                if (variantMap.Count != variantIds.Count)
                {
                    throw new ArgumentException("Mot so bien the san pham trong gio hang khong ton tai.");
                }

                var subtotal = selectedItems.Sum(i => i.UnitPrice * i.Quantity);
                decimal discountTotal = 0m;
                const decimal shippingFee = 0m;
                CustomerVoucher? selectedVoucher = null;
                VoucherCampaign? selectedCampaign = null;

                if (customerVoucherId.HasValue)
                {
                    selectedVoucher = await _customerVoucherRepo.Query(asNoTracking: false)
                        .FirstOrDefaultAsync(x => x.CustomerVoucherId == customerVoucherId.Value, ct)
                        ?? throw new KeyNotFoundException($"Khong tim thay voucher cua khach hang '{customerVoucherId.Value}'.");

                    selectedCampaign = await _voucherCampaignRepo.Query(asNoTracking: true)
                        .FirstOrDefaultAsync(x => x.VoucherCampaignId == selectedVoucher.VoucherCampaignId, ct)
                        ?? throw new KeyNotFoundException($"Khong tim thay voucher campaign '{selectedVoucher.VoucherCampaignId}'.");

                    _voucherPolicy.EnsureVoucherCanApply(selectedVoucher, selectedCampaign, customer.CustomerID, subtotal, DateTime.UtcNow);
                    discountTotal = _voucherPolicy.CalculateDiscount(selectedCampaign, subtotal);
                }

                var order = Order.Create(
                    DateTime.UtcNow,
                    customer.CustomerID,
                    paymentMethod.PaymentID,
                    OrderStatus.ChoXacNhan,
                    orderNote,
                    subtotal,
                    discountTotal,
                    shippingFee);
                order.CustomerVoucherId = selectedVoucher?.CustomerVoucherId;

                foreach (var item in selectedItems)
                {
                    var variantId = item.ProductVariantID!.Value;
                    var variant = variantMap[variantId];

                    var detail = OrderDetail.Create(
                        0,
                        variant.ProductId,
                        variantId,
                        item.OptionalValueID ?? 0,
                        item.Quantity,
                        item.UnitPrice,
                        0m,
                        variant.SKU ?? $"VAR-{variantId}",
                        item.Name,
                        item.OptionSummary,
                        item.ImageUrl);

                    order.Details.Add(detail);
                }

                foreach (var pair in requestedQtyByVariant)
                {
                    var variantId = pair.Key;
                    var requestedQty = pair.Value;

                    var affectedRows = await _productVariantRepo.Query(asNoTracking: false)
                        .Where(v => v.Id == variantId && v.Quantity >= requestedQty)
                        .ExecuteUpdateAsync(s => s.SetProperty(v => v.Quantity, v => v.Quantity - requestedQty), ct);

                    if (affectedRows == 0)
                    {
                        var latest = await _productVariantRepo.Query(asNoTracking: true)
                            .Where(v => v.Id == variantId)
                            .Select(v => new { v.Id, v.SKU, v.Quantity })
                            .FirstOrDefaultAsync(ct);

                        throw new InvalidOperationException(
                            $"Bien the '{latest?.SKU ?? $"VAR-{variantId}"}' chi con {latest?.Quantity ?? 0}, khong du cho so luong {requestedQty}.");
                    }
                }

                await _orderRepo.AddAsync(order, ct);

                if (selectedVoucher is not null)
                {
                    selectedVoucher.Status = CustomerVoucherStatus.Used;
                    selectedVoucher.UsedAtUtc = DateTime.UtcNow;
                    _customerVoucherRepo.Update(selectedVoucher);
                }

                foreach (var item in selectedItems)
                {
                    _cartItemRepo.Remove(item);
                }

                if (cart is not null)
                {
                    var currentSelected = cart.Items.Where(i => i.IsSelected && !selectedItems.Contains(i));
                    cart.Subtotal = currentSelected.Sum(i => i.UnitPrice * i.Quantity);
                    cart.DiscountTotal = 0m;
                    cart.ShippingFee = 0m;
                    cart.RecalculateTotals();
                    _cartRepo.Update(cart);
                }

                await _uow.SaveChangesAsync(ct);

                var adapter = _paymentGatewayFactory.Get(normalizedPaymentCode);
                var txnRef = BuildTxnRef(order.OrderID);
                var paymentInit = await adapter.CreatePaymentAsync(
                    new PaymentGatewayInitRequest
                    {
                        PaymentCode = normalizedPaymentCode,
                        TxnRef = txnRef,
                        Amount = order.GrandTotal,
                        OrderId = order.OrderID,
                        OrderDescription = $"Thanh toan don hang #{order.OrderID}",
                        OrderType = "other"
                    },
                    httpContext,
                    ct);

                await _uow.CommitAsync(ct);

                return new CheckoutCodResultDTO
                {
                    OrderId = order.OrderID,
                    PaymentCode = normalizedPaymentCode,
                    GrandTotal = order.GrandTotal,
                    RequiresRedirect = paymentInit.RequiresRedirect,
                    RedirectUrl = paymentInit.RedirectUrl,
                    TxnRef = paymentInit.TxnRef,
                    Message = paymentInit.Message
                };
            }
            catch
            {
                await _uow.RollbackAsync(ct);
                throw;
            }
        }

        private static string NormalizePaymentCode(string? paymentCode)
            => string.IsNullOrWhiteSpace(paymentCode)
                ? "COD"
                : paymentCode.Trim().ToUpperInvariant();

        private static string BuildTxnRef(int orderId)
            => $"ORD{orderId}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
    }
}
