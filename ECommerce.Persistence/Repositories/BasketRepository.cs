using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase database;

        public BasketRepository(IConnectionMultiplexer _connectionMultiplexer)
        {
            database = _connectionMultiplexer.GetDatabase();
        }
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket Basket, TimeSpan TimeToLive = default)
        {
            var JsonBasket = JsonSerializer.Serialize(Basket);
            var IsCreatedOrUpdated = await database.StringSetAsync(Basket.Id, JsonBasket,
                (TimeToLive == default) ? TimeSpan.FromDays(7) : TimeToLive);

            if (IsCreatedOrUpdated)
            {
                return await GetBasketAsync(Basket.Id);
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> DeleteBasketAsync(string BasketId) => await database.KeyDeleteAsync(BasketId);


        public async Task<CustomerBasket?> GetBasketAsync(string BasketId)
        {
            var Basket = await database.StringGetAsync(BasketId);
            if (Basket.IsNullOrEmpty)
                return null;
            else
                return JsonSerializer.Deserialize<CustomerBasket>(Basket!);
        }
    }
}
