using Enterprise.Payment.Api.Configuration;
using Enterprise.Payment.Application.Configuration;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IValidateOptions<PaymentOptions>, PaymentOptionsValidator>();
builder.Services
    .AddOptions<PaymentOptions>()
    .Bind(
        builder.Configuration.GetSection(PaymentOptions.SectionName),
        binder => binder.ErrorOnUnknownConfiguration = true)
    .ValidateOnStart();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
