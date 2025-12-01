using AutoMapper;
using Store.Domain.Contracts;
using Store.Service.Abstractions.Cashes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Cashes
{
    public class CacheService(ICacheRepository cacheRepository) : ICacheService
    {
        public async Task<string?> GetAsync(string key)
        {
            var res = await cacheRepository.GetAsync(key);  
            return res;
        }

        public Task RemoveAsync(string key)
        {
            throw new NotImplementedException();
        }

        public Task SetAsync(string key, object value, TimeSpan duration)
        {
            var res = cacheRepository.SetAsync(key, value, duration);
            return res;
        }
    }
}
