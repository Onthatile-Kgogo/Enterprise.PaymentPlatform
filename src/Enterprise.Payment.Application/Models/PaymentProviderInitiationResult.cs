using Enterprise.Payment.Contracts.Enums;

namespace Enterprise.Payment.Application.Models
{
    public sealed record PaymentProviderInitiationResult(
            PaymentStatus Status,
            string? ProviderReference,
            string? RedirectUrl
        );
}
