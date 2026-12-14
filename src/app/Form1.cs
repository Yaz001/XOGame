namespace XandO
{
    public partial class Form1 : Form
    {
        private readonly Random random = new();
        private Button[] cells = Array.Empty<Button>();
        private bool computerTurn;
        private bool roundOver;
        private int playerWins;
        private int computerWins;
        private readonly Label status = new();

        public Form1()
        {
            InitializeComponent();
            cells = new[] { button1, button2, button3, button4, button5, button6, button7, button8, button9 };
            ApplyDesign();
            RestartGame();
        }

        private void ApplyDesign()
        {
            Text = "XO — A little friendly competition";
            BackColor = Color.FromArgb(245, 244, 239);
            ForeColor = Color.FromArgb(45, 59, 66);
            ClientSize = new Size(520, 680);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            var title = new Label { Text = "A little friendly competition.", Font = new Font("Segoe UI", 19, FontStyle.Bold), AutoSize = true, Location = new Point(30, 25) };
            var subtitle = new Label { Text = "YOU ARE X. THE COMPUTER IS O.", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(103, 116, 121), AutoSize = true, Location = new Point(32, 70) };
            Controls.Add(title); Controls.Add(subtitle);
            label1.Location = new Point(32, 110); label2.Location = new Point(285, 110);
            label1.Font = label2.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(76, 111, 123); label2.ForeColor = Color.FromArgb(152, 112, 82);
            for (int i = 0; i < cells.Length; i++)
            {
                var cell = cells[i];
                cell.Location = new Point(32 + i % 3 * 155, 155 + i / 3 * 135);
                cell.Size = new Size(145, 125);
                cell.FlatStyle = FlatStyle.Flat; cell.FlatAppearance.BorderSize = 0;
                cell.Font = new Font("Segoe UI", 40, FontStyle.Regular);
                cell.UseVisualStyleBackColor = false;
                cell.AccessibleName = $"Row {i / 3 + 1}, column {i % 3 + 1}, empty";
            }
            status.Location = new Point(32, 572); status.Size = new Size(456, 30);
            status.Font = new Font("Segoe UI", 11); status.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(status);
            button10.Location = new Point(32, 618); button10.Size = new Size(456, 42);
            button10.Text = "Start a new round"; button10.BackColor = Color.FromArgb(47, 68, 77);
            button10.ForeColor = Color.White; button10.FlatStyle = FlatStyle.Flat; button10.FlatAppearance.BorderSize = 0;
            button10.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            Timer.Interval = 500;
        }

        private void Place(Button cell, string mark)
        {
            cell.Text = mark;
            cell.ForeColor = mark == "X" ? Color.FromArgb(67, 109, 124) : Color.FromArgb(152, 112, 82);
            cell.BackColor = mark == "X" ? Color.FromArgb(225, 236, 239) : Color.FromArgb(241, 231, 218);
            var index = Array.IndexOf(cells, cell);
            cell.AccessibleName = $"Row {index / 3 + 1}, column {index % 3 + 1}, {mark}";
        }

        private bool FinishIfNeeded()
        {
            var winner = GameRules.Winner(cells.Select(c => c.Text).ToArray());
            if (winner == null && cells.Any(c => c.Text == "")) return false;
            Timer.Stop(); roundOver = true; computerTurn = false;
            if (winner == "X") { playerWins++; status.Text = "Well played. This round is yours."; }
            else if (winner == "O") { computerWins++; status.Text = "One for the computer. Another round?"; }
            else status.Text = "A well-matched draw. Go again?";
            UpdateScores();
            return true;
        }

        private void PlayerClickButton(object? sender, EventArgs e)
        {
            if (computerTurn || roundOver || sender is not Button cell || cell.Text != "") return;
            Place(cell, "X");
            if (FinishIfNeeded()) return;
            computerTurn = true; status.Text = "The computer is choosing…"; Timer.Start();
        }

        private void CPUmove(object? sender, EventArgs e)
        {
            Timer.Stop();
            if (!computerTurn || roundOver) return;
            var available = cells.Where(c => c.Text == "").ToArray();
            if (available.Length == 0) return;
            Place(available[random.Next(available.Length)], "O");
            computerTurn = false;
            if (!FinishIfNeeded()) status.Text = "Your move. Make it a good one.";
        }

        private void ResetGame(object? sender, EventArgs e) => RestartGame();
        private void UpdateScores() { label1.Text = $"YOU · X     {playerWins}"; label2.Text = $"COMPUTER · O     {computerWins}"; }
        private void RestartGame()
        {
            Timer.Stop(); computerTurn = false; roundOver = false;
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i].Text = ""; cells[i].Enabled = true; cells[i].BackColor = Color.White;
                cells[i].AccessibleName = $"Row {i / 3 + 1}, column {i % 3 + 1}, empty";
            }
            UpdateScores(); status.Text = "Your move. Make it a good one.";
        }
    }
}
