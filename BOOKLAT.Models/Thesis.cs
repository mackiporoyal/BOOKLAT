namespace BOOKLAT.Models;

public class Thesis
{
    public int Id { get; set; }
    public int AddedByStaffId { get; set; }
    public int? DeletedByStaffId { get; set; }
    public bool IsActive { get; set; } = true;
    public string Title { get; set; } = string.Empty;
    public string Abstract { get; set; } = string.Empty;
    public string FileLink { get; set; } = string.Empty;

    public Staff AddedByStaff { get; set; } = null!;
    public Staff? DeletedByStaff { get; set; }
}