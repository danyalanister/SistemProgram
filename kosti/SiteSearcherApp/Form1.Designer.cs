using System;
using System.Drawing;
using System.Windows.Forms;

namespace SiteSearcherApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtUrl;
        private TextBox txtQuery;
        private NumericUpDown numMaxSeconds;
        private NumericUpDown numThreads;
        private Button btnStart;
        private Button btnPause;
        private Button btnStop;
        private Button btnAddThread;
        private Button btnRemoveThread;
        private Label lblStatus;
        private RichTextBox rtbLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtUrl = new TextBox();
            this.txtQuery = new TextBox();
            this.numMaxSeconds = new NumericUpDown();
            this.numThreads = new NumericUpDown();
            this.btnStart = new Button();
            this.btnPause = new Button();
            this.btnStop = new Button();
            this.btnAddThread = new Button();
            this.btnRemoveThread = new Button();
            this.lblStatus = new Label();
            this.rtbLog = new RichTextBox();

            var lblUrl = new Label();
            var lblQuery = new Label();
            var lblSec = new Label();
            var lblThr = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.numMaxSeconds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThreads)).BeginInit();
            this.SuspendLayout();

            lblUrl.AutoSize = true;
            lblUrl.Location = new Point(15, 18);
            lblUrl.Text = "Сайт (URL):";

            this.txtUrl.Location = new Point(95, 15);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.Size = new Size(270, 23);
            this.txtUrl.Text = "https://example.com";

            lblQuery.AutoSize = true;
            lblQuery.Location = new Point(375, 18);
            lblQuery.Text = "Текст:";

            this.txtQuery.Location = new Point(425, 15);
            this.txtQuery.Name = "txtQuery";
            this.txtQuery.Size = new Size(180, 23);
            this.txtQuery.Text = "Example Domain";

            lblSec.AutoSize = true;
            lblSec.Location = new Point(15, 50);
            lblSec.Text = "Макс. время (сек, 0=без лимита):";

            this.numMaxSeconds.Location = new Point(225, 47);
            this.numMaxSeconds.Maximum = 3600;
            this.numMaxSeconds.Minimum = 0;
            this.numMaxSeconds.Name = "numMaxSeconds";
            this.numMaxSeconds.Size = new Size(65, 23);
            this.numMaxSeconds.Value = 20;

            lblThr.AutoSize = true;
            lblThr.Location = new Point(305, 50);
            lblThr.Text = "Потоков:";

            this.numThreads.Location = new Point(365, 47);
            this.numThreads.Maximum = 20;
            this.numThreads.Minimum = 1;
            this.numThreads.Name = "numThreads";
            this.numThreads.Size = new Size(50, 23);
            this.numThreads.Value = 3;

            this.btnRemoveThread.Location = new Point(422, 46);
            this.btnRemoveThread.Name = "btnRemoveThread";
            this.btnRemoveThread.Size = new Size(32, 25);
            this.btnRemoveThread.Text = "-";
            this.btnRemoveThread.Click += new EventHandler(this.btnRemoveThread_Click);

            this.btnAddThread.Location = new Point(458, 46);
            this.btnAddThread.Name = "btnAddThread";
            this.btnAddThread.Size = new Size(32, 25);
            this.btnAddThread.Text = "+";
            this.btnAddThread.Click += new EventHandler(this.btnAddThread_Click);

            this.btnStart.Location = new Point(15, 82);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new Size(110, 26);
            this.btnStart.Text = "Старт";
            this.btnStart.Click += new EventHandler(this.btnStart_Click);

            this.btnPause.Enabled = false;
            this.btnPause.Location = new Point(135, 82);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new Size(115, 26);
            this.btnPause.Text = "Пауза";
            this.btnPause.Click += new EventHandler(this.btnPause_Click);

            this.btnStop.Enabled = false;
            this.btnStop.Location = new Point(260, 82);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new Size(115, 26);
            this.btnStop.Text = "Остановить";
            this.btnStop.Click += new EventHandler(this.btnStop_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(15, 116);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Статус: ожидание";

            this.rtbLog.Location = new Point(15, 140);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new Size(760, 340);

            this.ClientSize = new Size(790, 495);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnAddThread);
            this.Controls.Add(this.btnRemoveThread);
            this.Controls.Add(this.numThreads);
            this.Controls.Add(lblThr);
            this.Controls.Add(this.numMaxSeconds);
            this.Controls.Add(lblSec);
            this.Controls.Add(this.txtQuery);
            this.Controls.Add(lblQuery);
            this.Controls.Add(this.txtUrl);
            this.Controls.Add(lblUrl);
            this.Name = "Form1";
            this.Text = "Поиск по сайту (многопоточный парсер)";

            ((System.ComponentModel.ISupportInitialize)(this.numMaxSeconds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThreads)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}