using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CurrencyCore
{
    public class CurrencyServerConfig
    {
        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 9200;
        public int MaxRequestsPerSession { get; set; } = 4; // Задание 2 (0 = без лимита)
        public int MaxClients { get; set; } = 3;            // Задание 3 (0 = без лимита)
        public bool RequireAuth { get; set; } = true;       // Задание 4

        // Базовый курс относительно USD (1 USD = X валюты)
        public Dictionary<string, decimal> RatesToUsd { get; } = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            { "USD", 1.00m },
            { "EUR", 0.92m },
            { "EURO", 0.92m },
            { "RUB", 95.00m },
            { "GBP", 0.79m },
            { "JPY", 150.00m }
        };

        public Dictionary<string, string> Credentials { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "user1", "1111" },
            { "user2", "2222" }
        };
    }

    public class CurrencyServerEngine : IDisposable
    {
        private readonly object _sync = new object();
        private readonly HashSet<TcpClient> _activeClients = new HashSet<TcpClient>();
        private readonly Dictionary<string, DateTime> _blockedUntil = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        private TcpListener _listener;
        private CancellationTokenSource _cts;
        private CurrencyServerConfig _config;

        public bool IsRunning => _listener != null;

        public event Action<string> OnLog;
        public event Action<string> OnStatusChanged;

        public void AddOrUpdateUser(string login, string password)
        {
            if (_config == null || string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
                return;

            lock (_sync)
            {
                _config.Credentials[login.Trim()] = password;
            }
            Log($"Добавлен/обновлён пользователь '{login.Trim()}'.");
        }

        public async Task StartAsync(CurrencyServerConfig config)
        {
            Stop();
            _config = config;
            _cts = new CancellationTokenSource();

            IPAddress ip = IPAddress.Parse(config.IpAddress.Trim());
            _listener = new TcpListener(ip, config.Port);
            _listener.Start();

            RaiseStatus($"Сервер запущен ({ip}:{config.Port})");
            Log($"Сервер запущен на {ip}:{config.Port}. Лимит запросов: {config.MaxRequestsPerSession}, макс. клиентов: {config.MaxClients}, авторизация: {config.RequireAuth}.");

            try
            {
                while (!_cts.IsCancellationRequested)
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync();
                    _ = HandleClientAsync(client, _cts.Token);
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (Exception ex)
            {
                if (!_cts.IsCancellationRequested)
                    Log($"Ошибка сервера: {ex.Message}");
            }
            finally
            {
                Stop();
                RaiseStatus("Сервер остановлен");
            }
        }

        private async Task HandleClientAsync(TcpClient client, CancellationToken token)
        {
            string endpoint = client.Client.RemoteEndPoint?.ToString() ?? "unknown";
            DateTime connectedAt = DateTime.Now;
            string userKey = endpoint;
            int requestCount = 0;
            List<string> ratesHistory = new List<string>();
            bool addedToActive = false;

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                using (var reader = new StreamReader(stream, Encoding.UTF8, false, 1024, true))
                using (var writer = new StreamWriter(stream, Encoding.UTF8, 1024, true) { AutoFlush = true })
                {
                    // Задание 3: лимит подключений
                    lock (_sync)
                    {
                        if (_config.MaxClients > 0 && _activeClients.Count >= _config.MaxClients)
                        {
                            Log($"ОТКАЗ [{endpoint}] в {connectedAt:HH:mm:ss} — достигнут лимит подключений ({_config.MaxClients}).");
                            writer.WriteLine("ERR|Сервер сейчас находится под максимальной нагрузкой. Попробуйте подключиться через какое-то время.");
                            return;
                        }
                        _activeClients.Add(client);
                        addedToActive = true;
                    }

                    // Задание 4: логин и пароль (формат: AUTH|login|password)
                    string authLine = await reader.ReadLineAsync();
                    if (string.IsNullOrWhiteSpace(authLine) || !authLine.StartsWith("AUTH|"))
                    {
                        writer.WriteLine("ERR|Неверный формат авторизации.");
                        return;
                    }

                    string[] authParts = authLine.Split('|');
                    string login = authParts.Length > 1 ? authParts[1].Trim() : "";
                    string password = authParts.Length > 2 ? authParts[2] : "";

                    if (_config.RequireAuth)
                    {
                        bool okAuth;
                        lock (_sync)
                        {
                            okAuth = _config.Credentials.TryGetValue(login, out string expectedPass) && expectedPass == password;
                        }

                        if (!okAuth)
                        {
                            Log($"ОТКАЗ АВТОРИЗАЦИИ [{endpoint}] логин '{login}' в {connectedAt:HH:mm:ss}.");
                            writer.WriteLine("ERR|Неизвестное имя пользователя или неверный пароль. Подключение отклонено.");
                            return;
                        }
                    }

                    userKey = string.IsNullOrEmpty(login) ? endpoint : login;

                    // Задание 2: проверка паузы 1 минута после исчерпания лимита запросов
                    lock (_sync)
                    {
                        if (_blockedUntil.TryGetValue(userKey, out DateTime unlockTime) && DateTime.Now < unlockTime)
                        {
                            int secLeft = (int)Math.Ceiling((unlockTime - DateTime.Now).TotalSeconds);
                            Log($"БЛОКИРОВКА [{userKey}] ({endpoint}) — повторная сессия через {secLeft} сек.");
                            writer.WriteLine($"ERR|Превышен лимит запросов в прошлой сессии. Следующая сессия возможна через {secLeft} сек.");
                            return;
                        }
                    }

                    Log($"ПОДКЛЮЧЕНИЕ: '{userKey}' ({endpoint}) в {connectedAt:yyyy-MM-dd HH:mm:ss}.");
                    writer.WriteLine("OK|Подключение успешно. Введите пару валют, например: USD EURO");

                    while (!token.IsCancellationRequested)
                    {
                        string line = await reader.ReadLineAsync();
                        if (line == null)
                        {
                            Log($"Клиент '{userKey}' закрыл соединение.");
                            break;
                        }

                        string cmd = line.Trim();
                        if (cmd.Length == 0) continue;

                        if (string.Equals(cmd, "EXIT", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(cmd, "QUIT", StringComparison.OrdinalIgnoreCase))
                        {
                            writer.WriteLine("BYE|Сеанс завершён.");
                            break;
                        }

                        // Задание 2: лимит запросов на пользователя
                        if (_config.MaxRequestsPerSession > 0 && requestCount >= _config.MaxRequestsPerSession)
                        {
                            DateTime blockUntil = DateTime.Now.AddMinutes(1);
                            lock (_sync)
                            {
                                _blockedUntil[userKey] = blockUntil;
                            }

                            Log($"ЛИМИТ ЗАПРОСОВ: '{userKey}' достиг лимита ({_config.MaxRequestsPerSession}). Соединение разорвано, блок до {blockUntil:HH:mm:ss}.");
                            writer.WriteLine($"LIMIT|Достигнут лимит запросов ({_config.MaxRequestsPerSession}). Соединение закрыто. Следующая сессия будет возможна через минуту.");
                            break;
                        }

                        string rateReply = ProcessCurrencyQuery(cmd, out string summaryItem);
                        requestCount++;
                        ratesHistory.Add(summaryItem);
                        Log($"ЗАПРОС #{requestCount} от '{userKey}': [{cmd}] -> {rateReply}");
                        writer.WriteLine("RATE|" + rateReply);
                    }
                }
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                    Log($"Ошибка с '{userKey}' ({endpoint}): {ex.Message}");
            }
            finally
            {
                if (addedToActive)
                {
                    lock (_sync)
                    {
                        _activeClients.Remove(client);
                    }
                }

                DateTime disconnectedAt = DateTime.Now;
                string ratesText = ratesHistory.Count > 0 ? string.Join("; ", ratesHistory) : "курсы не запрашивались";
                Log($"ОТКЛЮЧЕНИЕ: '{userKey}' ({endpoint}) в {disconnectedAt:yyyy-MM-dd HH:mm:ss}. Курсы: [{ratesText}].");
            }
        }

        private string ProcessCurrencyQuery(string query, out string summaryItem)
        {
            string[] parts = query.Split(new[] { ' ', '/', '-', ':' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
            {
                summaryItem = $"{query} (ошибка формата)";
                return "Формат: ВАЛЮТА1 ВАЛЮТА2 (например, USD EURO)";
            }

            string from = parts[0].ToUpperInvariant();
            string to = parts[1].ToUpperInvariant();

            decimal rateFromUsd;
            decimal rateToUsd;

            lock (_sync)
            {
                if (!_config.RatesToUsd.TryGetValue(from, out rateFromUsd) ||
                    !_config.RatesToUsd.TryGetValue(to, out rateToUsd))
                {
                    summaryItem = $"{from}->{to} (неизвестная валюта)";
                    return $"Неизвестная валюта. Доступны: USD, EURO (EUR), RUB, GBP, JPY";
                }
            }

            // Сколько единиц 'to' дают за 1 единицу 'from'
            decimal crossRate = rateToUsd / rateFromUsd;
            string formatted = crossRate.ToString("0.####", CultureInfo.InvariantCulture);

            summaryItem = $"{from}->{to} = {formatted}";
            return $"1 {from} = {formatted} {to}";
        }

        public void Stop()
        {
            try { _cts?.Cancel(); } catch { }
            try { _listener?.Stop(); } catch { }
            _listener = null;

            lock (_sync)
            {
                foreach (var c in _activeClients)
                {
                    try { c.Close(); } catch { }
                }
                _activeClients.Clear();
            }
        }

        private void Log(string message) => OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
        private void RaiseStatus(string status) => OnStatusChanged?.Invoke(status);

        public void Dispose()
        {
            Stop();
            _cts?.Dispose();
        }
    }

    public class CurrencyClientEngine : IDisposable
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private StreamReader _reader;
        private StreamWriter _writer;

        public bool IsConnected => _client != null && _client.Connected;

        public event Action<string> OnRateReceived;
        public event Action<string> OnMessage;
        public event Action OnDisconnected;

        public async Task<bool> ConnectAsync(string ip, int port, string login, string password)
        {
            Disconnect();

            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(ip.Trim(), port);

                _stream = _client.GetStream();
                _reader = new StreamReader(_stream, Encoding.UTF8);
                _writer = new StreamWriter(_stream, Encoding.UTF8) { AutoFlush = true };

                await _writer.WriteLineAsync($"AUTH|{login.Trim()}|{password}");
                string response = await _reader.ReadLineAsync();

                if (string.IsNullOrEmpty(response))
                {
                    OnMessage?.Invoke("Пустой ответ от сервера.");
                    Disconnect();
                    return false;
                }

                if (response.StartsWith("OK|"))
                {
                    OnMessage?.Invoke(response.Substring(3));
                    return true;
                }

                if (response.StartsWith("ERR|"))
                {
                    OnMessage?.Invoke(response.Substring(4));
                    Disconnect();
                    return false;
                }

                OnMessage?.Invoke(response);
                Disconnect();
                return false;
            }
            catch (Exception ex)
            {
                OnMessage?.Invoke($"Ошибка подключения: {ex.Message}");
                Disconnect();
                return false;
            }
        }

        public async Task SendPairAsync(string pairText)
        {
            if (!IsConnected || _writer == null || _reader == null)
            {
                OnMessage?.Invoke("Нет подключения к серверу.");
                return;
            }

            string clean = pairText.Trim();
            if (string.IsNullOrEmpty(clean)) return;

            try
            {
                await _writer.WriteLineAsync(clean);
                string reply = await _reader.ReadLineAsync();

                if (reply == null)
                {
                    OnMessage?.Invoke("Соединение закрыто сервером.");
                    Disconnect();
                    OnDisconnected?.Invoke();
                    return;
                }

                if (reply.StartsWith("RATE|"))
                {
                    OnRateReceived?.Invoke(reply.Substring(5));
                }
                else if (reply.StartsWith("LIMIT|"))
                {
                    OnMessage?.Invoke(reply.Substring(6));
                    Disconnect();
                    OnDisconnected?.Invoke();
                }
                else if (reply.StartsWith("BYE|"))
                {
                    OnMessage?.Invoke(reply.Substring(4));
                    Disconnect();
                    OnDisconnected?.Invoke();
                }
                else
                {
                    OnMessage?.Invoke(reply);
                }
            }
            catch (Exception ex)
            {
                OnMessage?.Invoke($"Ошибка обмена данными: {ex.Message}");
                Disconnect();
                OnDisconnected?.Invoke();
            }
        }

        public async Task DisconnectAsync()
        {
            if (IsConnected && _writer != null)
            {
                try { await _writer.WriteLineAsync("EXIT"); } catch { }
            }
            Disconnect();
            OnDisconnected?.Invoke();
        }

        public void Disconnect()
        {
            try { _reader?.Dispose(); } catch { }
            try { _writer?.Dispose(); } catch { }
            try { _stream?.Dispose(); } catch { }
            try { _client?.Close(); } catch { }

            _reader = null;
            _writer = null;
            _stream = null;
            _client = null;
        }

        public void Dispose() => Disconnect();
    }
}
