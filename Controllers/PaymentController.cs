using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReviroBackend.Application.DTOs.Payment;
using ReviroBackend.Application.Interfaces;
using ReviroBackend.Application.Validators.Payment;

namespace ReviroBackend.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly CreatePaymentIntentDtoValidator _createPaymentValidator;
    private readonly ConfirmPaymentDtoValidator _confirmPaymentValidator;
    private readonly RefundPaymentDtoValidator _refundValidator;

    public PaymentController(
        IPaymentService paymentService,
        CreatePaymentIntentDtoValidator createPaymentValidator,
        ConfirmPaymentDtoValidator confirmPaymentValidator,
        RefundPaymentDtoValidator refundValidator)
    {
        _paymentService = paymentService;
        _createPaymentValidator = createPaymentValidator;
        _confirmPaymentValidator = confirmPaymentValidator;
        _refundValidator = refundValidator;
    }

    [HttpPost("create-intent")]
    [Authorize]
    public async Task<ActionResult<PaymentIntentResponseDto>> CreatePaymentIntent([FromBody] CreatePaymentIntentDto dto)
    {
        var validationResult = await _createPaymentValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _paymentService.CreatePaymentIntentAsync(dto);
        
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("confirm")]
    [Authorize]
    public async Task<ActionResult<PaymentIntentResponseDto>> ConfirmPayment([FromBody] ConfirmPaymentDto dto)
    {
        var validationResult = await _confirmPaymentValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _paymentService.ConfirmPaymentAsync(dto);
        
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("refund")]
    [Authorize]
    public async Task<ActionResult<RefundResponseDto>> RefundPayment([FromBody] RefundPaymentDto dto)
    {
        var validationResult = await _refundValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _paymentService.RefundPaymentAsync(dto);
        
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("{paymentIntentId}")]
    [Authorize]
    public async Task<ActionResult<PaymentIntentResponseDto>> GetPaymentIntent(string paymentIntentId)
    {
        var result = await _paymentService.GetPaymentIntentAsync(paymentIntentId);
        
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("webhook")]
    public async Task<IActionResult> HandleWebhook([FromBody] WebhookEventDto dto)
    {
        // Verify webhook signature in production
        // var signature = Request.Headers["Stripe-Signature"];
        // if (!EventUtility.ValidateSignature(dto.EventData, signature, _settings.WebhookSecret))
        //     return Unauthorized();

        var success = await _paymentService.HandleWebhookEventAsync(dto);
        
        if (!success)
            return BadRequest();

        return Ok();
    }
}
