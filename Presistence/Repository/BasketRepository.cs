using StackExchange.Redis;
using Store.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Store.Persistence.Repository
{
    public class BasketRepository(IConnectionMultiplexer _connection) : IBasketRepository
    {
        private readonly IDatabase _database = _connection.GetDatabase();
        public async Task<CustomerBasket?> GetBasketAsync(string basketId)
        {
            var radisValue = await  _database.StringGetAsync(basketId);
            if (radisValue.IsNullOrEmpty) return null;

            var basket = JsonSerializer.Deserialize<CustomerBasket> (radisValue);
            if (basket == null) return null;
            return basket;
        }
        public async Task<CustomerBasket> UpdateBasketAsync(CustomerBasket basket, TimeSpan duration)
        {
            var redisValue = JsonSerializer.Serialize(basket);
            var Created =  await _database.StringSetAsync(basket.Id, redisValue, duration);
            if (!Created) return null;

            return await GetBasketAsync(basket.Id);


        }
        public async Task<bool> DeleteBasketAsync(string basketId)
        {
            return await _database.KeyDeleteAsync(basketId);
        }


    }
}
