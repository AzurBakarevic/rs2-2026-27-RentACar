using RentACar.Services.Implementations;
using RentACar.Services.Interfaces;
using Stripe;

namespace RentACar.WebAPI.Extensions;

public static class StripeExtensions
{
    private const string HttpClientName = "Stripe";

    public static IServiceCollection AddRentACarStripe(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(StripeSettings.SectionName);
        var settings = section.Get<StripeSettings>() ?? new StripeSettings();
        ValidateSettings(settings);

        services.Configure<StripeSettings>(section);

        services.AddHttpClient(HttpClientName, client => client.Timeout = TimeSpan.FromSeconds(settings.RequestTimeoutSeconds));

        services.AddScoped(serviceProvider => new StripeClient(new StripeClientOptions
        {
            ApiKey = settings.SecretKey,
            HttpClient = new SystemNetHttpClient(
                serviceProvider.GetRequiredService<IHttpClientFactory>().CreateClient(HttpClientName),
                settings.MaxNetworkRetries!.Value)
        }));

        services.AddScoped<IPaymentGateway, StripePaymentGateway>();

        return services;
    }

    private static void ValidateSettings(StripeSettings settings)
    {
        if (!settings.SecretKey.StartsWith("sk_", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Stripe secret key is missing or invalid. Set Stripe__SecretKey (sk_...) in the .env file.");
        }

        if (!settings.PublishableKey.StartsWith("pk_", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Stripe publishable key is missing or invalid. Set Stripe__PublishableKey (pk_...) in the .env file.");
        }

        if (settings.Currency.Length != 3 || !settings.Currency.All(char.IsAsciiLetterLower))
        {
            throw new InvalidOperationException("Stripe currency is missing or invalid. Set Stripe__Currency (lowercase ISO code, e.g. bam) in the .env file.");
        }

        if (settings.RequestTimeoutSeconds <= 0)
        {
            throw new InvalidOperationException("Stripe request timeout is missing or invalid. Set Stripe__RequestTimeoutSeconds in the .env file.");
        }

        if (settings.MaxNetworkRetries is null or < 0)
        {
            throw new InvalidOperationException("Stripe network retries are missing or invalid. Set Stripe__MaxNetworkRetries in the .env file.");
        }
    }
}
