using Enterprise.Payment.Contracts.Enums;

namespace Enterprise.Payment.Contracts.Requests
{
    public sealed record InitiatePaymentRequest(
            string BusinessId,
            Guid TransactionId,
            Guid PaymentAttemptId,
            decimal Amount,
            string Currency,
            PaymentMethod PaymentMethod,
            string ReturnUrl
        );
}
