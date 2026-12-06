using System;
using System.Windows.Forms;
using QuoteCore;

namespace QuoteClientApp
{
    public partial class Form1 : Form
    {
        private readonly QuoteClientEngine _client = new QuoteClientEngine();

        public Form1()
        {
            InitializeComponent();

            _client.OnQuoteReceived += quote => SafeUi(() =>
            {
                rtbQuotes.AppendText($"[{DateTime.Now:HH:mm:ss}] Цитата: {quote}{Environment.NewLine}");
                rtbQuotes.ScrollToCaret();
            });

            _client.OnInfo += info => SafeUi(() =>
            {
                lblStatus.Text = info;
                rtbQuotes.AppendText($"[{DateTime.Now:HH:mm:ss}] {info}{Environment.NewLine}");
                rtbQuotes.ScrollToCaret();
            });

            _client.OnDisconnected += () => SafeUi(() =>
            {
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;
                btnGetQuote.Enabled = false;
                txtIp.Enabled = true;
                txtPort.Enabled = true;
                txtLogin.Enabled = true;
                txtPassword.Enabled = true;
            });
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Укажите корректный порт (1..65535).");
                return;
            }

            btnConnect.Enabled = false;
            bool ok = await _client.ConnectAndLoginAsync(txtIp.Text, port, txtLogin.Text, txtPassword.Text);

            if (ok)
            {
                lblStatus.Text = "Подключено";
                btnDisconnect.Enabled = true;
                btnGetQuote.Enabled = true;
                txtIp.Enabled = false;
                txtPort.Enabled = false;
                txtLogin.Enabled = false;
                txtPassword.Enabled = false;
            }
            else
            {
                btnConnect.Enabled = true;
            }
        }

        private async void btnGetQuote_Click(object sender, EventArgs e)
        {
            btnGetQuote.Enabled = false;
            await _client.RequestQuoteAsync();
            if (_client.IsConnected)
                btnGetQuote.Enabled = true;
        }

        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            await _client.DisconnectGracefullyAsync();
        }

        private void SafeUi(Action action)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _client.Dispose();
            base.OnFormClosing(e);
        }
    }
}