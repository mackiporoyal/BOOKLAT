namespace BOOKLAT.Models;

public class Category
{
    public string Id { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<BookMaster> Books { get; set; } = new List<BookMaster>();
}