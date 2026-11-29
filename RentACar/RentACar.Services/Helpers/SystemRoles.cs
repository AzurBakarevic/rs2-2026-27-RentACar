using RentACar.Model.Constants;

namespace RentACar.Services.Helpers;

public static class SystemRoles
{
    public const string LockedReason = "Sistemska uloga se ne može mijenjati ni brisati jer o njenom nazivu zavisi pristup aplikaciji.";

    public static readonly string[] Names = [RoleNames.Administrator, RoleNames.Customer];
}
