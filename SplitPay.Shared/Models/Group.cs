namespace SplitPay.Shared.Models;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string JoinCode { get; set; } = Guid.NewGuid().ToString()[..8];
    public int AdminUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}