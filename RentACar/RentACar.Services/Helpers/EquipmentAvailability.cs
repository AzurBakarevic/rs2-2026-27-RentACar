namespace RentACar.Services.Helpers;

public static class EquipmentAvailability
{
    public static int GetPeakBookedQuantity(List<EquipmentBooking> bookings, DateTime from, DateTime to)
    {
        return bookings
            .Select(x => x.PickupAt)
            .Where(x => x > from && x < to)
            .Append(from)
            .Max(moment => bookings.Where(x => x.PickupAt <= moment && moment < x.ReturnAt).Sum(x => x.Quantity));
    }

    public static int GetPeakBookedQuantity(List<EquipmentBooking> bookings)
    {
        return bookings.Count == 0
            ? 0
            : GetPeakBookedQuantity(bookings, bookings.Min(x => x.PickupAt), bookings.Max(x => x.ReturnAt));
    }
}
