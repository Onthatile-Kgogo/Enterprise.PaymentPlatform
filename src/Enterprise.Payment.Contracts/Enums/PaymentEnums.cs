namespace Enterprise.Payment.Contracts.Enums
{
    public enum PaymentMethod
    {
        Card = 1,
        InstantEft = 2
    }

    public enum PaymentStatus
    {
        Pending = 1,
        Succeeded = 2,
        Failed = 3,
        Cancelled = 4
    }
}
