using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RentACar.Model.Enums;
using RentACar.Model.Requests;
using RentACar.Services.Database;
using RentACar.Services.Helpers;
using RentACar.Services.Implementations;
using RentACar.Services.Interfaces;

namespace RentACar.Services.ReservationStateMachine;

public class InitialReservationState : BaseReservationState
{
    private readonly ReservationCalculator _calculator;

    public InitialReservationState(
        RentACarDbContext dbContext,
        IAuthenticatedUserAccessor authenticatedUser,
        IServiceProvider serviceProvider,
        ReservationCalculator calculator) : base(dbContext, authenticatedUser, serviceProvider)
    {
        _calculator = calculator;
    }

    public override async Task<Reservation> InsertAsync(ReservationInsertRequest request)
    {
        var userId = AuthenticatedUser.GetUserId() ?? throw new UnauthorizedAccessException();

        await LockAsync(userId, request);

        var calculation = await _calculator.CalculateAsync(userId, request);
        var now = DateTime.UtcNow;

        var reservation = new Reservation
        {
            UserId = userId,
            VehicleId = calculation.VehicleId,
            PickupAt = AgencyTime.AsUtc(request.PickupAt),
            ReturnAt = AgencyTime.AsUtc(request.ReturnAt),
            RentalDays = calculation.RentalDays,
            VehiclePrice = calculation.VehiclePrice,
            SeasonalSurcharge = calculation.SeasonalSurcharge,
            EquipmentPrice = calculation.EquipmentPrice,
            TotalPrice = calculation.TotalPrice,
            Status = ReservationStatus.Pending,
            CreatedAt = now,
            Equipment = calculation.Equipment
                .Select(x => new ReservationEquipment
                {
                    EquipmentId = x.EquipmentId,
                    Quantity = x.Quantity,
                    PricePerDay = x.PricePerDay
                })
                .ToList()
        };

        reservation.StatusHistory.Add(new ReservationStatusHistory
        {
            OldStatus = null,
            NewStatus = ReservationStatus.Pending,
            ChangedAt = now,
            ChangedByUserId = userId
        });

        DbContext.Reservations.Add(reservation);
        DbContext.Notifications.Add(ReservationNotifications.Created(reservation, calculation.VehicleName));

        return reservation;
    }

    private async Task LockAsync(int userId, ReservationInsertRequest request)
    {
        await DbContext.Database.ExecuteSqlAsync($"SELECT Id FROM Users WITH (UPDLOCK, ROWLOCK) WHERE Id = {userId}");
        await DbContext.Database.ExecuteSqlAsync($"SELECT Id FROM Vehicles WITH (UPDLOCK, ROWLOCK) WHERE Id = {request.VehicleId}");

        var equipmentIds = (request.Equipment ?? []).Select(x => x.EquipmentId).Distinct().Order().ToList();

        if (equipmentIds.Count > 0)
        {
            var equipmentIdsJson = JsonSerializer.Serialize(equipmentIds);

            await DbContext.Database.ExecuteSqlAsync(
                $"SELECT Id FROM Equipment WITH (UPDLOCK, ROWLOCK, FORCESEEK) WHERE Id IN (SELECT CAST([value] AS int) FROM OPENJSON({equipmentIdsJson}))");
        }
    }
}
