using Oracle.ManagedDataAccess.Client;

namespace LINEXT.Notifications
{
    public class OracleNotificationListener : IDisposable
    {
        private readonly string _connectionString;

        // Event for parameter changes
        public event EventHandler OnParameterChanged;

        private OracleConnection _conn;
        private OracleDependency _dependency;
        private OracleCommand _cmd;
        private bool _started;
        private readonly object _sync = new();

        public OracleNotificationListener(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void StartListening()
        {
            lock (_sync)
            {
                if (_started) return;

                _conn = new OracleConnection(_connectionString);
                _conn.Open();

                _cmd = _conn.CreateCommand();
                _cmd.CommandText = @"SELECT PARAMETER_ID FROM LINEXT_PARAMETERS";
                _cmd.AddRowid = true;

                _dependency = new OracleDependency(_cmd, isNotifiedOnce: false, timeout: 0, isPersistent: false);
                _dependency.QueryBasedNotification = false;
                _dependency.OnChange += OnDatabaseChange;

                using (var reader = _cmd.ExecuteReader()) { }

                _started = true;
                Console.WriteLine("[OracleNotificationListener] CQN listening started");
            }
        }

        public void StopListening()
        {
            lock (_sync)
            {
                if (!_started) return;
                try { if (_dependency != null) _dependency.OnChange -= OnDatabaseChange; } catch { }
                try { _cmd?.Dispose(); } catch { }
                try { _conn?.Dispose(); } catch { }
                _dependency = null;
                _cmd = null;
                _conn = null;
                _started = false;
                Console.WriteLine("[OracleNotificationListener] CQN listening stopped");
            }
        }

        private void OnDatabaseChange(object sender, OracleNotificationEventArgs args)
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Database change detected!");
                Console.WriteLine($"  Info: {args.Info}, Type: {args.Type}, Source: {args.Source}");

                // Event'i tetikle
                OnParameterChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[OracleNotificationListener] OnDatabaseChange error: {ex.Message}");
            }
        }

        public void Dispose() => StopListening();
    }
}