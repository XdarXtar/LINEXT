namespace LINEXT.Services
{
    public class SimpleCache<T>
    {
        private T _cachedValue;
        private DateTime _cacheTime;
        private readonly TimeSpan _cacheDuration;
        private readonly object _lock = new object();

        public SimpleCache(TimeSpan cacheDuration)
        {
            _cacheDuration = cacheDuration;
            _cacheTime = DateTime.MinValue;
        }

        public bool TryGetValue(out T value)
        {
            lock (_lock)
            {
                if (DateTime.Now - _cacheTime < _cacheDuration)
                {
                    value = _cachedValue;
                    return true;
                }
                value = default(T);
                return false;
            }
        }

        public void Set(T value)
        {
            lock (_lock)
            {
                _cachedValue = value;
                _cacheTime = DateTime.Now;
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _cachedValue = default(T);
                _cacheTime = DateTime.MinValue;
            }
        }
    }
}