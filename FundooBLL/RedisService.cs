using StackExchange.Redis;
using System.Text.Json;

namespace Business_Logic_Layer
{
    public class RedisService
    {
        private readonly IDatabase _db;

        public RedisService(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        // SET (no expiry here)
        public bool Set<T>(string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            return _db.StringSet(key, json);
        }

        // SET with expiry (separate call)
        public bool SetWithExpiry<T>(string key, T value, TimeSpan expiry)
        {
            var json = JsonSerializer.Serialize(value);

            var result = _db.StringSet(key, json);
            _db.KeyExpire(key, expiry);

            return result;
        }

        // GET
        public T? Get<T>(string key)
        {
            var value = _db.StringGet(key);

            if (value.IsNullOrEmpty)
                return default;

            return JsonSerializer.Deserialize<T>(value!);
        }

        // DELETE
        public bool Remove(string key)
        {
            return _db.KeyDelete(key);
        }

        // EXISTS
        public bool Exists(string key)
        {
            return _db.KeyExists(key);
        }
    }
}
