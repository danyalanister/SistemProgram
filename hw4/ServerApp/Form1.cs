using System;
using System.Windows.Forms;
using CurrencyCore;

namespace CurrencyServerApp
{
    public partial class Form1 : Form
    {
        private readonly CurrencyServerEngine _engine = new CurrencyServerEngine();
        private CurrencyServerConfig _activeConfig;

        public Form1()
        {
            InitializeComponent();
            _engine.OnLog += AppendLog;
            _engine.OnStatusChanged += status => SafeUi(() => lblStatus.Text = status);
        }

        private async void btnToggle_Click(object sender, EventArgs e)
        {
            if (_engine.IsRunning)
            {
                _engine.Stop();
                btnToggle.Text = "Запустить";
                SetConfigEnabled(true);
                return;
            }

            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Введите корректный порт (1..65535).");
                return;
            }

            _activeConfig = new CurrencyServerConfig
            {
                IpAddress = txtIp.Text,
                Port = port,
                MaxRequestsPerSession = (int)numMaxRequests.Value,
                MaxClients = (int)numMaxClients.Value,
                RequireAuth = chkAuth.Checked
            };

            btnToggle.Text = "Остановить";
            SetConfigEnabled(false);

            await _engine.StartAsync(_activeConfig);

            btnToggle.Text = "Запустить";
            SetConfigEnabled(true);
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewLogin.Text) || string.IsNullOrEmpty(txtNewPass.Text))
            {
                MessageBox.Show("Укажите логин и пароль.");
                return;
            }

            if (_activeConfig == null)
                _activeConfig = new CurrencyServerConfig();

            _activeConfig.Credentials[txtNewLogin.Text.Trim()] = txtNewPass.Text;
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Добавлен пользователь '{txtNewLogin.Text.Trim()}'.");
            txtNewLogin.Clear();
            txtNewPass.Clear();
        }

        private void SetConfigEnabled(bool enabled)
        {
            txtIp.Enabled = enabled;
            txtPort.Enabled = enabled;
            numMaxRequests.Enabled = enabled;
            numMaxClients.Enabled = enabled;
            chkAuth.Enabled = enabled;
        }

        private void AppendLog(string line)
        {
            SafeUi(() =>
            {
                rtbLog.AppendText(line + Environment.NewLine);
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
            _engine.Dispose();
            base.OnFormClosing(e);
        }
    }
}
