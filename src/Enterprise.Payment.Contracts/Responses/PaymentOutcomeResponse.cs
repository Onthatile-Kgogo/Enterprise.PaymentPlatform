using Enterprise.Payment.Contracts.Enums;

namespace Enterprise.Payment.Contracts.Responses
{

    public sealed record PaymentOutcomeResponse(
            Guid PaymentAttemptId,
            PaymentStatus Status
        );
}
