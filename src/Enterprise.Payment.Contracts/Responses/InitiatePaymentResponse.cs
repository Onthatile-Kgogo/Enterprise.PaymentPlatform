using Enterprise.Payment.Contracts.Enums;

namespace Enterprise.Payment.Contracts.Responses
{
    public sealed record InitiatePaymentResponse(
             Guid PaymentAttemptId,
             PaymentStatus Status,
             string? RedirectUrl
        );
}
