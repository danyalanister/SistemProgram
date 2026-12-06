using System;
using System.Windows.Forms;
using QuoteCore;

namespace QuoteServerApp
{
    public partial class Form1 : Form
    {
        private readonly QuoteServerEngine _engine = new QuoteServerEngine();

        public Form1()
        {
            InitializeComponent();
            _engine.OnLog += AppendLog;
            _engine.OnStatusChanged += status => SafeUi(() => lblStatus.Text = status);
        }

        private async void btnToggleServer_Click(object sender, EventArgs e)
        {
            if (_engine.IsRunning)
            {
                _engine.Stop();
                btnToggleServer.Text = "Запустить";
                SetControlsEnabled(true);
                return;
            }

            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Укажите корректный порт (1..65535).");
                return;
            }

            var settings = new ServerSettings
            {
                IpAddress = txtIp.Text,
                Port = port,
                MaxQuotesPerClient = (int)numMaxQuotes.Value,
                MaxConnectedClients = (int)numMaxClients.Value,
                RequireAuth = chkAuth.Checked
            };

            btnToggleServer.Text = "Остановить";
            SetControlsEnabled(false);

            await _engine.StartAsync(settings);

            btnToggleServer.Text = "Запустить";
            SetControlsEnabled(true);
        }

        private void SetControlsEnabled(bool enabled)
        {
            txtIp.Enabled = enabled;
            txtPort.Enabled = enabled;
            numMaxQuotes.Enabled = enabled;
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
