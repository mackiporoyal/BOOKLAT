using BOOKLAT.Database;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.UI;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static async Task Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        var options = new DbContextOptionsBuilder<BooklatDbContext>()
            .UseSqlServer(BooklatDbContext.DefaultLocalDbConnectionString)
            .Options;

        await using var db = new BooklatDbContext(options);
        await BooklatDbSeeder.SeedAsync(db);

        _ = new DashboardService();
        Application.Run(new frmMain());
    }
}