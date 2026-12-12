using Enterprise.Payment.Application.Models;
using Enterprise.Payment.Contracts.Enums;

namespace Enterprise.Payment.Application.Interfaces
{
    public interface IPaymentAttemptStore
    {
        Task<PaymentAttempt?> GetAsync(string businessId, Guid paymentAttemptId, CancellationToken cancellationToken);
        Task<bool> TryCreateAsync(PaymentAttempt attempt, CancellationToken cancellationToken);
        Task<bool> TryUpdateAsync(PaymentAttempt attempt, PaymentStatus expectedStatus, CancellationToken cancellationToken);
    }
}
