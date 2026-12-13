using BOOKLAT.Database;
using BOOKLAT.Cores;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace BOOKLAT
{
    internal static class Program
    {
        [STAThread]
        static async Task Main()
        {
            ApplicationConfiguration.Initialize();

            var options = new DbContextOptionsBuilder<BooklatDbContext>()
                .UseSqlServer(BooklatDbContext.DefaultLocalDbConnectionString)
                .Options;

            await using var db = new BooklatDbContext(options);
            await BooklatDbSeeder.SeedAsync(db);

            // _ = new BOOKLAT.Database.DashboardService();
            // await new ConsoleReport(db).PrintAllAsync();

            using BooklatDbContext context = new(options);

            try
            {
                await new Dashboard(db).PrintDashboardOutputAsync();
                await new CatalogBrowseService(db).PrintBrowseOutputAsync();
                await new ScannerService(db).PrintScannerOutputAsync("978-0-13-235088-4");
                await new ReturnService(db).PrintReturnOutputAsync("ACC-001", DateTime.Today.AddDays(-2), DateTime.Today);
                await new LibraryManageService(db).PrintManageOutputAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SERVICE PRINT ERROR: {ex.Message}");
                Debug.WriteLine($"SERVICE PRINT ERROR: {ex}");
            }

            Application.Run(new Form1());
        }
    }
}