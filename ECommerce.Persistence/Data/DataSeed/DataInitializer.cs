using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbContext dbContext;

        public DataInitializer(StoreDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public async Task InitializeAsync()
        {
            try
            {
                var HasProducts = await dbContext.Products.AnyAsync();
                var HasBrands = await dbContext.ProductBrands.AnyAsync();
                var HasTypes = await dbContext.ProductTypes.AnyAsync();

                if (HasProducts && HasBrands && HasTypes) return;

                // Brands + Types First Then Products
                if(!HasBrands)
                {
                    await SeedDataFromJsonAsync<ProductBrand,int>("brands.json",dbContext.ProductBrands);
                }
                if(!HasTypes)
                {
                    await SeedDataFromJsonAsync<ProductType,int>("types.json",dbContext.ProductTypes);
                }

                await dbContext.SaveChangesAsync();

                if (!HasProducts)
                {
                    await SeedDataFromJsonAsync<Product,int>("products.json",dbContext.Products);
                }

                await dbContext.SaveChangesAsync();

            }
            catch(Exception ex)
            {
                Console.WriteLine($"DataSeed Failed: {ex}");
                return;
            }

        }

        private async Task SeedDataFromJsonAsync<T,TKey>(string fileName , DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            // D:\Route_Aliaa_Tarek\Eng Aliaa Tarek\08 Web API\Project\ECommerce Solution\ECommerce.Persistence\Data\DataSeed\JSONFiles\brands.json
            // D:\Route_Aliaa_Tarek\Eng Aliaa Tarek\08 Web API\Project\ECommerce Solution\ECommerce.Persistence\Data\DataSeed\JSON Files\brands.json

            var FilePath = @"..\ECommerce.Persistence\Data\DataSeed\JSONFiles\"+fileName;
            if(!File.Exists(FilePath)) throw new FileNotFoundException($"File {fileName} Is not Found");
            
            try
            {
                //var Data = File.ReadAllText(FilePath); // Will Read The Whole File Content As A String
                //// Will Take Along Time To Read The ALl Data

                using var DataStream = File.OpenRead(FilePath);

                var data = await JsonSerializer.DeserializeAsync<List<T>>(DataStream , new JsonSerializerOptions()
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (data is not null)
                {
                    await dbset.AddRangeAsync(data);
                }

            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error While Reading Json File: {ex}");
                return;
            }

        }
    }
}
