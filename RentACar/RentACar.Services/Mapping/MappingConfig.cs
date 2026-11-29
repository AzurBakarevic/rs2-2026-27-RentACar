using Mapster;
using RentACar.Model.Enums;
using RentACar.Model.Responses;
using RentACar.Services.Database;
using RentACar.Services.Helpers;

namespace RentACar.Services.Mapping;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Vehicle, VehicleResponse>()
            .Map(dest => dest.BrandId, src => src.VehicleModel.BrandId)
            .Map(dest => dest.BrandName, src => src.VehicleModel.Brand.Name)
            .Map(dest => dest.HasImage, src => src.Image != null)
            .Map(dest => dest.AverageRating,
                src => src.Reservations.Where(r => r.Review != null).Average(r => (double?)r.Review!.Rating))
            .Map(dest => dest.ReviewCount, src => src.Reservations.Count(r => r.Review != null))
            .Map(dest => dest.DeleteBlockedReason,
                src => src.Reservations.Any() ? DeleteBlockedReasons.VehicleHasReservations : null);

        config.NewConfig<Role, RoleResponse>()
            .Map(dest => dest.EditBlockedReason,
                src => SystemRoles.Names.Contains(src.Name) ? SystemRoles.LockedReason : null)
            .Map(dest => dest.DeleteBlockedReason,
                src => SystemRoles.Names.Contains(src.Name) ? SystemRoles.LockedReason
                    : src.Users.Any() ? DeleteBlockedReasons.RoleInUse : null);

        config.NewConfig<Brand, BrandResponse>()
            .Map(dest => dest.DeleteBlockedReason,
                src => src.Models.Any() ? DeleteBlockedReasons.BrandHasModels : null);

        config.NewConfig<VehicleModel, VehicleModelResponse>()
            .Map(dest => dest.DeleteBlockedReason,
                src => src.Vehicles.Any() ? DeleteBlockedReasons.VehicleModelInUse : null);

        config.NewConfig<Category, CategoryResponse>()
            .Map(dest => dest.DeleteBlockedReason,
                src => src.Vehicles.Any() ? DeleteBlockedReasons.CategoryInUse : null);

        config.NewConfig<FuelType, FuelTypeResponse>()
            .Map(dest => dest.DeleteBlockedReason,
                src => src.Vehicles.Any() ? DeleteBlockedReasons.FuelTypeInUse : null);

        config.NewConfig<TransmissionType, TransmissionTypeResponse>()
            .Map(dest => dest.DeleteBlockedReason,
                src => src.Vehicles.Any() ? DeleteBlockedReasons.TransmissionTypeInUse : null);

        config.NewConfig<Equipment, EquipmentResponse>()
            .Map(dest => dest.DeleteBlockedReason,
                src => src.ReservationItems.Any() ? DeleteBlockedReasons.EquipmentInUse : null);

        config.NewConfig<User, UserResponse>()
            .Map(dest => dest.HasProfileImage, src => src.ProfileImage != null)
            .Map(dest => dest.ActiveReservationCount,
                src => src.Reservations.Count(r => ReservationStatuses.Active.Contains(r.Status)))
            .Ignore(dest => dest.DeleteBlockedReason!);

        config.NewConfig<VehicleMaintenance, VehicleMaintenanceResponse>()
            .Map(dest => dest.VehicleName, src => src.Vehicle.VehicleModel.Brand.Name + " " + src.Vehicle.VehicleModel.Name)
            .Map(dest => dest.VehicleHasImage, src => src.Vehicle.Image != null);

        config.NewConfig<Reservation, ReservationResponse>()
            .Map(dest => dest.UserFullName, src => src.User.FirstName + " " + src.User.LastName)
            .Map(dest => dest.UserHasImage, src => !src.User.IsDeleted && src.User.ProfileImage != null)
            .Map(dest => dest.VehicleName, src => src.Vehicle.VehicleModel.Brand.Name + " " + src.Vehicle.VehicleModel.Name)
            .Map(dest => dest.VehicleHasImage, src => src.Vehicle.Image != null)
            .Map(dest => dest.IsPaid, src => src.Payments.Any(p => p.Status == PaymentStatus.Paid))
            .Map(dest => dest.HasReview, src => src.Review != null)
            .Map(dest => dest.CancellationReason,
                src => src.StatusHistory.Where(h => h.NewStatus == ReservationStatus.Cancelled).Select(h => h.Reason).FirstOrDefault())
            .Ignore(dest => dest.AllowedActions)
            .Ignore(dest => dest.ActionBlockedReasons)
            .Ignore(dest => dest.PaymentDeadline)
            .Ignore(dest => dest.Payment!)
            .Ignore(dest => dest.Equipment!)
            .Ignore(dest => dest.StatusHistory!);

        config.NewConfig<Review, ReviewResponse>()
            .Map(dest => dest.UserId, src => src.Reservation.UserId)
            .Map(dest => dest.UserFullName, src => src.Reservation.User.FirstName + " " + src.Reservation.User.LastName)
            .Map(dest => dest.UserHasImage, src => !src.Reservation.User.IsDeleted && src.Reservation.User.ProfileImage != null)
            .Map(dest => dest.VehicleId, src => src.Reservation.VehicleId)
            .Map(dest => dest.VehicleName,
                src => src.Reservation.Vehicle.VehicleModel.Brand.Name + " " + src.Reservation.Vehicle.VehicleModel.Name)
            .Map(dest => dest.VehicleRegistrationNumber, src => src.Reservation.Vehicle.RegistrationNumber)
            .Map(dest => dest.VehicleHasImage, src => src.Reservation.Vehicle.Image != null);

        config.NewConfig<ReservationEquipment, ReservationEquipmentResponse>()
            .Map(dest => dest.TotalPrice, src => src.Quantity * src.PricePerDay * src.Reservation.RentalDays);

        config.NewConfig<ReservationStatusHistory, ReservationStatusHistoryResponse>()
            .Map(dest => dest.ChangedByName,
                src => src.ChangedByUser != null ? src.ChangedByUser.FirstName + " " + src.ChangedByUser.LastName : null);
    }
}
