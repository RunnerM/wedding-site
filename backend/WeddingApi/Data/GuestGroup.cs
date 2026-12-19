public class GuestGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<Guest> Guests { get; set; } = new List<Guest>();
}