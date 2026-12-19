using System.Text.Json.Serialization;

public class Guest
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public bool IsAttending { get; set; }
    public string? DietaryRestrictions { get; set; }

    public Guid? GuestGroupId { get; set; }
    [JsonIgnore]
    public GuestGroup? GuestGroup { get; set; } = null!;
}