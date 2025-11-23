using ECommerce.Domain.Contracts;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Extentions
{
    public static class WebApplicationRegisteration
    {
        public async static Task<WebApplication> MigrateDataBaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            //if (dbContext.Database.GetPendingMigrationsAsync().Result.Any())

            var Pending = await dbContext.Database.GetPendingMigrationsAsync();
            if (Pending.Any())
            {
                await dbContext.Database.MigrateAsync();
            }
            return app;
        }   

        public async static Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dataInitializer = scope.ServiceProvider.GetRequiredService<IDataInitializer>();
            await dataInitializer.InitializeAsync();
            return app;
        }
    }
}
