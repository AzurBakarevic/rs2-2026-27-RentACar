namespace RentACar.Services.Helpers;

public record EquipmentBooking(int EquipmentId, int Quantity, DateTime PickupAt, DateTime ReturnAt);
