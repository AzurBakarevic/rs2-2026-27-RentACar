using Microsoft.Extensions.Options;
using RentACar.Services.Implementations;
using RentACar.Services.Interfaces;

namespace RentACar.WebAPI.BackgroundServices;

public class ReservationJobsBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReservationJobsBackgroundService> _logger;
    private readonly TimeSpan _interval;

    public ReservationJobsBackgroundService(IServiceScopeFactory scopeFactory, IOptions<BackgroundJobSettings> settings,
        ILogger<ReservationJobsBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _interval = TimeSpan.FromSeconds(settings.Value.ReservationJobsIntervalSeconds);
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
            var jobs = scope.ServiceProvider.GetRequiredService<IReservationJobService>();

            var expired = await jobs.ExpireUnpaidReservationsAsync(stoppingToken);
            var reminders = await jobs.SendPickupRemindersAsync(stoppingToken);

            if (expired > 0 || reminders > 0)
            {
                _logger.LogInformation("Reservation jobs: {Expired} unpaid reservations cancelled, {Reminders} pickup reminders sent.",
                    expired, reminders);
            }
        }
        catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Reservation jobs failed; retrying in {Interval}.", _interval);
        }
    }
}
