namespace RentACar.Model.Responses;

public class RoleResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public string? EditBlockedReason { get; set; }
    public string? DeleteBlockedReason { get; set; }
}
