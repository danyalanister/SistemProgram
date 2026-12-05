using System;
using System.Windows.Forms;
using SocketChatCore;

namespace SocketServerApp
{
    public partial class Form1 : Form
    {
        private readonly ChatSocketEngine _engine = new ChatSocketEngine();
        private readonly System.Windows.Forms.Timer _botTimer = new System.Windows.Forms.Timer();

        public Form1()
        {
            InitializeComponent();

            txtIp.Text = "127.0.0.1";
            txtPort.Text = "9000";

            cmbMode.Items.AddRange(new object[] { "Человек", "Компьютер" });
            cmbMode.SelectedIndex = 0;
            cmbMode.SelectedIndexChanged += (s, e) => UpdateModeUi();

            _engine.OnLog += AppendLogSafe;
            _engine.OnStatusChanged += status => SafeUi(() => lblStatus.Text = status);
            _engine.OnDisconnected += () => SafeUi(() =>
            {
                _botTimer.Stop();
                btnStart.Enabled = true;
                btnSend.Enabled = false;
            });

            _botTimer.Interval = 2500;
            _botTimer.Tick += BotTimer_Tick;

            btnSend.Enabled = false;
            UpdateModeUi();
        }

        private SenderMode CurrentMode =>
            cmbMode.SelectedItem?.ToString() == "Компьютер" ? SenderMode.Computer : SenderMode.Human;

        private void UpdateModeUi()
        {
            bool isHuman = CurrentMode == SenderMode.Human;
            txtMessage.Enabled = isHuman;
            btnSend.Enabled = isHuman && _engine.IsConnected;

            if (!isHuman && _engine.IsConnected)
                _botTimer.Start();
            else
                _botTimer.Stop();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Введите корректный порт (1..65535).");
                return;
            }

            btnStart.Enabled = false;
            await _engine.StartServerAsync(txtIp.Text, port);
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (CurrentMode != SenderMode.Human) return;

            if (_engine.SendMessage(txtMessage.Text, "Сервер"))
            {
                txtMessage.Clear();
                txtMessage.Focus();
            }
        }

        private void BotTimer_Tick(object sender, EventArgs e)
        {
            if (CurrentMode != SenderMode.Computer || !_engine.IsConnected)
            {
                _botTimer.Stop();
                return;
            }

            string phrase = _engine.GetRandomBotPhrase();
            _engine.SendMessage(phrase, "Сервер (Бот)");
        }

        private void AppendLogSafe(string text)
        {
            SafeUi(() =>
            {
                rtbChat.AppendText($"{DateTime.Now:HH:mm:ss} {text}{Environment.NewLine}");
                rtbChat.ScrollToCaret();

                if (_engine.IsConnected)
                {
                    btnSend.Enabled = (CurrentMode == SenderMode.Human);
                    if (CurrentMode == SenderMode.Computer && !_botTimer.Enabled)
                        _botTimer.Start();
                }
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
            _botTimer.Stop();
            _engine.Dispose();
            base.OnFormClosing(e);
        }
    }
}