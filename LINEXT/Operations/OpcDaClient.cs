// Tüm OPC DA Kütüphanesi - Tek Dosya (External bağımlılık yok)
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OPCAutomation;
using OPCServer = RsiOPCAuto.OPCServer;
using OPCGroups = RsiOPCAuto.OPCGroups;
using OPCGroup = RsiOPCAuto.OPCGroup;
using OPCItem = RsiOPCAuto.OPCItem;

namespace LINEXT.Operations
{
    #region Logger Interfaces and Implementations

    // Basit ILogger arayüzleri
    public interface ILogger
    {
        void LogDebug(string message);
        void LogInformation(string message);
        void LogWarning(string message);
        void LogError(Exception ex, string message);
        void LogError(string message);
    }

    public interface ILogger<T> : ILogger
    {
    }

    // Null Logger (logging'i devre dışı bırakmak için)
    public class NullLogger<T> : ILogger<T>
    {
        public void LogDebug(string message) { }
        public void LogInformation(string message) { }
        public void LogWarning(string message) { }
        public void LogError(Exception ex, string message) { }
        public void LogError(string message) { }
    }

    // Console Logger
    public class ConsoleLogger<T> : ILogger<T>
    {
        private readonly string _categoryName;

        public ConsoleLogger()
        {
            _categoryName = typeof(T).Name;
        }

        public void LogDebug(string message)
        {
            WriteLog("DEBUG", message);
        }

        public void LogInformation(string message)
        {
            WriteLog("INFO", message);
        }

        public void LogWarning(string message)
        {
            WriteLog("WARN", message, ConsoleColor.Yellow);
        }

        public void LogError(Exception ex, string message)
        {
            WriteLog("ERROR", $"{message} - {ex.Message}", ConsoleColor.Red);
        }

        public void LogError(string message)
        {
            WriteLog("ERROR", message, ConsoleColor.Red);
        }

        private void WriteLog(string level, string message, ConsoleColor? color = null)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logMessage = $"[{timestamp}] [{level}] [{_categoryName}] {message}";

