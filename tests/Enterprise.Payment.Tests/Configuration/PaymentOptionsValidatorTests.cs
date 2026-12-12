using Enterprise.Payment.Api.Configuration;
using Enterprise.Payment.Application.Configuration;
using Enterprise.Payment.Contracts.Enums;

namespace Enterprise.Payment.Tests.Configuration;

public sealed class PaymentOptionsValidatorTests
{
    private readonly PaymentOptionsValidator _validator = new();

    [Fact]
    public void Validate_AcceptsDifferentMethodsForTwoBusinesses()
    {
        var options = new PaymentOptions
        {
            Businesses = new()
            {
                ["demo-bookshop"] = new()
                {
                    EnabledMethods = [PaymentMethod.Card]
                },
                ["demo-market"] = new()
                {
                    EnabledMethods = [PaymentMethod.Card, PaymentMethod.InstantEft]
                }
            }
        };

        var result = _validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_RejectsMissingBusinesses()
    {
        var result = _validator.Validate(null, new PaymentOptions());

        Assert.True(result.Failed);
        Assert.Contains("at least one business", result.FailureMessage);
    }

    [Theory]
    [InlineData("at least one payment method")]
    [InlineData("duplicate payment methods", PaymentMethod.Card, PaymentMethod.Card)]
    [InlineData("undefined payment method", (PaymentMethod)0)]
    public void Validate_RejectsInvalidEnabledMethods(string expectedError, params PaymentMethod[] methods)
    {
        var options = new PaymentOptions
        {
            Businesses = new()
            {
                ["demo-bookshop"] = new()
                {
                    EnabledMethods = [.. methods]
                }
            }
        };

        var result = _validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains($"Payments:Businesses:demo-bookshop:EnabledMethods", result.FailureMessage);
        Assert.Contains(expectedError, result.FailureMessage);
    }
}