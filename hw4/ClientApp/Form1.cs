using System;
using System.Windows.Forms;
using CurrencyCore;

namespace CurrencyClientApp
{
    public partial class Form1 : Form
    {
        private readonly CurrencyClientEngine _client = new CurrencyClientEngine();

        public Form1()
        {
            InitializeComponent();

            _client.OnRateReceived += rate => SafeUi(() =>
            {
                rtbOutput.AppendText($"[{DateTime.Now:HH:mm:ss}] Курс: {rate}{Environment.NewLine}");
                rtbOutput.ScrollToCaret();
            });

            _client.OnMessage += msg => SafeUi(() =>
            {
                lblStatus.Text = msg;
                rtbOutput.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
                rtbOutput.ScrollToCaret();
            });

            _client.OnDisconnected += () => SafeUi(() =>
            {
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;
                txtPair.Enabled = false;
                btnSend.Enabled = false;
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
                MessageBox.Show("Введите корректный порт (1..65535).");
                return;
            }

            btnConnect.Enabled = false;
            bool ok = await _client.ConnectAsync(txtIp.Text, port, txtLogin.Text, txtPassword.Text);

            if (ok)
            {
                lblStatus.Text = "Подключено";
                btnDisconnect.Enabled = true;
                txtPair.Enabled = true;
                btnSend.Enabled = true;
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

        private async void btnSend_Click(object sender, EventArgs e)
        {
            btnSend.Enabled = false;
            await _client.SendPairAsync(txtPair.Text);
            if (_client.IsConnected)
                btnSend.Enabled = true;
        }

        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            await _client.DisconnectAsync();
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