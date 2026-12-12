using Enterprise.Payment.Contracts.Enums;

namespace Enterprise.Payment.Contracts.Responses
{
    public sealed record AvailablePaymentMethodsResponse(
        string BusinessId,
        IReadOnlyList<PaymentMethod> Methods
     );
}
