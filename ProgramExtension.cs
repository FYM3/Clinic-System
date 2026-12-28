using ClinicSystem_Part01.Context;
using ClinicSystem_Part01.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem_Part01
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrationAndSeedAsync(this WebApplication app)
        {
            using var scop = app.Services.CreateScope();

            var dbContext = scop.ServiceProvider.GetRequiredService<ClinicDbContext>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if (pending.Count > 0)
                await dbContext.Database.MigrateAsync();

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "Files");

            await ClinicDataSeeding.SeedAsync(dbContext, folderPath);

            return app;
        }

    }
}
