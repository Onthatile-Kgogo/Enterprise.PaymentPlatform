using Enterprise.Payment.Contracts.Enums;

namespace Enterprise.Payment.Application.Configuration
{
    public sealed class BusinessPaymentOptions
    {
        public List<PaymentMethod> EnabledMethods { get; set; } = new();
    }
}
