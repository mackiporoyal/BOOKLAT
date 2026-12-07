using System;
using System.Threading.Tasks;
using BOOKLAT.Database;
using Microsoft.EntityFrameworkCore;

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

            Application.Run(new Form1());
        }
    }
}