using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Persistence.Data.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Data.DbContexts
{
    public class StoreDbContext : DbContext
    {

        // InsteadOf OnConfiguring method, we will use Dependency Injection to provide the options
        public StoreDbContext(DbContextOptions options):base(options)
        {
            
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {

            // If The Configurations Are Many, We Can Apply Them All Using The Following Method
            // And If They Are In Different Assemblies, We Can Specify The Assembly As Well

            ////modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductConfiguration).Assembly);


            // Apply all configurations from the current assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());







        }

        #region DbSets
        public DbSet<Product> Products{ get; set; }
        public DbSet<ProductType> ProductTypes{ get; set; }
        public DbSet<ProductBrand>  ProductBrands{ get; set; }

        #endregion

    }
}
