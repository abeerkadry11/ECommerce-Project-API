
using ECommerce.Domain.Contracts;
using ECommerce.Persistence.Data.DataSeed;
using ECommerce.Persistence.Data.DbContexts;
using ECommerce.Persistence.Repositories;
using ECommerce.Services;
using ECommerce.Services.MappingProfiles;
using ECommerce.Services_Abstraction;
using ECommerce.Web.Extentions;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Reflection;

namespace ECommerce.Web
{
    public class Program
    {
        // API 04
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Add Services To The Container

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreDbContext>(opt =>
            {
                opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IDataInitializer, DataInitializer>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


            //builder.Services.AddAutoMapper(X => X.AddProfile<ProductProfile>());
            //// Valid For Only Development And Testing Not For Production
            //builder.Services.AddAutoMapper(X => X.LicenseKey = "<LICENSE_KEY>", typeof(ProductProfile).Assembly);

            builder.Services.AddAutoMapper(typeof(ServiceAssemblyPublic).Assembly); 
            builder.Services.AddTransient<ProductPictureUrlResolver>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddSingleton<IConnectionMultiplexer>(SP =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")!);
            });
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddScoped<IBasketService, BasketService>();

            #endregion

            var app = builder.Build();

            #region Data Seed

            //using var Scope = app.Services.CreateScope();
            //var DbContext = Scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            //if (DbContext.Database.GetPendingMigrations().Any())
            //{
            //    DbContext.Database.Migrate();
            //}

            //// Or
            //app.MigrateDataBase();

            ////var DataInitializerService = Scope.ServiceProvider.GetRequiredService<IDataInitializer>();

            ////DataInitializerService.Initialize();

            //// Or
            //app.SeedDatabase();

            //// Or By Return WebApplication To Chain The Methods

            await app.MigrateDataBaseAsync();
            await app.SeedDatabaseAsync();

            #endregion


            #region Configure The HTTP requests Pipeline

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAuthorization();

            app.MapControllers();

            #endregion

            await app.RunAsync();
        }
    }
}
