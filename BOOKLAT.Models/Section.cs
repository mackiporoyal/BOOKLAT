namespace BOOKLAT.Models;

public class Section
{
    public int Id { get; set; }
    public string SectionName { get; set; } = string.Empty;

    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
}