using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyServerApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtIp;
        private TextBox txtPort;
        private NumericUpDown numMaxRequests;
        private NumericUpDown numMaxClients;
        private CheckBox chkAuth;
        private Button btnToggle;
        private TextBox txtNewLogin;
        private TextBox txtNewPass;
        private Button btnAddUser;
        private Label lblStatus;
        private RichTextBox rtbLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtIp = new TextBox();
            this.txtPort = new TextBox();
            this.numMaxRequests = new NumericUpDown();
            this.numMaxClients = new NumericUpDown();
            this.chkAuth = new CheckBox();
            this.btnToggle = new Button();
            this.txtNewLogin = new TextBox();
            this.txtNewPass = new TextBox();
            this.btnAddUser = new Button();
            this.lblStatus = new Label();
            this.rtbLog = new RichTextBox();

            var lblIp = new Label();
            var lblPort = new Label();
            var lblReq = new Label();
            var lblCli = new Label();
            var lblNewLogin = new Label();
            var lblNewPass = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.numMaxRequests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxClients)).BeginInit();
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

            lblReq.AutoSize = true;
            lblReq.Location = new Point(275, 18);
            lblReq.Text = "Лимит запросов:";

            this.numMaxRequests.Location = new Point(375, 15);
            this.numMaxRequests.Maximum = 1000;
            this.numMaxRequests.Minimum = 0;
            this.numMaxRequests.Name = "numMaxRequests";
            this.numMaxRequests.Size = new Size(55, 23);
            this.numMaxRequests.Value = 3;

            lblCli.AutoSize = true;
            lblCli.Location = new Point(440, 18);
            lblCli.Text = "Макс. клиентов:";

            this.numMaxClients.Location = new Point(545, 15);
            this.numMaxClients.Maximum = 1000;
            this.numMaxClients.Minimum = 0;
            this.numMaxClients.Name = "numMaxClients";
            this.numMaxClients.Size = new Size(55, 23);
            this.numMaxClients.Value = 2;

            this.btnToggle.Location = new Point(615, 14);
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new Size(135, 25);
            this.btnToggle.Text = "Запустить";
            this.btnToggle.Click += new EventHandler(this.btnToggle_Click);

            this.chkAuth.AutoSize = true;
            this.chkAuth.Checked = true;
            this.chkAuth.CheckState = CheckState.Checked;
            this.chkAuth.Location = new Point(15, 48);
            this.chkAuth.Name = "chkAuth";
            this.chkAuth.Text = "Проверка логина/пароля (по умолчанию: user1/1111, user2/2222)";

            lblNewLogin.AutoSize = true;
            lblNewLogin.Location = new Point(15, 78);
            lblNewLogin.Text = "Новый логин:";

            this.txtNewLogin.Location = new Point(105, 75);
            this.txtNewLogin.Name = "txtNewLogin";
            this.txtNewLogin.Size = new Size(115, 23);

            lblNewPass.AutoSize = true;
            lblNewPass.Location = new Point(230, 78);
            lblNewPass.Text = "Пароль:";

            this.txtNewPass.Location = new Point(285, 75);
            this.txtNewPass.Name = "txtNewPass";
            this.txtNewPass.Size = new Size(115, 23);

            this.btnAddUser.Location = new Point(410, 74);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new Size(145, 25);
            this.btnAddUser.Text = "Добавить пользователя";
            this.btnAddUser.Click += new EventHandler(this.btnAddUser_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(15, 108);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Сервер остановлен";

            this.rtbLog.Location = new Point(15, 132);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new Size(735, 310);

            this.ClientSize = new Size(765, 458);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnAddUser);
            this.Controls.Add(this.txtNewPass);
            this.Controls.Add(lblNewPass);
            this.Controls.Add(this.txtNewLogin);
            this.Controls.Add(lblNewLogin);
            this.Controls.Add(this.chkAuth);
            this.Controls.Add(this.btnToggle);
            this.Controls.Add(this.numMaxClients);
            this.Controls.Add(lblCli);
            this.Controls.Add(this.numMaxRequests);
            this.Controls.Add(lblReq);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(lblPort);
            this.Controls.Add(this.txtIp);
            this.Controls.Add(lblIp);
            this.Name = "Form1";
            this.Text = "Сервер — Курс валют";

            ((System.ComponentModel.ISupportInitialize)(this.numMaxRequests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxClients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
