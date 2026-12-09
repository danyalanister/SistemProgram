using System;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiceGameApp
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        private readonly Random _fallbackRnd = new Random();
        private readonly System.Windows.Forms.Timer _animTimer = new System.Windows.Forms.Timer();

        private int _die1 = 1;
        private int _die2 = 1;
        private int _animTicks = 0;
        private int _targetDie1 = 1;
        private int _targetDie2 = 1;

        private int _currentPlayer = 1; // 1 = Игрок 1, 2 = Игрок 2 / Компьютер
        private int _score1 = 0;
        private int _score2 = 0;
        private int _roundSum1 = 0;
        private bool _isRolling = false;

        public Form1()
        {
            InitializeComponent();
            _animTimer.Interval = 60;
            _animTimer.Tick += AnimTimer_Tick;
            UpdateLabels();
        }

        private bool IsVsComputer => cmbMode.SelectedIndex == 1;

        private string GetPlayerName(int player)
        {
            if (player == 1) return "Игрок 1";
            return IsVsComputer ? "Компьютер" : "Игрок 2";
        }

        private void cmbMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void ResetGame()
        {
            _animTimer.Stop();
            _isRolling = false;
            _currentPlayer = 1;
            _score1 = 0;
            _score2 = 0;
            _roundSum1 = 0;
            _die1 = 1;
            _die2 = 1;
            btnRoll.Enabled = true;
            pnlDie1.Invalidate();
            pnlDie2.Invalidate();
            UpdateLabels();
            lblInfo.Text = "Игра сброшена. Ход: Игрок 1.";
        }

        private async void btnRoll_Click(object sender, EventArgs e)
        {
            if (_isRolling) return;
            await ExecuteTurnAsync();
        }

        private async Task ExecuteTurnAsync()
        {
            _isRolling = true;
            btnRoll.Enabled = false;
            cmbMode.Enabled = false;

            string actor = GetPlayerName(_currentPlayer);
            lblInfo.Text = $"{actor} бросает кости через Random.org...";

            var (d1, d2, fromApi) = await RollDiceFromRandomOrgAsync();
            _targetDie1 = d1;
            _targetDie2 = d2;
            _animTicks = 0;

            lblInfo.Text = fromApi
                ? $"{actor}: получены значения с Random.org, идёт бросок..."
                : $"{actor}: Random.org недоступен, используется локальный генератор...";

            _animTimer.Start();

            // Ждём завершения анимации броска
            while (_animTimer.Enabled)
            {
                await Task.Delay(50);
            }

            _die1 = _targetDie1;
            _die2 = _targetDie2;
            pnlDie1.Top = 125;
            pnlDie2.Top = 125;
            pnlDie1.Invalidate();
            pnlDie2.Invalidate();

            int sum = _die1 + _die2;

            if (_currentPlayer == 1)
            {
                _roundSum1 = sum;
                _currentPlayer = 2;
                UpdateLabels();
                lblInfo.Text = $"Игрок 1 выбросил {_die1} + {_die2} = {sum}. Теперь ходит {GetPlayerName(2)}.";
                _isRolling = false;

                if (IsVsComputer)
                {
                    await Task.Delay(600);
                    await ExecuteTurnAsync();
                }
                else
                {
                    btnRoll.Enabled = true;
                    cmbMode.Enabled = true;
                }
            }
            else
            {
                string winnerText;
                if (_roundSum1 > sum)
                {
                    _score1++;
                    winnerText = $"Победил Игрок 1 ({_roundSum1} против {sum})!";
                }
                else if (sum > _roundSum1)
                {
                    _score2++;
                    winnerText = $"Победил {GetPlayerName(2)} ({sum} против {_roundSum1})!";
                }
                else
                {
                    winnerText = $"Ничья ({sum} = {sum})!";
                }

                _currentPlayer = 1;
                UpdateLabels();
                lblInfo.Text = $"{GetPlayerName(2)} выбросил {_die1} + {_die2} = {sum}. {winnerText}";
                _isRolling = false;
                btnRoll.Enabled = true;
                cmbMode.Enabled = true;
            }
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            _animTicks++;
            _die1 = _fallbackRnd.Next(1, 7);
            _die2 = _fallbackRnd.Next(1, 7);

            // Небольшой подброс кубиков вверх/вниз для наглядности анимации
            int offset = (_animTicks % 2 == 0) ? -6 : 4;
            pnlDie1.Top = 125 + offset;
            pnlDie2.Top = 125 - offset;

            pnlDie1.Invalidate();
            pnlDie2.Invalidate();

            if (_animTicks >= 12)
            {
                _animTimer.Stop();
            }
        }

        private async Task<(int d1, int d2, bool fromApi)> RollDiceFromRandomOrgAsync()
        {
            try
            {
                string url = "https://www.random.org/integers/?num=2&min=1&max=6&col=1&base=10&format=plain&rnd=new";
                string text = await _http.GetStringAsync(url);
                string[] lines = text.Split(new[] { '\r', '\n', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                if (lines.Length >= 2 &&
                    int.TryParse(lines[0], out int a) && a >= 1 && a <= 6 &&
                    int.TryParse(lines[1], out int b) && b >= 1 && b <= 6)
                {
                    return (a, b, true);
                }
            }
            catch
            {
                // Переходим на резервный генератор при проблемах с сетью
            }

            return (_fallbackRnd.Next(1, 7), _fallbackRnd.Next(1, 7), false);
        }

        private void DiePanel_Paint(object sender, PaintEventArgs e)
        {
            int value = (sender == pnlDie1) ? _die1 : _die2;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = ((Control)sender).Width;
            int h = ((Control)sender).Height;
            int r = 8;

            // Точки кости для значений 1..6 (в относительных долях ширины/высоты)
            var dots = GetDotPositions(value);
            using (var brush = new SolidBrush(Color.Black))
            {
                foreach (var pt in dots)
                {
                    float cx = pt.X * w - r;
                    float cy = pt.Y * h - r;
                    g.FillEllipse(brush, cx, cy, r * 2, r * 2);
                }
            }
        }

        private PointF[] GetDotPositions(int value)
        {
            switch (value)
            {
                case 1:
                    return new[] { new PointF(0.5f, 0.5f) };
                case 2:
                    return new[] { new PointF(0.28f, 0.28f), new PointF(0.72f, 0.72f) };
                case 3:
                    return new[] { new PointF(0.28f, 0.28f), new PointF(0.5f, 0.5f), new PointF(0.72f, 0.72f) };
                case 4:
                    return new[]
                    {
                        new PointF(0.28f, 0.28f), new PointF(0.72f, 0.28f),
                        new PointF(0.28f, 0.72f), new PointF(0.72f, 0.72f)
                    };
                case 5:
                    return new[]
                    {
                        new PointF(0.28f, 0.28f), new PointF(0.72f, 0.28f),
                        new PointF(0.5f, 0.5f),
                        new PointF(0.28f, 0.72f), new PointF(0.72f, 0.72f)
                    };
                default:
                    return new[]
                    {
                        new PointF(0.28f, 0.25f), new PointF(0.72f, 0.25f),
                        new PointF(0.28f, 0.5f),  new PointF(0.72f, 0.5f),
                        new PointF(0.28f, 0.75f), new PointF(0.72f, 0.75f)
                    };
            }
        }

        private void UpdateLabels()
        {
            lblTurn.Text = $"Ход: {GetPlayerName(_currentPlayer)}";
            lblScore.Text = $"Счёт — Игрок 1: {_score1} | {GetPlayerName(2)}: {_score2}";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _animTimer.Stop();
            _animTimer.Dispose();
            base.OnFormClosing(e);
        }
    }
}