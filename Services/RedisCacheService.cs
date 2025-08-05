using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace PaymentGatewayPortal.Services
{
    public interface IRedisCacheService
    {
        Task SetCacheAsync<T>(string key, T value, TimeSpan? expirationTime = null);
        Task<T?> GetCacheAsync<T>(string key);
        Task RemoveCacheAsync(string key);
    }
    public class RedisCacheService : IRedisCacheService
    {
        private readonly IServiceProvider _serviceProvider;
        public RedisCacheService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public async Task SetCacheAsync<T>(string key, T value, TimeSpan? expirationTime = null)
        {
            var serializedValue = JsonSerializer.Serialize(value);
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expirationTime ?? TimeSpan.FromMinutes(30)
            };
            var cacheService = _serviceProvider.GetService<IDistributedCache>();
            await cacheService.SetStringAsync(key, serializedValue, options);
        }

        public async Task<T?> GetCacheAsync<T>(string key)
        {
            var cacheService = _serviceProvider.GetService<IDistributedCache>();
            var serializedValue = await cacheService.GetStringAsync(key);

            if (string.IsNullOrEmpty(serializedValue))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(serializedValue);
        }

        // Xóa cache theo key
        public async Task RemoveCacheAsync(string key)
        {
            var cacheService = _serviceProvider.GetService<IDistributedCache>();
            await cacheService.RemoveAsync(key);
        }
    }
}
