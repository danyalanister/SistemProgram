using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuoteServerApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtIp;
        private TextBox txtPort;
        private NumericUpDown numMaxQuotes;
        private NumericUpDown numMaxClients;
        private CheckBox chkAuth;
        private Button btnToggleServer;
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
            this.numMaxQuotes = new NumericUpDown();
            this.numMaxClients = new NumericUpDown();
            this.chkAuth = new CheckBox();
            this.btnToggleServer = new Button();
            this.lblStatus = new Label();
            this.rtbLog = new RichTextBox();
            var lblIp = new Label();
            var lblPort = new Label();
            var lblQuotes = new Label();
            var lblClients = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.numMaxQuotes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxClients)).BeginInit();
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

            lblQuotes.AutoSize = true;
            lblQuotes.Location = new Point(280, 18);
            lblQuotes.Text = "Лимит цитат:";

            this.numMaxQuotes.Location = new Point(365, 15);
            this.numMaxQuotes.Maximum = 1000;
            this.numMaxQuotes.Minimum = 0;
            this.numMaxQuotes.Name = "numMaxQuotes";
            this.numMaxQuotes.Size = new Size(55, 23);
            this.numMaxQuotes.Value = 3;

            lblClients.AutoSize = true;
            lblClients.Location = new Point(430, 18);
            lblClients.Text = "Макс. клиентов:";

            this.numMaxClients.Location = new Point(535, 15);
            this.numMaxClients.Maximum = 1000;
            this.numMaxClients.Minimum = 0;
            this.numMaxClients.Name = "numMaxClients";
            this.numMaxClients.Size = new Size(55, 23);
            this.numMaxClients.Value = 2;

            this.chkAuth.AutoSize = true;
            this.chkAuth.Checked = true;
            this.chkAuth.CheckState = CheckState.Checked;
            this.chkAuth.Location = new Point(15, 48);
            this.chkAuth.Name = "chkAuth";
            this.chkAuth.Text = "Логин и пароль (student1/1234, student2/qwerty, admin/admin123)";

            this.btnToggleServer.Location = new Point(605, 14);
            this.btnToggleServer.Name = "btnToggleServer";
            this.btnToggleServer.Size = new Size(135, 25);
            this.btnToggleServer.Text = "Запустить";
            this.btnToggleServer.Click += new EventHandler(this.btnToggleServer_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(15, 75);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Сервер остановлен";

            this.rtbLog.Location = new Point(15, 100);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new Size(725, 310);

            this.ClientSize = new Size(755, 425);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnToggleServer);
            this.Controls.Add(this.chkAuth);
            this.Controls.Add(this.numMaxClients);
            this.Controls.Add(lblClients);
            this.Controls.Add(this.numMaxQuotes);
            this.Controls.Add(lblQuotes);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(lblPort);
            this.Controls.Add(this.txtIp);
            this.Controls.Add(lblIp);
            this.Name = "Form1";
            this.Text = "Сервер — Генератор цитат";

            ((System.ComponentModel.ISupportInitialize)(this.numMaxQuotes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxClients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
