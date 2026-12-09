using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SiteSearcherApp
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        private readonly string _journalPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "search_journal.txt");

        private readonly object _sync = new object();
        private readonly Queue<string> _queue = new Queue<string>();
        private readonly HashSet<string> _visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<Task> _workers = new List<Task>();

        private ManualResetEventSlim _pauseGate = new ManualResetEventSlim(true);
        private CancellationTokenSource _cts;
        private DateTime _deadlineUtc = DateTime.MaxValue;
        private string _baseHost = "";
        private string _searchQuery = "";
        private int _activeWorkers = 0;
        private int _desiredWorkers = 3;
        private int _matchesCount = 0;
        private bool _isRunning = false;

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (_isRunning) return;

            if (!Uri.TryCreate(txtUrl.Text.Trim(), UriKind.Absolute, out Uri startUri) ||
                (startUri.Scheme != Uri.UriSchemeHttp && startUri.Scheme != Uri.UriSchemeHttps))
            {
                MessageBox.Show("Введите корректный URL (например, https://example.com).");
                return;
            }

            string query = txtQuery.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("Введите текст для поиска.");
                return;
            }

            lock (_sync)
            {
                _queue.Clear();
                _visited.Clear();
                _workers.Clear();
                _queue.Enqueue(startUri.AbsoluteUri);
                _visited.Add(startUri.AbsoluteUri);
                _activeWorkers = 0;
                _desiredWorkers = (int)numThreads.Value;
                _matchesCount = 0;
            }

            _baseHost = startUri.Host;
            _searchQuery = query;
            _pauseGate.Set();
            _cts = new CancellationTokenSource();

            int maxSec = (int)numMaxSeconds.Value;
            _deadlineUtc = maxSec > 0 ? DateTime.UtcNow.AddSeconds(maxSec) : DateTime.MaxValue;

            _isRunning = true;
            SetRunningUi(true);
            rtbLog.Clear();

            File.WriteAllText(_journalPath, $"=== Журнал поиска: \"{query}\" на сайте {startUri} | Старт: {DateTime.Now} ==={Environment.NewLine}{Environment.NewLine}", Encoding.UTF8);
            AppendUi($"Журнал сохраняется в: {_journalPath}");

            SpawnWorkersToTarget(_desiredWorkers);

            // Следим за таймаутом и завершением работы
            while (_isRunning)
            {
                if (DateTime.UtcNow >= _deadlineUtc)
                {
                    AppendUi("Достигнуто максимальное время поиска. Принудительная остановка с сохранением результатов...");
                    _cts.Cancel();
                    break;
                }

                bool done;
                lock (_sync)
                {
                    done = _queue.Count == 0 && _activeWorkers == 0;
                }

                if (done)
                {
                    AppendUi("Обход доступных страниц завершён.");
                    _cts.Cancel();
                    break;
                }

                UpdateStatusLabel();
                await Task.Delay(250);
            }

            try
            {
                await Task.WhenAll(_workers);
            }
            catch { }

            _isRunning = false;
            _pauseGate.Set();
            SetRunningUi(false);
            UpdateStatusLabel();
            AppendUi($"Готово. Найдено совпадений: {_matchesCount}. Журнал: {_journalPath}");
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (!_isRunning) return;

            if (_pauseGate.IsSet)
            {
                _pauseGate.Reset();
                btnPause.Text = "Продолжить";
                AppendUi("Поиск приостановлен.");
            }
            else
            {
                _pauseGate.Set();
                btnPause.Text = "Пауза";
                AppendUi("Поиск возобновлён.");
            }
            UpdateStatusLabel();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!_isRunning) return;
            AppendUi("Остановка поиска по команде пользователя...");
            _cts?.Cancel();
            _pauseGate.Set();
        }

        private void btnAddThread_Click(object sender, EventArgs e)
        {
            if (numThreads.Value < numThreads.Maximum)
                numThreads.Value++;

            _desiredWorkers = (int)numThreads.Value;
            if (_isRunning)
            {
                SpawnWorkersToTarget(_desiredWorkers);
                AppendUi($"Количество потоков увеличено до {_desiredWorkers}.");
            }
        }

        private void btnRemoveThread_Click(object sender, EventArgs e)
        {
            if (numThreads.Value > numThreads.Minimum)
                numThreads.Value--;

            _desiredWorkers = (int)numThreads.Value;
            if (_isRunning)
            {
                AppendUi($"Целевое количество потоков уменьшено до {_desiredWorkers} (лишние потоки завершатся по мере освобождения).");
            }
        }

        private void SpawnWorkersToTarget(int targetCount)
        {
            lock (_sync)
            {
                while (_activeWorkers < targetCount && (_cts == null || !_cts.IsCancellationRequested))
                {
                    _activeWorkers++;
                    var t = Task.Run(() => WorkerLoopAsync(_cts.Token));
                    _workers.Add(t);
                }
            }
        }

        private async Task WorkerLoopAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    _pauseGate.Wait(token);

                    if (DateTime.UtcNow >= _deadlineUtc)
                        break;

                    string url = null;
                    bool shouldExitDueToScaleDown = false;

                    lock (_sync)
                    {
                        if (_activeWorkers > _desiredWorkers)
                        {
                            shouldExitDueToScaleDown = true;
                        }
                        else if (_queue.Count > 0)
                        {
                            url = _queue.Dequeue();
                        }
                    }

                    if (shouldExitDueToScaleDown)
                        break;

                    if (url == null)
                    {
                        await Task.Delay(150, token);
                        continue;
                    }

                    await ProcessPageAsync(url, token);
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                lock (_sync)
                {
                    _activeWorkers--;
                }
            }
        }

        private async Task ProcessPageAsync(string url, CancellationToken token)
        {
            try
            {
                string html = await _http.GetStringAsync(url);
                if (token.IsCancellationRequested) return;

                // Извлекаем ссылки внутри того же домена
                foreach (var nextUrl in ExtractSameDomainLinks(url, html))
                {
                    lock (_sync)
                    {
                        if (_visited.Count < 100 && _visited.Add(nextUrl))
                        {
                            _queue.Enqueue(nextUrl);
                        }
                    }
                }

                // Ищем совпадение текста (без учёта регистра)
                int idx = html.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                {
                    string snippet = BuildSnippet(html, idx, _searchQuery.Length);
                    SaveMatchToJournal(url, snippet, html);
                    AppendUi($"[НАЙДЕНО] {url} | Фрагмент: {snippet}");
                }
            }
            catch
            {
                // Пропускаем недоступные/не-HTML страницы
            }
        }

        private IEnumerable<string> ExtractSameDomainLinks(string currentUrl, string html)
        {
            var results = new List<string>();
            if (!Uri.TryCreate(currentUrl, UriKind.Absolute, out Uri baseUri))
                return results;

            var matches = Regex.Matches(html, @"href\s*=\s*[""'](?<href>[^""'#]+)[""']", RegexOptions.IgnoreCase);
            foreach (Match m in matches)
            {
                string raw = m.Groups["href"].Value.Trim();
                if (string.IsNullOrEmpty(raw) || raw.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase) || raw.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (Uri.TryCreate(baseUri, raw, out Uri resolved))
                {
                    if ((resolved.Scheme == Uri.UriSchemeHttp || resolved.Scheme == Uri.UriSchemeHttps) &&
                        string.Equals(resolved.Host, _baseHost, StringComparison.OrdinalIgnoreCase))
                    {
                        results.Add(resolved.GetLeftPart(UriPartial.Path));
                    }
                }
            }
            return results;
        }

        private string BuildSnippet(string content, int index, int length)
        {
            int start = Math.Max(0, index - 80);
            int end = Math.Min(content.Length, index + length + 80);
            string part = content.Substring(start, end - start);
            return part.Replace("\r", " ").Replace("\n", " ");
        }

        private void SaveMatchToJournal(string url, string snippet, string fullContent)
        {
            lock (_sync)
            {
                _matchesCount++;
                var sb = new StringBuilder();
                sb.AppendLine("--------------------------------------------------");
                sb.AppendLine($"Страница: {url}");
                sb.AppendLine($"Фрагмент: {snippet}");
                sb.AppendLine("Содержимое страницы целиком:");
                sb.AppendLine(fullContent);
                sb.AppendLine();

                File.AppendAllText(_journalPath, sb.ToString(), Encoding.UTF8);
            }
        }

        private void SetRunningUi(bool running)
        {
            SafeUi(() =>
            {
                btnStart.Enabled = !running;
                txtUrl.Enabled = !running;
                txtQuery.Enabled = !running;
                numMaxSeconds.Enabled = !running;
                btnPause.Enabled = running;
                btnStop.Enabled = running;
                if (!running) btnPause.Text = "Пауза";
            });
        }

        private void UpdateStatusLabel()
        {
            SafeUi(() =>
            {
                string state = !_isRunning ? "остановлен" : (!_pauseGate.IsSet ? "на паузе" : "идёт поиск");
                int leftSec = _isRunning && _deadlineUtc != DateTime.MaxValue
                    ? Math.Max(0, (int)Math.Ceiling((_deadlineUtc - DateTime.UtcNow).TotalSeconds))
                    : 0;
                string timePart = (_isRunning && _deadlineUtc != DateTime.MaxValue) ? $" | Осталось: {leftSec} сек" : "";
                lblStatus.Text = $"Статус: {state} | Потоков: {_activeWorkers}/{_desiredWorkers} | Очередь: {_queue.Count} | Найдено: {_matchesCount}{timePart}";
            });
        }

        private void AppendUi(string text)
        {
            SafeUi(() =>
            {
                rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
                rtbLog.ScrollToCaret();
            });
        }

        private void SafeUi(Action action)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _cts?.Cancel();
            _pauseGate.Set();
            base.OnFormClosing(e);
        }
    }
}