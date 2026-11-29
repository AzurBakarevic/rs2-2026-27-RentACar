using Microsoft.Extensions.Options;
using RentACar.Services.Implementations;
using RentACar.Services.Interfaces;

namespace RentACar.WebAPI.BackgroundServices;

public class RecommendationTrainingBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RecommendationTrainingBackgroundService> _logger;
    private readonly TimeSpan _interval;

    public RecommendationTrainingBackgroundService(IServiceScopeFactory scopeFactory, IOptions<BackgroundJobSettings> settings,
        ILogger<RecommendationTrainingBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _interval = TimeSpan.FromSeconds(settings.Value.RecommendationTrainingIntervalSeconds);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_interval);

        do
        {
            await RunOnceAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunOnceAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var training = scope.ServiceProvider.GetRequiredService<IRecommendationTrainingService>();

            await training.UpdateModelAsync(stoppingToken);
        }
        catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Recommendation model update failed; retrying in {Interval}.", _interval);
        }
    }
}
