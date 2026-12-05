using System;
using System.Drawing;
using System.Windows.Forms;

namespace SocketClientApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtIp;
        private TextBox txtPort;
        private Button btnConnect;
        private ComboBox cmbMode;
        private TextBox txtMessage;
        private Button btnSend;
        private RichTextBox rtbChat;
        private Label lblStatus;
        private Label lblIp;
        private Label lblPort;
        private Label lblMode;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtIp = new TextBox();
            this.txtPort = new TextBox();
            this.btnConnect = new Button();
            this.cmbMode = new ComboBox();
            this.txtMessage = new TextBox();
            this.btnSend = new Button();
            this.rtbChat = new RichTextBox();
            this.lblStatus = new Label();
            this.lblIp = new Label();
            this.lblPort = new Label();
            this.lblMode = new Label();
            this.SuspendLayout();

            // lblIp
            this.lblIp.AutoSize = true;
            this.lblIp.Location = new Point(15, 18);
            this.lblIp.Name = "lblIp";
            this.lblIp.Text = "IP:";

            // txtIp
            this.txtIp.Location = new Point(42, 15);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new Size(125, 23);

            // lblPort
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new Point(177, 18);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "Порт:";

            // txtPort
            this.txtPort.Location = new Point(217, 15);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new Size(70, 23);

            // btnConnect
            this.btnConnect.Location = new Point(297, 14);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new Size(135, 25);
            this.btnConnect.Text = "Подсоединиться";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new EventHandler(this.btnConnect_Click);

            // lblMode
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new Point(445, 18);
            this.lblMode.Name = "lblMode";
            this.lblMode.Text = "Режим:";

            // cmbMode
            this.cmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMode.Location = new Point(497, 15);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.Size = new Size(130, 23);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(15, 48);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Отключено";

            // rtbChat
            this.rtbChat.Location = new Point(15, 75);
            this.rtbChat.Name = "rtbChat";
            this.rtbChat.ReadOnly = true;
            this.rtbChat.Size = new Size(612, 265);

            // txtMessage
            this.txtMessage.Location = new Point(15, 352);
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new Size(505, 23);

            // btnSend
            this.btnSend.Location = new Point(528, 351);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new Size(99, 25);
            this.btnSend.Text = "Отправить";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new EventHandler(this.btnSend_Click);

            // Form1
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(642, 390);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.rtbChat);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbMode);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtIp);
            this.Controls.Add(this.lblIp);
            this.Name = "Form1";
            this.Text = "Клиент — Сетевой чат";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}