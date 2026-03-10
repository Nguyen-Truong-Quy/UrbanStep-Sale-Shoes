using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Payment.Factory.Creator;
using UrbanStep.Application.Payment.Model;
using UrbanStep.Application.UseCaseDTO.PaymentDTO;

namespace UrbanStep.API.Controllers
{
    [ApiController]
    [Route("api/payment-gateway")]
    public sealed class PaymentGatewayController : ControllerBase
    {
        [HttpGet("providers")]
        public IActionResult GetProviders([FromServices] IPaymentGatewayFactory gatewayFactory)
        {
            return Ok(new
            {
                supportedCodes = gatewayFactory.GetSupportedCodes()
            });
        }


        [HttpPost("init")]
        public async Task<IActionResult> InitPayment(
            [FromServices] IPaymentGatewayFactory gatewayFactory,
            [FromBody] PaymentInitBody body,
            CancellationToken ct)
        {
            if (body is null)
                return BadRequest(new { message = "Request body is required." });

            if (string.IsNullOrWhiteSpace(body.PaymentCode))
                return BadRequest(new { message = "paymentCode is required." });

            try
            {
                var adapter = gatewayFactory.Get(body.PaymentCode);

                var result = await adapter.CreatePaymentAsync(
                    new PaymentGatewayInitRequest
                    {
                        PaymentCode = body.PaymentCode,
                        TxnRef = body.TxnRef,
                        Amount = body.Amount,
                        OrderId = body.OrderId,
                        OrderDescription = body.OrderDescription,
                        OrderType = body.OrderType
                    },
                    HttpContext,
                    ct);

                return Ok(result);
            }
            catch (NotSupportedException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        
        [HttpGet("vnpay-callback")]
        public async Task<IActionResult> VnPayCallback(
            [FromServices] IPaymentGatewayFactory gatewayFactory,
            CancellationToken ct)
        {
            try
            {
                var adapter = gatewayFactory.Get("VNPAY");
                var result = await adapter.HandleCallbackAsync(Request.Query, ct);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
    }
}
