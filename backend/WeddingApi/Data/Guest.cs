public class Guest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public bool IsAttending { get; set; }
    public string? DietaryRestrictions { get; set; }

    public int? GuestGroupId { get; set; }
    public GuestGroup? GuestGroup { get; set; } = null!;
}