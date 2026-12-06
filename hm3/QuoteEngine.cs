using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace QuoteCore
{
    public class ServerSettings
    {
        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 9100;
        public int MaxQuotesPerClient { get; set; } = 5;   // Задание 2 (0 = без лимита)
        public int MaxConnectedClients { get; set; } = 3; // Задание 3 (0 = без лимита)
        public bool RequireAuth { get; set; } = true;     // Задание 4

        public Dictionary<string, string> Users { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "student1", "1234" },
            { "student2", "qwerty" },
            { "admin", "admin123" }
        };
    }

    public class QuoteServerEngine : IDisposable
    {
        private readonly string[] _quotes =
        {
            "Сначала добейся, чтобы работало, потом — чтобы работало быстро.",
            "Сеть — это место, где пакеты теряются в самый неподходящий момент.",
            "Хороший код читается без лишних вопросов на защите.",
            "Любой сложный протокол начинается с обычной строки текста.",
            "Сначала проверь порт и IP, потом вини сокеты.",
            "Стабильность важнее спешки."
        };

        private readonly Random _random = new Random();
        private readonly object _sync = new object();
        private readonly HashSet<TcpClient> _activeClients = new HashSet<TcpClient>();

        private TcpListener _listener;
        private CancellationTokenSource _cts;
        private ServerSettings _settings;

        public bool IsRunning => _listener != null;

        public event Action<string> OnLog;
        public event Action<string> OnStatusChanged;

        public async Task StartAsync(ServerSettings settings)
        {
            Stop();
            _settings = settings;
            _cts = new CancellationTokenSource();

            IPAddress ip = IPAddress.Parse(settings.IpAddress.Trim());
            _listener = new TcpListener(ip, settings.Port);
            _listener.Start();

            RaiseStatus($"Сервер запущен ({ip}:{settings.Port})");
            Log($"Сервер запущен на {ip}:{settings.Port}. Лимит цитат: {settings.MaxQuotesPerClient}, лимит клиентов: {settings.MaxConnectedClients}, auth: {settings.RequireAuth}");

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
                // Нормальная остановка при вызове Stop()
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
            string remoteEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "unknown";
            DateTime connectedAt = DateTime.Now;
            string username = remoteEndPoint;
            int quotesSent = 0;
            List<string> sentQuotesLog = new List<string>();
            bool countedInActive = false;

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                using (var reader = new StreamReader(stream, Encoding.UTF8, false, 1024, true))
                using (var writer = new StreamWriter(stream, Encoding.UTF8, 1024, true) { AutoFlush = true })
                {
                    // Задание 3: проверка лимита подключений
                    lock (_sync)
                    {
                        if (_settings.MaxConnectedClients > 0 && _activeClients.Count >= _settings.MaxConnectedClients)
                        {
                            Log($"ОТКЛОНЕНО [{remoteEndPoint}] в {connectedAt:HH:mm:ss} — превышен лимит подключений ({_settings.MaxConnectedClients}).");
                            writer.WriteLine("ERR|Сервер сейчас находится под максимальной нагрузкой. Попробуйте подключиться через какое-то время.");
                            return;
                        }
                        _activeClients.Add(client);
                        countedInActive = true;
                    }

                    // Задание 4: проверка логина и пароля
                    // Ожидаем строку формата: AUTH|login|password
                    string authLine = await reader.ReadLineAsync();
                    if (authLine == null || !authLine.StartsWith("AUTH|"))
                    {
                        Log($"ОТКЛОНЕНО [{remoteEndPoint}] — некорректный запрос авторизации.");
                        writer.WriteLine("ERR|Ошибка авторизации.");
                        return;
                    }

                    string[] parts = authLine.Split('|');
                    string login = parts.Length > 1 ? parts[1].Trim() : "";
                    string password = parts.Length > 2 ? parts[2] : "";

                    if (_settings.RequireAuth)
                    {
                        bool validUser = _settings.Users.TryGetValue(login, out string expectedPass) && expectedPass == password;
                        if (!validUser)
                        {
                            Log($"ОТКЛОНЕНО [{remoteEndPoint}] (логин '{login}') в {connectedAt:HH:mm:ss} — неверный логин или пароль.");
                            writer.WriteLine("ERR|Неизвестное имя пользователя или неверный пароль. Подключение запрещено.");
                            return;
                        }
                    }

                    username = string.IsNullOrEmpty(login) ? remoteEndPoint : login;
                    Log($"ПОДКЛЮЧЕНИЕ: пользователь '{username}' ({remoteEndPoint}) в {connectedAt:yyyy-MM-dd HH:mm:ss}.");
                    writer.WriteLine("OK|Подключение успешно.");

                    // Задание 1 и 2: цикл выдачи цитат до отключения или лимита
                    while (!token.IsCancellationRequested)
                    {
                        string request = await reader.ReadLineAsync();
                        if (request == null)
                        {
                            Log($"Клиент '{username}' закрыл соединение.");
                            break;
                        }

                        request = request.Trim();
                        if (string.Equals(request, "QUIT", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(request, "BYE", StringComparison.OrdinalIgnoreCase))
                        {
                            writer.WriteLine("BYE|Соединение завершено по запросу клиента.");
                            break;
                        }

                        if (string.Equals(request, "GET_QUOTE", StringComparison.OrdinalIgnoreCase))
                        {
                            if (_settings.MaxQuotesPerClient > 0 && quotesSent >= _settings.MaxQuotesPerClient)
                            {
                                writer.WriteLine($"LIMIT|Достигнут максимальный лимит цитат ({_settings.MaxQuotesPerClient}). Соединение закрывается.");
                                Log($"ЛИМИТ ЦИТАТ: клиент '{username}' исчерпал лимит ({_settings.MaxQuotesPerClient}). Разрыв соединения.");
                                break;
                            }

                            string quote = GetRandomQuote();
                            quotesSent++;
                            sentQuotesLog.Add(quote);
                            writer.WriteLine($"QUOTE|{quote}");
                            Log($"ЦИТАТА #{quotesSent} для '{username}': \"{quote}\"");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                    Log($"Ошибка при работе с '{username}' ({remoteEndPoint}): {ex.Message}");
            }
            finally
            {
                if (countedInActive)
                {
                    lock (_sync)
                    {
                        _activeClients.Remove(client);
                    }
                }

                DateTime disconnectedAt = DateTime.Now;
                string quotesSummary = sentQuotesLog.Count > 0
                    ? string.Join(" / ", sentQuotesLog)
                    : "нет выданных цитат";

                Log($"ОТКЛЮЧЕНИЕ: '{username}' ({remoteEndPoint}) в {disconnectedAt:yyyy-MM-dd HH:mm:ss}. Выдано цитат: {quotesSent}. Набор: [{quotesSummary}].");
            }
        }

        private string GetRandomQuote()
        {
            lock (_sync)
            {
                return _quotes[_random.Next(_quotes.Length)];
            }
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

    public class QuoteClientEngine : IDisposable
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private StreamReader _reader;
        private StreamWriter _writer;

        public bool IsConnected => _client != null && _client.Connected;

        public event Action<string> OnQuoteReceived;
        public event Action<string> OnInfo;
        public event Action OnDisconnected;

        public async Task<bool> ConnectAndLoginAsync(string ip, int port, string login, string password)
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
                    OnInfo?.Invoke("Сервер не ответил на запрос подключения.");
                    Disconnect();
                    return false;
                }

                if (response.StartsWith("OK|"))
                {
                    OnInfo?.Invoke(response.Substring(3));
                    return true;
                }

                if (response.StartsWith("ERR|"))
                {
                    OnInfo?.Invoke(response.Substring(4));
                    Disconnect();
                    return false;
                }

                OnInfo?.Invoke($"Неизвестный ответ сервера: {response}");
                Disconnect();
                return false;
            }
            catch (Exception ex)
            {
                OnInfo?.Invoke($"Ошибка подключения: {ex.Message}");
                Disconnect();
                return false;
            }
        }

        public async Task RequestQuoteAsync()
        {
            if (!IsConnected || _writer == null || _reader == null)
            {
                OnInfo?.Invoke("Нет активного подключения.");
                return;
            }

            try
            {
                await _writer.WriteLineAsync("GET_QUOTE");
                string response = await _reader.ReadLineAsync();

                if (response == null)
                {
                    OnInfo?.Invoke("Соединение закрыто сервером.");
                    Disconnect();
                    OnDisconnected?.Invoke();
                    return;
                }

                if (response.StartsWith("QUOTE|"))
                {
                    OnQuoteReceived?.Invoke(response.Substring(6));
                }
                else if (response.StartsWith("LIMIT|"))
                {
                    OnInfo?.Invoke(response.Substring(6));
                    Disconnect();
                    OnDisconnected?.Invoke();
                }
                else if (response.StartsWith("BYE|"))
                {
                    OnInfo?.Invoke(response.Substring(4));
                    Disconnect();
                    OnDisconnected?.Invoke();
                }
                else
                {
                    OnInfo?.Invoke(response);
                }
            }
            catch (Exception ex)
            {
                OnInfo?.Invoke($"Ошибка при получении цитаты: {ex.Message}");
                Disconnect();
                OnDisconnected?.Invoke();
            }
        }

        public async Task DisconnectGracefullyAsync()
        {
            if (IsConnected && _writer != null)
            {
                try { await _writer.WriteLineAsync("QUIT"); } catch { }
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