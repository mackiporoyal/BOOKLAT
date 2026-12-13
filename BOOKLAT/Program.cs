using BOOKLAT.Database;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.UI;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        var options = new DbContextOptionsBuilder<BooklatDbContext>()
            .UseSqlServer(BooklatDbContext.DefaultLocalDbConnectionString)
            .Options;

        using var db = new BooklatDbContext(options);
        BooklatDbSeeder.SeedAsync(db).GetAwaiter().GetResult();

        _ = new DashboardService();
        Application.Run(new frmMain());
    }
}