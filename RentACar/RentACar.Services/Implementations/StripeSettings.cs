namespace RentACar.Services.Implementations;

public class StripeSettings
{
    public const string SectionName = "Stripe";

    public string SecretKey { get; set; } = string.Empty;
    public string PublishableKey { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public int RequestTimeoutSeconds { get; set; }
    public int? MaxNetworkRetries { get; set; }
}
