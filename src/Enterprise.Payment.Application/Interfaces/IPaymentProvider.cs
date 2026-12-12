using Enterprise.Payment.Application.Models;
using Enterprise.Payment.Contracts.Requests;

namespace Enterprise.Payment.Application.Interfaces
{
    public interface IPaymentProvider
    {
        Task<PaymentProviderInitiationResult> InitiateAsync(
            InitiatePaymentRequest request,
            CancellationToken cancellationToken
        );
    }
}
