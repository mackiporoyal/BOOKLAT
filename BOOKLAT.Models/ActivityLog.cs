namespace BOOKLAT.Models;

public class ActivityLog
{
    public int Id { get; set; }
    public int StaffId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;

    public Staff Staff { get; set; } = null!;
}