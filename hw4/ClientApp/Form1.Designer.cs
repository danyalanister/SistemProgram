using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyClientApp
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
        private TextBox txtPair;
        private Button btnSend;
        private Label lblStatus;
        private RichTextBox rtbOutput;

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
            this.txtPair = new TextBox();
            this.btnSend = new Button();
            this.lblStatus = new Label();
            this.rtbOutput = new RichTextBox();

            var lblIp = new Label();
            var lblPort = new Label();
            var lblLogin = new Label();
            var lblPass = new Label();
            var lblPair = new Label();

            this.SuspendLayout();

            lblIp.AutoSize = true;
            lblIp.Location = new Point(15, 18);
            lblIp.Text = "IP:";

            this.txtIp.Location = new Point(40, 15);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new Size(110, 23);
            this.txtIp.Text = "127.0.0.1";

            lblPort.AutoSize = true;
            lblPort.Location = new Point(160, 18);
            lblPort.Text = "Порт:";

            this.txtPort.Location = new Point(200, 15);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new Size(65, 23);
            this.txtPort.Text = "9200";

            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(275, 18);
            lblLogin.Text = "Логин:";

            this.txtLogin.Location = new Point(325, 15);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new Size(100, 23);
            this.txtLogin.Text = "user1";

            lblPass.AutoSize = true;
            lblPass.Location = new Point(435, 18);
            lblPass.Text = "Пароль:";

            this.txtPassword.Location = new Point(490, 15);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(100, 23);
            this.txtPassword.Text = "1111";

            this.btnConnect.Location = new Point(15, 48);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new Size(125, 25);
            this.btnConnect.Text = "Подключиться";
            this.btnConnect.Click += new EventHandler(this.btnConnect_Click);

            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Location = new Point(148, 48);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new Size(125, 25);
            this.btnDisconnect.Text = "Отключиться";
            this.btnDisconnect.Click += new EventHandler(this.btnDisconnect_Click);

            lblPair.AutoSize = true;
            lblPair.Location = new Point(285, 52);
            lblPair.Text = "Валюты:";

            this.txtPair.Enabled = false;
            this.txtPair.Location = new Point(345, 49);
            this.txtPair.Name = "txtPair";
            this.txtPair.Size = new Size(145, 23);
            this.txtPair.Text = "USD EURO";

            this.btnSend.Enabled = false;
            this.btnSend.Location = new Point(498, 48);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new Size(125, 25);
            this.btnSend.Text = "Узнать курс";
            this.btnSend.Click += new EventHandler(this.btnSend_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(15, 84);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Отключено";

            this.rtbOutput.Location = new Point(15, 108);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.Size = new Size(608, 275);

            this.ClientSize = new Size(638, 398);
            this.Controls.Add(this.rtbOutput);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtPair);
            this.Controls.Add(lblPair);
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
            this.Text = "Клиент — Курс валют";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
