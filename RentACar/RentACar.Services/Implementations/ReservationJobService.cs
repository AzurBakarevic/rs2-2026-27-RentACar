using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RentACar.Model.Enums;
using RentACar.Model.Exceptions;
using RentACar.Services.Database;
using RentACar.Services.Helpers;
using RentACar.Services.Interfaces;
using RentACar.Services.ReservationStateMachine;

namespace RentACar.Services.Implementations;

public class ReservationJobService : IReservationJobService
{
    private readonly RentACarDbContext _dbContext;
    private readonly BaseReservationState _reservationState;
    private readonly PendingEmails _pendingEmails;
    private readonly ILogger<ReservationJobService> _logger;
    private readonly int _batchSize;

    public ReservationJobService(RentACarDbContext dbContext, BaseReservationState reservationState, PendingEmails pendingEmails,
        IOptions<BackgroundJobSettings> settings, ILogger<ReservationJobService> logger)
    {
        _dbContext = dbContext;
        _reservationState = reservationState;
        _pendingEmails = pendingEmails;
        _logger = logger;
        _batchSize = settings.Value.ReservationJobsBatchSize;
    }

    public async Task<int> ExpireUnpaidReservationsAsync(CancellationToken cancellationToken)
    {
        var createdBefore = DateTime.UtcNow.AddMinutes(-PaymentRules.PaymentDeadlineMinutes);

        var ids = await _dbContext.Reservations
            .AsNoTracking()
            .Where(x => x.Status == ReservationStatus.Pending
                        && x.CreatedAt <= createdBefore
                        && !x.Payments.Any(p => p.Status == PaymentStatus.Paid))
            .OrderBy(x => x.CreatedAt)
            .Select(x => x.Id)
            .Take(_batchSize)
            .ToListAsync(cancellationToken);

        var expired = 0;

        foreach (var id in ids)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                if (await ExpireAsync(id))
                {
                    expired++;
                }
            }
            catch (ClientException ex)
            {
                _logger.LogWarning("Unpaid reservation {ReservationId} was not cancelled yet: {Message}", id, ex.Message);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Failed to cancel unpaid reservation {ReservationId}.", id);
            }
            finally
            {
                _pendingEmails.Clear();
                _dbContext.ChangeTracker.Clear();
            }
        }

        return expired;
    }

    public async Task<int> SendPickupRemindersAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var pickupBefore = now.AddHours(ReservationRules.PickupReminderHours);

        var reservations = await _dbContext.Reservations
            .AsNoTracking()
            .Where(x => x.Status == ReservationStatus.Confirmed
                        && x.ReminderSentAt == null
                        && x.PickupAt > now
                        && x.PickupAt <= pickupBefore)
            .OrderBy(x => x.PickupAt)
            .Take(_batchSize)
            .Select(x => new
            {
                Reservation = x,
                VehicleName = x.Vehicle.VehicleModel.Brand.Name + " " + x.Vehicle.VehicleModel.Name
            })
            .ToListAsync(cancellationToken);

        if (reservations.Count == 0)
        {
            return 0;
        }

        var ids = reservations.Select(x => x.Reservation.Id).ToList();
        var sentAt = DateTime.UtcNow;

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        await _dbContext.Reservations
            .Where(x => ids.Contains(x.Id) && x.Status == ReservationStatus.Confirmed && x.ReminderSentAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ReminderSentAt, sentAt), cancellationToken);

        var sentIds = await _dbContext.Reservations
            .Where(x => ids.Contains(x.Id) && x.ReminderSentAt == sentAt)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        _dbContext.Notifications.AddRange(reservations
            .Where(x => sentIds.Contains(x.Reservation.Id))
            .Select(x => ReservationNotifications.PickupReminder(x.Reservation, x.VehicleName)));

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return sentIds.Count;
    }

    private async Task<bool> ExpireAsync(int id)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var reservation = await _dbContext.Reservations
            .FromSql($"SELECT * FROM Reservations WITH (UPDLOCK, ROWLOCK) WHERE Id = {id}")
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync();

        if (reservation == null)
        {
            return false;
        }

        var expired = await _reservationState.GetReservationState(reservation.Status).ExpireAsync(reservation);

        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        await _pendingEmails.PublishAsync();

        if (expired)
        {
            _logger.LogInformation("Reservation {ReservationId} cancelled: not paid within {Minutes} minutes.",
                id, PaymentRules.PaymentDeadlineMinutes);
        }

        return expired;
    }
}