            if (color.HasValue)
            {
                var originalColor = Console.ForegroundColor;
                Console.ForegroundColor = color.Value;
                Console.WriteLine(logMessage);
                Console.ForegroundColor = originalColor;
            }
            else
            {
                Console.WriteLine(logMessage);
            }
        }
    }

    #endregion

    #region OPC Interfaces

    public interface IOpcDaClient : IDisposable
    {
        event EventHandler<OpcDataChangedEventArgs> DataChanged;
        event EventHandler<OpcConnectionStateChangedEventArgs> ConnectionStateChanged;
        event EventHandler<OpcErrorEventArgs> ErrorOccurred;

        bool IsConnected { get; }
        string ServerName { get; }
        OpcConnectionState ConnectionState { get; }

        Task<bool> ConnectAsync(string serverName, string nodeName = "");
        void Disconnect();

        IOpcGroup CreateGroup(string groupName, int updateRate = 1000);
        void RemoveGroup(string groupName);
        IOpcGroup GetGroup(string groupName);

        Task<OpcServerStatus> GetServerStatusAsync();
        Task<List<string>> BrowseServerAsync();
        Task<List<OpcItemInfo>> BrowseItemsAsync(string branch = "");
    }

    public interface IOpcGroup : IDisposable
    {
        event EventHandler<OpcDataChangedEventArgs> DataChanged;
        event EventHandler<OpcErrorEventArgs> ErrorOccurred;

        string Name { get; }
        int UpdateRate { get; set; }
        bool IsActive { get; set; }
        bool IsSubscribed { get; set; }

        Task<IOpcItem> AddItemAsync(string itemId, Type dataType = null);
        Task<List<IOpcItem>> AddItemsAsync(params string[] itemIds);
        void RemoveItem(string itemId);
        void RemoveAllItems();

        Task<T> ReadItemAsync<T>(string itemId);
        Task<Dictionary<string, object>> ReadItemsAsync(params string[] itemIds);
        Task<bool> WriteItemAsync<T>(string itemId, T value);
        Task<bool> WriteItemsAsync(Dictionary<string, object> items);

        IOpcItem GetItem(string itemId);
        List<IOpcItem> GetAllItems();
    }

    public interface IOpcItem
    {
        string ItemId { get; }
        int ClientHandle { get; }
        int ServerHandle { get; }
        Type DataType { get; }
        object Value { get; }
        OpcQuality Quality { get; }
        DateTime Timestamp { get; }
        bool HasValue { get; }
    }

    #endregion

    #region OPC Client Implementation

    public class OpcDaClient : IOpcDaClient
    {
        private OPCServer _opcServer;
        private readonly ConcurrentDictionary<string, OpcGroup> _groups;
        private readonly ILogger<OpcDaClient> _logger;
        private readonly OpcConfiguration _configuration;
        private readonly SemaphoreSlim _connectionSemaphore;
        private CancellationTokenSource _reconnectCts;
        private Task _reconnectTask;

        public event EventHandler<OpcDataChangedEventArgs> DataChanged;
        public event EventHandler<OpcConnectionStateChangedEventArgs> ConnectionStateChanged;
        public event EventHandler<OpcErrorEventArgs> ErrorOccurred;

        public bool IsConnected => _opcServer?.ServerState == (int)OPCServerState.OPCRunning;
        public string ServerName { get; private set; }
        public OpcConnectionState ConnectionState { get; private set; }

        public OpcDaClient(ILogger<OpcDaClient> logger = null, OpcConfiguration configuration = null)
        {
            _logger = logger ?? new NullLogger<OpcDaClient>();
            _configuration = configuration ?? new OpcConfiguration();
            _groups = new ConcurrentDictionary<string, OpcGroup>();
            _connectionSemaphore = new SemaphoreSlim(1, 1);
            ConnectionState = OpcConnectionState.Disconnected;
        }

        public async Task<bool> ConnectAsync(string serverName, string nodeName = "")
        {
            await _connectionSemaphore.WaitAsync();
            try
            {
                if (IsConnected)
                {
                    _logger.LogWarning("Already connected to OPC server");
                    return true;
                }

                _logger.LogInformation($"Connecting to OPC server: {serverName}");
                ServerName = serverName;

                _opcServer = new OPCServer();

                await Task.Run(() =>
                {
                    try
                    {
                        _opcServer.Connect(serverName, nodeName);
                        ConnectionState = OpcConnectionState.Connected;
                        OnConnectionStateChanged(OpcConnectionState.Connected);
                        _logger.LogInformation("Successfully connected to OPC server");

                        if (_configuration.EnableAutoReconnect)
                        {
                            StartReconnectMonitor();
                        }
                    }
                    catch (Exception ex)
                    {
                        ConnectionState = OpcConnectionState.Disconnected;
                        _logger.LogError(ex, "Failed to connect to OPC server");
                        OnError("Connection failed", ex);
                        throw;
                    }
                });

                return IsConnected;
            }
            finally
            {
                _connectionSemaphore.Release();
            }
        }

        public void Disconnect()
        {
            _connectionSemaphore.Wait();
            try
            {
                if (!IsConnected) return;

                _logger.LogInformation("Disconnecting from OPC server");

                StopReconnectMonitor();

                foreach (var group in _groups.Values)
                {
                    group.Dispose();
                }
                _groups.Clear();

                _opcServer?.Disconnect();
                _opcServer = null;

                ConnectionState = OpcConnectionState.Disconnected;
                OnConnectionStateChanged(OpcConnectionState.Disconnected);

                _logger.LogInformation("Disconnected from OPC server");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during disconnect");
                OnError("Disconnect error", ex);
            }
            finally
            {
                _connectionSemaphore.Release();
            }
        }

        public IOpcGroup CreateGroup(string groupName, int updateRate = 1000)
        {
            if (!IsConnected)
                throw new InvalidOperationException("Not connected to OPC server");

            if (_groups.ContainsKey(groupName))
                throw new ArgumentException($"Group '{groupName}' already exists");

            var group = new OpcGroup(_opcServer, groupName, updateRate, _logger);
            group.DataChanged += (s, e) => DataChanged?.Invoke(this, e);
            group.ErrorOccurred += (s, e) => ErrorOccurred?.Invoke(this, e);

            if (_groups.TryAdd(groupName, group))
            {
                _logger.LogInformation($"Created OPC group: {groupName}");
                return group;
            }

            throw new InvalidOperationException($"Failed to create group: {groupName}");
        }

        public void RemoveGroup(string groupName)
        {
            if (_groups.TryRemove(groupName, out var group))
            {
                group.Dispose();
                _logger.LogInformation($"Removed OPC group: {groupName}");
            }
        }

        public IOpcGroup GetGroup(string groupName)
        {
            return _groups.TryGetValue(groupName, out var group) ? group : null;
        }

        public async Task<OpcServerStatus> GetServerStatusAsync()
        {
            if (!IsConnected)
                throw new InvalidOperationException("Not connected to OPC server");

            return await Task.Run(() =>
            {
                var status = new OpcServerStatus
                {
                    StartTime = _opcServer.StartTime,
                    CurrentTime = _opcServer.CurrentTime,
                    LastUpdateTime = _opcServer.LastUpdateTime,
                    ServerState = (OpcServerState)_opcServer.ServerState,
                    MajorVersion = _opcServer.MajorVersion,
                    MinorVersion = _opcServer.MinorVersion,
                    BuildNumber = _opcServer.BuildNumber,
                    VendorInfo = _opcServer.VendorInfo
                };
                return status;
            });
        }

        public async Task<List<string>> BrowseServerAsync()
        {
            return await Task.Run(() =>
            {
                var servers = new List<string>();
                var opcServerList = _opcServer ?? new OPCServer();

                object serverList = opcServerList.GetOPCServers();
                if (serverList is Array array)
                {
                    servers.AddRange(array.Cast<string>());
                }

                if (_opcServer == null)
                {
                    opcServerList = null;
                }

                return servers;
            });
        }

        public async Task<List<OpcItemInfo>> BrowseItemsAsync(string branch = "")
        {
            if (!IsConnected)
                throw new InvalidOperationException("Not connected to OPC server");

            return await Task.Run(() =>
            {
                var items = new List<OpcItemInfo>();
                var browser = _opcServer.CreateBrowser();

                if (!string.IsNullOrEmpty(branch))
                {
                    browser.MoveToRoot();
                    browser.MoveDown(branch);
                }

                browser.ShowBranches();
                var branches = browser.Count;
                for (int i = 1; i <= branches; i++)
                {
                    items.Add(new OpcItemInfo
                    {
                        ItemId = browser.Item(i),
                        IsLeaf = false
                    });
                }

                browser.ShowLeafs();
                var leafs = browser.Count;
                for (int i = 1; i <= leafs; i++)
                {
                    items.Add(new OpcItemInfo
                    {
                        ItemId = browser.Item(i),
                        IsLeaf = true
                    });
                }

                return items;
            });
        }

        private void StartReconnectMonitor()
        {
            _reconnectCts = new CancellationTokenSource();
            _reconnectTask = Task.Run(async () =>
            {
                while (!_reconnectCts.Token.IsCancellationRequested)
                {
                    try
                    {
                        try
                        {
                            await Task.Delay(_configuration.ReconnectInterval, _reconnectCts.Token);
                        }
                        catch (OperationCanceledException)
                        {
                            _logger.LogDebug("Reconnect monitor cancelled");
                            break;
                        }

                        if (!IsConnected && ConnectionState != OpcConnectionState.Reconnecting)
                        {
                            _logger.LogWarning("Connection lost, attempting to reconnect...");
                            ConnectionState = OpcConnectionState.Reconnecting;
                            OnConnectionStateChanged(OpcConnectionState.Reconnecting);
                            await ConnectAsync(ServerName);

                            // Restore groups and items
                            foreach (var group in _groups.Values)
                            {
                                await group.RestoreAsync();
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        // Cancellation token iptal edildi - bu normal shutdown durumu
                        _logger.LogDebug("Reconnect monitor cancelled");
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Reconnection attempt failed");
                        // Hata durumunda kısa bir bekleme ekleyin
                        try
                        {
                            await Task.Delay(1000, _reconnectCts.Token);
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                    }
                }
                _logger.LogDebug("Reconnect monitor stopped");
            }, _reconnectCts.Token);
        }

        private void StopReconnectMonitor()
        {
            try
            {
                if (_reconnectCts != null && !_reconnectCts.IsCancellationRequested)
                {
                    _logger.LogDebug("Cancelling reconnect monitor...");
                    _reconnectCts.Cancel();
                }

                if (_reconnectTask != null && !_reconnectTask.IsCompleted)
                {
                    try
                    {
                        // Task'in tamamlanmasını bekle (timeout ile)
                        var waitResult = _reconnectTask.Wait(TimeSpan.FromSeconds(3));
                        if (waitResult)
                        {
                            _logger.LogDebug("Reconnect task completed successfully");
                        }
                        else
                        {
                            _logger.LogWarning("Reconnect task did not complete within timeout");
                        }
                    }
                    catch (AggregateException ex) when (ex.InnerException is OperationCanceledException)
                    {
                        // Bu expected bir durum - task cancel edildi
                        _logger.LogDebug("Reconnect task was cancelled successfully");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"Error waiting for reconnect task completion: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error stopping reconnect monitor");
            }
            finally
            {
                try
                {
                    _reconnectCts?.Dispose();
                    _reconnectCts = null;

                    _reconnectTask?.Dispose();
                    _reconnectTask = null;

                    _logger.LogDebug("Reconnect monitor resources disposed");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Error disposing reconnect monitor resources: {ex.Message}");
                }
            }
        }

        private void OnConnectionStateChanged(OpcConnectionState state)
        {
            ConnectionStateChanged?.Invoke(this, new OpcConnectionStateChangedEventArgs(state));
        }

        private void OnError(string message, Exception exception)
        {
            ErrorOccurred?.Invoke(this, new OpcErrorEventArgs(message, exception));
        }

        public void Dispose()
        {
            try
            {
                _logger.LogDebug("Starting OPC client disposal");

                // Önce reconnect monitor'u durdur
                StopReconnectMonitor();

                // Connection state güncelle
                ConnectionState = OpcConnectionState.Disconnected;
                OnConnectionStateChanged(OpcConnectionState.Disconnected);

                // Groups'ları temizle
                foreach (var group in _groups.Values.ToList())
                {
                    try
                    {
                        group.RemoveAllItems();
                        group.Dispose();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"Error disposing group: {ex.Message}");
                    }
                }
                _groups.Clear();

                // OPC Server bağlantısını kes
                if (_opcServer != null)
                {
                    try
                    {
                        if (IsConnected)
                        {
                            _opcServer.Disconnect();
                            _logger.LogDebug("OPC server disconnected");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"Error disconnecting OPC server: {ex.Message}");
                    }
                    finally
                    {
                        _opcServer = null;
                    }
                }

                _logger.LogInformation("OPC client disposed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during OPC client disposal");
            }
            finally
            {
                try
                {
                    _connectionSemaphore?.Dispose();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Error disposing connection semaphore: {ex.Message}");
                }
            }
        }
    }

    #endregion

    #region OPC Group Implementation

    public class OpcGroup : IOpcGroup
    {
        private readonly OPCServer _opcServer;
        private readonly ILogger _logger;
        private OPCGroup _opcGroup;
        private readonly ConcurrentDictionary<string, OpcItem> _items;
        private readonly object _syncLock = new object();

        public event EventHandler<OpcDataChangedEventArgs> DataChanged;
        public event EventHandler<OpcErrorEventArgs> ErrorOccurred;

        public string Name { get; }

        public int UpdateRate
        {
            get => _opcGroup?.UpdateRate ?? 1000;
            set
            {
                if (_opcGroup != null)
                    _opcGroup.UpdateRate = value;
            }
        }

        public bool IsActive
        {
            get => _opcGroup?.IsActive ?? false;
            set
            {
                if (_opcGroup != null)
                    _opcGroup.IsActive = value;
            }
        }

        public bool IsSubscribed
        {
            get => _opcGroup?.IsSubscribed ?? false;
            set
            {
                if (_opcGroup != null)
                    _opcGroup.IsSubscribed = value;
            }
        }

        internal OpcGroup(OPCServer opcServer, string name, int updateRate, ILogger logger)
        {
            _opcServer = opcServer;
            Name = name;
            _logger = logger;
            _items = new ConcurrentDictionary<string, OpcItem>();

            Initialize(updateRate);
        }

        private void Initialize(int updateRate)
        {
            lock (_syncLock)
            {
                _opcGroup = _opcServer.OPCGroups.Add(Name);
                _opcGroup.UpdateRate = updateRate;
                _opcGroup.IsActive = true;
                _opcGroup.IsSubscribed = true;
                _opcGroup.DataChange += OnDataChange;
            }
        }

        // ====================================================
        // COMPLETE FIXES FOR RSI OPC AUTOMATION COMPATIBILITY
        // ====================================================

        // 1. FIX FOR OpcItem CLASS - Add properties to store COM reference
        public class OpcItem : IOpcItem
        {
            private static int _nextClientHandle = 1;

            public string ItemId { get; }
            public int ClientHandle { get; }
            public int ServerHandle { get; internal set; }
            public Type DataType { get; }
            public object Value { get; private set; }
            public OpcQuality Quality { get; private set; }
            public DateTime Timestamp { get; private set; }
            public bool HasValue { get; private set; }

            // ADD THIS: Store the COM object reference for RSI OPC
            internal object ComObject { get; set; }

            internal OpcItem(string itemId, Type dataType = null)
            {
                ItemId = itemId;
                DataType = dataType ?? typeof(object);
                ClientHandle = Interlocked.Increment(ref _nextClientHandle);
                Quality = OpcQuality.Bad;
            }

            internal void UpdateValue(object value, DateTime timestamp, OpcQuality quality)
            {
                Value = value;
                Timestamp = timestamp;
                Quality = quality;
                HasValue = true;
            }
        }

        // 2. FIX FOR AddItemAsync - Store COM reference
        public async Task<IOpcItem> AddItemAsync(string itemId, Type dataType = null)
        {
            return await Task.Run(() =>
            {
                lock (_syncLock)
                {
                    if (_items.ContainsKey(itemId))
                        throw new ArgumentException($"Item '{itemId}' already exists in group");

                    var item = new OpcItem(itemId, dataType);

                    try
                    {
                        // RSI OPC Automation - AddItem with just itemId and clientHandle
                        var opcItem = _opcGroup.OPCItems.AddItem(itemId, item.ClientHandle);

                        item.ServerHandle = opcItem.ServerHandle;
                        item.ComObject = opcItem; // Store the COM reference

                        _items.TryAdd(itemId, item);
                        _logger.LogDebug($"Added item '{itemId}' to group '{Name}'");

                        return (IOpcItem)item;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error adding item '{itemId}' to group '{Name}'");
                        throw new OpcException($"Failed to add item '{itemId}': {ex.Message}", ex);
                    }
                }
            });
        }

        // 3. FIX FOR AddItemsAsync - Store COM references
        public async Task<List<IOpcItem>> AddItemsAsync(params string[] itemIds)
        {
            return await Task.Run(() =>
            {
                lock (_syncLock)
                {
                    var items = new List<IOpcItem>();
                    var newItems = new List<OpcItem>();

                    foreach (var itemId in itemIds)
                    {
                        if (!_items.ContainsKey(itemId))
                        {
                            newItems.Add(new OpcItem(itemId));
                        }
                    }

                    if (newItems.Count == 0)
                        return items;

                    // RSI OPC Automation requires individual item addition
                    foreach (var newItem in newItems)
                    {
                        try
                        {
                            var opcItem = _opcGroup.OPCItems.AddItem(newItem.ItemId, newItem.ClientHandle);
                            newItem.ServerHandle = opcItem.ServerHandle;
                            newItem.ComObject = opcItem; // Store COM reference

                            _items.TryAdd(newItem.ItemId, newItem);
                            items.Add(newItem);

                            _logger.LogDebug($"Successfully added item '{newItem.ItemId}' to group '{Name}'");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Failed to add item '{newItem.ItemId}': {ex.Message}");
                        }
                    }

                    return items;
                }
            });
        }

        // 6. RemoveItem should also be updated to handle RSI OPC properly
        public void RemoveItem(string itemId)
        {
            lock (_syncLock)
            {
                if (_items.TryRemove(itemId, out var item))
                {
                    try
                    {
                        // Try to remove by ServerHandle
                        Array serverHandles = new int[] { item.ServerHandle };
                        Array errors;
                        _opcGroup.OPCItems.Remove(1, ref serverHandles, out errors);
                    }
                    catch
                    {
                        // If that fails, RSI OPC might need a different approach
                        // Some versions don't support Remove properly
                        _logger.LogWarning($"Remove by ServerHandle failed for '{itemId}', item removed from local cache only");
                    }

                    _logger.LogDebug($"Removed item '{itemId}' from group '{Name}'");
                }
            }
        }

        public void RemoveAllItems()
        {
            lock (_syncLock)
            {
                if (_items.Count == 0)
                    return;

                // OPC Remove işlemini tamamen atlayıp sadece local collection'ı temizle
                try
                {
                    _logger.LogDebug($"Clearing {_items.Count} items from group '{Name}' (skipping OPC server removal)");
                    _items.Clear();
                    _logger.LogDebug($"Successfully cleared all items from group '{Name}'");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error clearing items: {ex.Message}");
                    throw;
                }
            }
        }

        // 4. FIX FOR ReadItemAsync - Use ItemID not ServerHandle
        public async Task<T> ReadItemAsync<T>(string itemId)
        {
            if (!_items.TryGetValue(itemId, out var item))
                throw new ArgumentException($"Item '{itemId}' not found in group");

            return await Task.Run(() =>
            {
                lock (_syncLock)
                {
                    try
                    {
                        // Use ItemID to access the item (NOT ServerHandle)
                        var opcItem = _opcGroup.OPCItems.Item(itemId);
                        var value = opcItem.Value;
                        var quality = (OpcQuality)Convert.ToInt32(opcItem.Quality);
                        var timestamp = opcItem.TimeStamp;

                        item.UpdateValue(value, timestamp, quality);
                        return (T)Convert.ChangeType(value, typeof(T));
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error reading item '{itemId}'");

                        // Fallback: Try using the stored COM object
                        if (item.ComObject != null)
                        {
                            try
                            {
                                dynamic opcItem = item.ComObject;
                                var value = opcItem.Value;
                                var quality = (OpcQuality)Convert.ToInt32(opcItem.Quality);
                                var timestamp = opcItem.TimeStamp;

                                item.UpdateValue(value, timestamp, quality);
                                return (T)Convert.ChangeType(value, typeof(T));
                            }
                            catch { }
                        }

                        throw new OpcException($"Failed to read item '{itemId}': {ex.Message}", ex);
                    }
                }
            });
        }

        // 5. FIX FOR ReadItemsAsync - Simplified version without SyncRead
        public async Task<Dictionary<string, object>> ReadItemsAsync(params string[] itemIds)
        {
            var validItems = itemIds.Where(id => _items.ContainsKey(id))
                                   .Select(id => _items[id])
                                   .ToList();

            if (validItems.Count == 0)
                return new Dictionary<string, object>();

            return await Task.Run(() =>
            {
                lock (_syncLock)
                {
                    var result = new Dictionary<string, object>();

                    // Individual reads are more reliable with RSI OPC Automation
                    foreach (var item in validItems)
                    {
                        try
                        {
                            // Use ItemID to access the item
                            var opcItem = _opcGroup.OPCItems.Item(item.ItemId);
                            var value = opcItem.Value;
                            var quality = (OpcQuality)Convert.ToInt32(opcItem.Quality);
                            var timestamp = opcItem.TimeStamp;

                            item.UpdateValue(value, timestamp, quality);
                            result[item.ItemId] = value;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Failed to read item '{item.ItemId}': {ex.Message}");
                        }
                    }

                    return result;
                }
            });
        }

        public async Task<bool> WriteItemAsync<T>(string itemId, T value)
        {
            if (!_items.TryGetValue(itemId, out var item))
                throw new ArgumentException($"Item '{itemId}' not found in group");

            return await Task.Run(() =>
            {
                lock (_syncLock)
                {
                    Array serverHandles = new int[] { item.ServerHandle };
                    Array values = new object[] { value };
                    Array errors;

                    _opcGroup.SyncWrite(1, ref serverHandles, ref values, out errors);

                    if (errors.GetValue(1) is int error && error != 0)
                    {
                        _logger.LogError($"Failed to write item '{itemId}': Error code {error}");
                        return false;
                    }

                    return true;
                }
            });
        }

        public async Task<bool> WriteItemsAsync(Dictionary<string, object> items)
        {
            var validItems = items.Where(kvp => _items.ContainsKey(kvp.Key))
                                  .ToList();

            if (validItems.Count == 0)
                return true;

            return await Task.Run(() =>
            {
                lock (_syncLock)
                {
                    var handles = new int[validItems.Count];
                    var values = new object[validItems.Count];

                    for (int i = 0; i < validItems.Count; i++)
                    {
                        var kvp = validItems[i];
                        handles[i] = _items[kvp.Key].ServerHandle;
                        values[i] = kvp.Value;
                    }

                    Array serverHandles = handles;
                    Array writeValues = values;
                    Array errors;

                    _opcGroup.SyncWrite(validItems.Count, ref serverHandles,
                        ref writeValues, out errors);

                    bool allSuccess = true;
                    for (int i = 1; i <= validItems.Count; i++)
                    {
                        if (errors.GetValue(i) is int error && error != 0)
                        {
                            _logger.LogError($"Failed to write item '{validItems[i - 1].Key}': Error code {error}");
                            allSuccess = false;
                        }
                    }

                    return allSuccess;
                }
            });
        }

        public IOpcItem GetItem(string itemId)
        {
            return _items.TryGetValue(itemId, out var item) ? item : null;
        }

        public List<IOpcItem> GetAllItems()
        {
            return _items.Values.Cast<IOpcItem>().ToList();
        }

        private void OnDataChange(int transactionId, int numItems, ref Array clientHandles,
            ref Array itemValues, ref Array qualities, ref Array timeStamps)
        {
            try
            {
                var changes = new List<OpcDataChange>();

                for (int i = 1; i <= numItems; i++)
                {
                    var clientHandle = (int)clientHandles.GetValue(i);
                    var item = _items.Values.FirstOrDefault(it => it.ClientHandle == clientHandle);

                    if (item != null)
                    {
                        var value = itemValues.GetValue(i);
                        var qualityObject = qualities.GetValue(i);
                        int qualityValue = qualityObject != null ? Convert.ToInt32(qualityObject) : 0;
                        var quality = (OpcQuality)qualityValue;
                        var timestamp = (DateTime)timeStamps.GetValue(i);

                        item.UpdateValue(value, timestamp, quality);

                        changes.Add(new OpcDataChange
                        {
                            ItemId = item.ItemId,
                            Value = value,
                            Quality = quality,
                            Timestamp = timestamp
                        });
                    }
                }

                if (changes.Count > 0)
                {
                    DataChanged?.Invoke(this, new OpcDataChangedEventArgs(Name, changes));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in data change event handler");
                ErrorOccurred?.Invoke(this, new OpcErrorEventArgs("Data change error", ex));
            }
        }

        internal async Task RestoreAsync()
        {
            var itemIds = _items.Keys.ToArray();
            if (itemIds.Length > 0)
            {
                RemoveAllItems();
                await AddItemsAsync(itemIds);
            }
        }

        public void Dispose()
        {
            lock (_syncLock)
            {
                RemoveAllItems();
                if (_opcGroup != null)
                {
                    _opcGroup.DataChange -= OnDataChange;
                    _opcServer.OPCGroups.Remove(Name);
                    _opcGroup = null;
                }
            }
        }
    }

    #endregion

    #region OPC Item Implementation

    public class OpcItem : IOpcItem
    {
        private static int _nextClientHandle = 1;

        public string ItemId { get; }
        public int ClientHandle { get; }
        public int ServerHandle { get; internal set; }
        public Type DataType { get; }
        public object Value { get; private set; }
        public OpcQuality Quality { get; private set; }
        public DateTime Timestamp { get; private set; }
        public bool HasValue { get; private set; }

        // ADD THIS: Store the COM object reference for RSI OPC
        internal object ComObject { get; set; }

        internal OpcItem(string itemId, Type dataType = null)
        {
            ItemId = itemId;
            DataType = dataType ?? typeof(object);
            ClientHandle = Interlocked.Increment(ref _nextClientHandle);
            Quality = OpcQuality.Bad;
        }

        internal void UpdateValue(object value, DateTime timestamp, OpcQuality quality)
        {
            Value = value;
            Timestamp = timestamp;
            Quality = quality;
            HasValue = true;
        }
    }

    #endregion

    #region Supporting Classes

    public class OpcConfiguration
    {
        public bool EnableAutoReconnect { get; set; } = true;
        public TimeSpan ReconnectInterval { get; set; } = TimeSpan.FromSeconds(5);
        public int MaxReconnectAttempts { get; set; } = -1; // -1 = infinite
        public bool EnableDataCaching { get; set; } = true;
        public TimeSpan CacheExpiration { get; set; } = TimeSpan.FromMinutes(5);
    }

    public enum OpcConnectionState
    {
        Disconnected,
        Connecting,
        Connected,
        Reconnecting,
        Failed
    }

    public enum OpcQuality : short
    {
        Bad = 0,
        Uncertain = 64,
        Good = 192,
        GoodLocalOverride = 216
    }

    public enum OpcServerState
    {
        OPCRunning = 1,
        OPCFailed = 2,
        OPCNoconfig = 3,
        OPCSuspended = 4,
        OPCTest = 5
    }

    public class OpcServerStatus
    {
        public DateTime StartTime { get; set; }
        public DateTime CurrentTime { get; set; }
        public DateTime LastUpdateTime { get; set; }
        public OpcServerState ServerState { get; set; }
        public short MajorVersion { get; set; }
        public short MinorVersion { get; set; }
        public short BuildNumber { get; set; }
        public string VendorInfo { get; set; }
    }

    public class OpcItemInfo
    {
        public string ItemId { get; set; }
        public bool IsLeaf { get; set; }
        public string Description { get; set; }
        public Type DataType { get; set; }
        public object Value { get; set; }
    }

    public class OpcDataChange
    {
        public string ItemId { get; set; }
        public object Value { get; set; }
        public OpcQuality Quality { get; set; }
        public DateTime Timestamp { get; set; }
    }

    #endregion

    #region Event Args

    public class OpcDataChangedEventArgs : EventArgs
    {
        public string GroupName { get; }
        public List<OpcDataChange> Changes { get; }

        public OpcDataChangedEventArgs(string groupName, List<OpcDataChange> changes)
        {
            GroupName = groupName;
            Changes = changes;
        }
    }

    public class OpcConnectionStateChangedEventArgs : EventArgs
    {
        public OpcConnectionState State { get; }

        public OpcConnectionStateChangedEventArgs(OpcConnectionState state)
        {
            State = state;
        }
    }

    public class OpcErrorEventArgs : EventArgs
    {
        public string Message { get; }
        public Exception Exception { get; }

        public OpcErrorEventArgs(string message, Exception exception = null)
        {
            Message = message;
            Exception = exception;
        }
    }

    public class OpcException : Exception
    {
        public OpcException(string message) : base(message) { }
        public OpcException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    #endregion

    #region Usage Examples

    public class OpcUsageExample
    {
        private readonly ILogger<OpcUsageExample> _logger;
        private IOpcDaClient _opcClient;
        private IOpcGroup _dataGroup;

        // Parametresiz constructor
        public OpcUsageExample() : this(null)
        {
        }

        // Logger parametreli constructor
        public OpcUsageExample(ILogger<OpcUsageExample> logger)
        {
            _logger = logger ?? new NullLogger<OpcUsageExample>();
        }

        public async Task RunExample()
        {
            // Create OPC client with configuration
            var config = new OpcConfiguration
            {
                EnableAutoReconnect = true,
                ReconnectInterval = TimeSpan.FromSeconds(10)
            };

            // Logger kullanmak isterseniz
            var clientLogger = new ConsoleLogger<OpcDaClient>();
            _opcClient = new OpcDaClient(clientLogger, config);

            // Veya logger olmadan
            // _opcClient = new OpcDaClient(null, config);

            // Subscribe to events
            _opcClient.ConnectionStateChanged += OnConnectionStateChanged;
            _opcClient.DataChanged += OnDataChanged;
            _opcClient.ErrorOccurred += OnError;

            try
            {
                // Connect to OPC server
                await _opcClient.ConnectAsync("RSLinx OPC Server");

                // Create a group
                _dataGroup = _opcClient.CreateGroup("ProcessData", updateRate: 500);

                // Add items to the group
                var items = await _dataGroup.AddItemsAsync(
                    "[MIX01_ATS]B10[3]",
                    "[MIX01_ATS]N7:0",
                    "[MIX01_ATS]F8:0"
                );

                // Read single item
                var value = await _dataGroup.ReadItemAsync<int>("[MIX01_ATS]B10[3]");
                Console.WriteLine($"Value: {value}");

                // Read multiple items
                var values = await _dataGroup.ReadItemsAsync(
                    "[MIX01_ATS]B10[3]",
                    "[MIX01_ATS]N7:0"
                );

                foreach (var kvp in values)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }

                // Write single item
                await _dataGroup.WriteItemAsync("[MIX01_ATS]N7:0", 123);

                // Write multiple items
                var writeData = new Dictionary<string, object>
                {
                    ["[MIX01_ATS]N7:0"] = 456,
                    ["[MIX01_ATS]F8:0"] = 3.14
                };
                await _dataGroup.WriteItemsAsync(writeData);

                // Browse items
                var availableItems = await _opcClient.BrowseItemsAsync("MIX01_ATS");
                foreach (var item in availableItems)
                {
                    Console.WriteLine($"{item.ItemId} - Leaf: {item.IsLeaf}");
                }

                // Get server status
                var status = await _opcClient.GetServerStatusAsync();
                Console.WriteLine($"Server State: {status.ServerState}");

                // Keep running to receive data change events
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OPC operation failed");
            }
            finally
            {
                // Cleanup
                _opcClient?.Dispose();
            }
        }

        private void OnConnectionStateChanged(object sender, OpcConnectionStateChangedEventArgs e)
        {
            _logger.LogInformation($"Connection state changed: {e.State}");
        }

        private void OnDataChanged(object sender, OpcDataChangedEventArgs e)
        {
            foreach (var change in e.Changes)
            {
                _logger.LogInformation($"Data changed - {change.ItemId}: {change.Value} " +
                    $"(Quality: {change.Quality}, Time: {change.Timestamp})");
            }
        }

        private void OnError(object sender, OpcErrorEventArgs e)
        {
            _logger.LogError(e.Exception, $"OPC Error: {e.Message}");
        }
    }

    // Basit kullanım örneği (Logger olmadan)
    public class SimpleOpcExample
    {
        public static async Task Main(string[] args)
        {
            // En basit kullanım
            var opcClient = new OpcDaClient();

            try
            {
                // Bağlan
                await opcClient.ConnectAsync("RSLinx OPC Server");

                // Grup oluştur
                var group = opcClient.CreateGroup("MyGroup");

                // Tag ekle
                await group.AddItemAsync("[PLC]MyTag");

                // Oku
                var value = await group.ReadItemAsync<int>("[PLC]MyTag");
                Console.WriteLine($"Tag değeri: {value}");

                // Yaz
                await group.WriteItemAsync("[PLC]MyTag", 100);

                // Data değişikliklerini dinle
                opcClient.DataChanged += (s, e) =>
                {
                    foreach (var change in e.Changes)
                    {
                        Console.WriteLine($"{change.ItemId} = {change.Value}");
                    }
                };

                Console.ReadKey();
            }
            finally
            {
                opcClient.Dispose();
            }
        }
    }

    #endregion
}