namespace Enterprise.Payment.Application.Configuration
{
    public sealed class PaymentOptions
    {
        public const string SectionName = "Payments";
        public Dictionary<string, BusinessPaymentOptions> Businesses { get; set; } = new();
    }
}
