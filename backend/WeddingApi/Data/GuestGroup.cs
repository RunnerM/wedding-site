public class GuestGroup
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<Guest> Guests { get; set; } = new List<Guest>();
}