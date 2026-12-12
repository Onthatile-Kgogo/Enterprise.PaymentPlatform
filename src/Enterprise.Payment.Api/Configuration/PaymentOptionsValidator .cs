using Enterprise.Payment.Application.Configuration;
using Microsoft.Extensions.Options;

namespace Enterprise.Payment.Api.Configuration
{
    public sealed class PaymentOptionsValidator : IValidateOptions<PaymentOptions>
    {
        public ValidateOptionsResult Validate(string? name, PaymentOptions options)
        {
            if (options.Businesses is not { Count: > 0 } businesses)
            {
                return ValidateOptionsResult.Fail("Payments:Businesses must contain at least one business.");
            }

            var errors = new List<string>();

            foreach (var (businessId, business) in businesses)
            {
                if (string.IsNullOrWhiteSpace(businessId))
                {
                    errors.Add("Payments:Businesses contains a blank business ID.");
                }

                var path = $"Payments:Businesses:{businessId}:EnabledMethods";

                if (business?.EnabledMethods is not { Count: > 0 } methods)
                {
                    errors.Add($"{path} must contain at least one payment method.");
                    continue;
                }
                if (methods.Any(method => !Enum.IsDefined(method)))
                {
                    errors.Add($"{path} contains an undefined payment method.");
                }
                if (methods.Distinct().Count() != methods.Count)
                {
                    errors.Add($"{path} contains duplicate payment methods.");
                }
            }

            return errors.Count == 0
                ? ValidateOptionsResult.Success
                : ValidateOptionsResult.Fail(errors);
        }
    }
}