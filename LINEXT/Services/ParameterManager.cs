
using System;
using System.Collections.Generic;
using LINEXT.Models;
using LINEXT.Services;
using LINEXT.Notifications;

namespace LINEXT.Services
{
    public class ParameterManager : IDisposable
    {
        private static ParameterManager _instance;
        private static readonly object _lock = new object();

        private readonly LinextParameterService _service;
        private readonly SimpleCache<List<LinextParameter>> _cache;
        private OracleNotificationListener _notificationListener;
        private readonly string _connectionString;

        // Event for parameter changes
        public event EventHandler<ParameterChangedEventArgs> ParametersChanged;

        public static ParameterManager Instance
        {
            get
            {
                if (_instance == null)
                    throw new InvalidOperationException("ParameterManager henüz initialize edilmedi. Program başında Initialize(connectionString) çağrın.");
                return _instance;
            }
        }

        /// <summary>
        /// ParameterManager'ı başlatır. Sadece bir kez çağrılmalı.
        /// </summary>
        public static void Initialize(string connectionString, bool enableAutoUpdate = true)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string boş olamaz.", nameof(connectionString));

            if (_instance != null)
            {
                Console.WriteLine("[ParameterManager] Already initialized, skipping...");
                return;
            }

            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new ParameterManager(connectionString, enableAutoUpdate);
                }
            }
        }

        private ParameterManager(string connectionString, bool enableAutoUpdate)
        {
            _connectionString = connectionString;
            _service = new LinextParameterService(connectionString);
            _cache = new SimpleCache<List<LinextParameter>>(TimeSpan.FromMinutes(30));

            // İlk yükleme
            LoadParameters();

            // Auto-update özelliğini başlat
            if (enableAutoUpdate)
            {
                StartAutoUpdate();
            }
        }

        /// <summary>
        /// Otomatik güncellemeyi başlatır
        /// </summary>
        private void StartAutoUpdate()
        {
            try
            {
                _notificationListener = new OracleNotificationListener(_connectionString);

                // Notification listener'a callback ekle
                _notificationListener.OnParameterChanged += (sender, args) =>
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Parameters changed in database, reloading...");

                    // Eski değerleri sakla (değişiklik karşılaştırması için)
                    var oldParams = GetAll();

                    // Yeni değerleri yükle
                    ReloadOnChange();

                    // Event'i tetikle
                    OnParametersChanged(oldParams, GetAll());
                };

                _notificationListener.StartListening();
                Console.WriteLine("[ParameterManager] Auto-update enabled successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ParameterManager] Warning: Auto-update could not be enabled: {ex.Message}");
                Console.WriteLine("[ParameterManager] Parameters will need to be manually refreshed");
            }
        }

        /// <summary>
        /// Tüm parametreleri döndürür (cache'den veya yeniden yükler)
        /// </summary>
        public List<LinextParameter> GetAll()
        {
            if (_cache.TryGetValue(out var parameters))
                return parameters;

            // Cache boşsa veriyi yenile
            LoadParameters();

            // Yeniden dene
            if (_cache.TryGetValue(out parameters))
                return parameters;

            return new List<LinextParameter>();
        }

        /// <summary>
        /// Belirli bir parametre değerini döndürür
        /// </summary>
        public object GetValue(string machineId, string group, string name)
        {
            var parameters = GetAll();
            var param = parameters.Find(p =>
                p.MachineId == machineId &&
                p.ParameterGroup == group &&
                p.ParameterName == name);

            return param?.ParsedValue;
        }

        /// <summary>
        /// Tip güvenli parametre değeri döndürür
        /// </summary>
        public T GetValue<T>(string machineId, string group, string name, T defaultValue = default)
        {
            var value = GetValue(machineId, group, name);
            if (value == null)
                return defaultValue;

            try
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// Parametreleri veritabanından yükler
        /// </summary>
        public void LoadParameters()
        {
            try
            {
                var parameters = _service.GetParameters();
                _cache.Set(parameters);
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Parameters loaded: {parameters.Count} items");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ParameterManager] Error loading parameters: {ex.Message}");
            }
        }

        /// <summary>
        /// Değişiklik algılandığında çağrılır
        /// </summary>
        public void ReloadOnChange()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Reloading parameters due to DB change...");

            // Cache'i temizle
            _cache.Clear();

            // Yeniden yükle
            LoadParameters();
        }

        /// <summary>
        /// Manuel olarak parametreleri yeniler
        /// </summary>
        public void RefreshManually()
        {
            Console.WriteLine("[ParameterManager] Manual refresh requested");
            ReloadOnChange();
        }

        /// <summary>
        /// Parametre değişiklik event'ini tetikler
        /// </summary>
        private void OnParametersChanged(List<LinextParameter> oldParams, List<LinextParameter> newParams)
        {
            ParametersChanged?.Invoke(this, new ParameterChangedEventArgs
            {
                OldParameters = oldParams,
                NewParameters = newParams,
                ChangedAt = DateTime.Now
            });
        }

        /// <summary>
        /// Cleanup
        /// </summary>
        public void Dispose()
        {
            try
            {
                _notificationListener?.StopListening();
                _notificationListener?.Dispose();
                _notificationListener = null;

                Console.WriteLine("[ParameterManager] Disposed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ParameterManager] Error during dispose: {ex.Message}");
            }
        }

        /// <summary>
        /// Uygulama kapanırken çağrılmalı
        /// </summary>
        public static void Shutdown()
        {
            if (_instance != null)
            {
                _instance.Dispose();
                _instance = null;
            }
        }
    }

    /// <summary>
    /// Parametre değişiklik event argümanları
    /// </summary>
    public class ParameterChangedEventArgs : EventArgs
    {
        public List<LinextParameter> OldParameters { get; set; }
        public List<LinextParameter> NewParameters { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}