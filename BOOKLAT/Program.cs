using BOOKLAT.Database;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        AppDomain.CurrentDomain.SetData("DataDirectory", AppContext.BaseDirectory);

        ApplicationConfiguration.Initialize();

        using var db = new BooklatDbContext();
        db.Database.Migrate();

        Application.Run(new Form1());
    }
}