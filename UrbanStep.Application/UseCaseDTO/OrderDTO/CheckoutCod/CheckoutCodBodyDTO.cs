namespace UrbanStep.Application.UseCaseDTO.OrderDTO.CheckoutCod
{
    public sealed class CheckoutCodBodyDTO
    {
        public string PaymentCode { get; set; } = "COD";
        public string? OrderNote { get; set; }
        public int? CustomerVoucherId { get; set; }
    }
}

