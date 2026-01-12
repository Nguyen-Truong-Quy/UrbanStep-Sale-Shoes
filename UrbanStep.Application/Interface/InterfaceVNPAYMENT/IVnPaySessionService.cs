using UrbanStep.Domain.Entity.EPaymentVNPAYTransaction;

namespace UrbanStep.Application.Interface.InterfaceVNPAYMENT
{
    public interface IVnPaySessionService
    {
        Task<VNPAYPaymentSession> CreatePendingAsync(int userId, decimal amount, CancellationToken ct);
        Task<VNPAYPaymentSession?> GetByTxnRefAsync(string txnRef, CancellationToken ct);
        Task CompleteAsync(string sessionId, int orderId, UseCaseDTO.VNPAYMENT_DTO.VnPayCallbackDataDTO data, CancellationToken ct);
    }
}
