using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuoteClientApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtIp;
        private TextBox txtPort;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnConnect;
        private Button btnDisconnect;
        private Button btnGetQuote;
        private Label lblStatus;
        private RichTextBox rtbQuotes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtIp = new TextBox();
            this.txtPort = new TextBox();
            this.txtLogin = new TextBox();
            this.txtPassword = new TextBox();
            this.btnConnect = new Button();
            this.btnDisconnect = new Button();
            this.btnGetQuote = new Button();
            this.lblStatus = new Label();
            this.rtbQuotes = new RichTextBox();
            var lblIp = new Label();
            var lblPort = new Label();
            var lblLogin = new Label();
            var lblPass = new Label();

            this.SuspendLayout();

            lblIp.AutoSize = true;
            lblIp.Location = new Point(15, 18);
            lblIp.Text = "IP:";

            this.txtIp.Location = new Point(40, 15);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new Size(115, 23);
            this.txtIp.Text = "127.0.0.1";

            lblPort.AutoSize = true;
            lblPort.Location = new Point(165, 18);
            lblPort.Text = "Порт:";

            this.txtPort.Location = new Point(205, 15);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new Size(65, 23);
            this.txtPort.Text = "9100";

            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(15, 50);
            lblLogin.Text = "Логин:";

            this.txtLogin.Location = new Point(65, 47);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new Size(110, 23);
            this.txtLogin.Text = "student1";

            lblPass.AutoSize = true;
            lblPass.Location = new Point(185, 50);
            lblPass.Text = "Пароль:";

            this.txtPassword.Location = new Point(240, 47);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(110, 23);
            this.txtPassword.Text = "1234";

            this.btnConnect.Location = new Point(365, 15);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new Size(120, 25);
            this.btnConnect.Text = "Подключиться";
            this.btnConnect.Click += new EventHandler(this.btnConnect_Click);

            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Location = new Point(365, 46);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new Size(120, 25);
            this.btnDisconnect.Text = "Отключиться";
            this.btnDisconnect.Click += new EventHandler(this.btnDisconnect_Click);

            this.btnGetQuote.Enabled = false;
            this.btnGetQuote.Location = new Point(500, 15);
            this.btnGetQuote.Name = "btnGetQuote";
            this.btnGetQuote.Size = new Size(155, 56);
            this.btnGetQuote.Text = "Получить цитату";
            this.btnGetQuote.Click += new EventHandler(this.btnGetQuote_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(15, 82);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Отключено";

            this.rtbQuotes.Location = new Point(15, 108);
            this.rtbQuotes.Name = "rtbQuotes";
            this.rtbQuotes.ReadOnly = true;
            this.rtbQuotes.Size = new Size(640, 275);

            this.ClientSize = new Size(670, 398);
            this.Controls.Add(this.rtbQuotes);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnGetQuote);
            this.Controls.Add(this.btnDisconnect);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(lblPass);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(lblLogin);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(lblPort);
            this.Controls.Add(this.txtIp);
            this.Controls.Add(lblIp);
            this.Name = "Form1";
            this.Text = "Клиент — Генератор цитат";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
