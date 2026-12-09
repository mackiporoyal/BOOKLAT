using BOOKLAT.Database;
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

            _ = new BOOKLAT.Database.DashboardService();
            Application.Run(new Form1());
        }
    }
}