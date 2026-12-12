using Enterprise.Payment.Contracts.Enums;

namespace Enterprise.Payment.Application.Models
{
    public sealed record PaymentAttempt(
        string BusinessId,
        Guid TransactionId,
        Guid PaymentAttemptId,
        decimal Amount,
        string Currency,
        PaymentMethod PaymentMethod,
        PaymentStatus Status,
        string? ProviderReference,
        string? RedirectUrl
    );
}
