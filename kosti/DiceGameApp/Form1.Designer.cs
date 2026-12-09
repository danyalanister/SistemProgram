using System;
using System.Drawing;
using System.Windows.Forms;

namespace DiceGameApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private ComboBox cmbMode;
        private Button btnRoll;
        private Button btnReset;
        private Label lblTurn;
        private Label lblScore;
        private Label lblInfo;
        private Panel pnlDie1;
        private Panel pnlDie2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbMode = new ComboBox();
            this.btnRoll = new Button();
            this.btnReset = new Button();
            this.lblTurn = new Label();
            this.lblScore = new Label();
            this.lblInfo = new Label();
            this.pnlDie1 = new Panel();
            this.pnlDie2 = new Panel();
            var lblMode = new Label();

            this.SuspendLayout();

            lblMode.AutoSize = true;
            lblMode.Location = new Point(20, 20);
            lblMode.Text = "Режим игры:";

            this.cmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMode.Items.AddRange(new object[] { "Человек — Человек", "Человек — Компьютер" });
            this.cmbMode.Location = new Point(110, 17);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.SelectedIndex = 0;
            this.cmbMode.Size = new Size(185, 23);
            this.cmbMode.SelectedIndexChanged += new EventHandler(this.cmbMode_SelectedIndexChanged);

            this.btnRoll.Location = new Point(310, 16);
            this.btnRoll.Name = "btnRoll";
            this.btnRoll.Size = new Size(135, 26);
            this.btnRoll.Text = "Бросить кости";
            this.btnRoll.Click += new EventHandler(this.btnRoll_Click);

            this.btnReset.Location = new Point(455, 16);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new Size(95, 26);
            this.btnReset.Text = "Сброс";
            this.btnReset.Click += new EventHandler(this.btnReset_Click);

            this.lblTurn.AutoSize = true;
            this.lblTurn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTurn.Location = new Point(20, 58);
            this.lblTurn.Name = "lblTurn";
            this.lblTurn.Text = "Ход: Игрок 1";

            this.lblScore.AutoSize = true;
            this.lblScore.Font = new Font("Segoe UI", 10F);
            this.lblScore.Location = new Point(20, 86);
            this.lblScore.Name = "lblScore";
            this.lblScore.Text = "Счёт — Игрок 1: 0 | Игрок 2: 0";

            this.pnlDie1.BackColor = Color.White;
            this.pnlDie1.BorderStyle = BorderStyle.FixedSingle;
            this.pnlDie1.Location = new Point(110, 125);
            this.pnlDie1.Name = "pnlDie1";
            this.pnlDie1.Size = new Size(110, 110);
            this.pnlDie1.Paint += new PaintEventHandler(this.DiePanel_Paint);

            this.pnlDie2.BackColor = Color.White;
            this.pnlDie2.BorderStyle = BorderStyle.FixedSingle;
            this.pnlDie2.Location = new Point(260, 125);
            this.pnlDie2.Name = "pnlDie2";
            this.pnlDie2.Size = new Size(110, 110);
            this.pnlDie2.Paint += new PaintEventHandler(this.DiePanel_Paint);

            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new Point(20, 260);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Text = "Нажмите «Бросить кости» для начала раунда.";

            this.ClientSize = new Size(570, 300);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.pnlDie2);
            this.Controls.Add(this.pnlDie1);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblTurn);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnRoll);
            this.Controls.Add(this.cmbMode);
            this.Controls.Add(lblMode);
            this.Name = "Form1";
            this.Text = "Игра в кости (Random.org)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}