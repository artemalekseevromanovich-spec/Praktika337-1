using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public class Form1 : Form
{
    private Button[] cells = new Button[9];
    private string[] board = new string[9];
    private Random rnd = new Random();
    private TableLayoutPanel grid;
    private Label statusLabel;
    private Button restartBtn;

    public Form1()
    {
        Text = "Krestiki-Nолики Pro";
        Size = new Size(450, 550);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.FromArgb(20, 20, 20);

        statusLabel = new Label()
        {
            Text = "Твой ход (X)",
            Dock = DockStyle.Top,
            Height = 50,
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 16, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        Controls.Add(statusLabel);

        grid = new TableLayoutPanel()
        {
            RowCount = 3,
            ColumnCount = 3,
            Dock = DockStyle.Top,
            Height = 400,
            BackColor = Color.Transparent,
            Padding = new Padding(10)
        };

        for (int i = 0; i < 3; i++)
        {
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        }

        for (int i = 0; i < 9; i++)
        {
            int index = i;
            cells[i] = new Button()
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White,
                FlatAppearance = { BorderSize = 0 },
                Margin = new Padding(5)
            };
            cells[i].Click += (s, e) => PlayerMove(index);
            cells[i].MouseEnter += (s, e) => cells[index].BackColor = Color.FromArgb(70, 70, 70);
            cells[i].MouseLeave += (s, e) => cells[index].BackColor = board[index] == null ? Color.FromArgb(40, 40, 40) : cells[index].BackColor;
            grid.Controls.Add(cells[i]);
        }

        Controls.Add(grid);

        restartBtn = new Button()
        {
            Text = "Новая игра",
            Dock = DockStyle.Bottom,
            Height = 50,
            BackColor = Color.FromArgb(0, 122, 204),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat
        };
        restartBtn.FlatAppearance.BorderSize = 0;
        restartBtn.MouseEnter += (s, e) => restartBtn.BackColor = Color.FromArgb(0, 150, 255);
        restartBtn.MouseLeave += (s, e) => restartBtn.BackColor = Color.FromArgb(0, 122, 204);
        restartBtn.Click += (s, e) => Reset();
        Controls.Add(restartBtn);
    }

    private void PlayerMove(int i)
    {
        if (board[i] != null) return;

        board[i] = "X";
        cells[i].Text = "X";

        if (CheckWin("X"))
        {
            statusLabel.Text = "Ты выиграл! 🎉";
            DisableBoard();
            return;
        }

        if (board.All(x => x != null))
        {
            statusLabel.Text = "Ничья!";
            return;
        }

        BotMove();
    }

    private void BotMove()
    {
        var empty = board.Select((v, idx) => new { v, idx })
                         .Where(x => x.v == null)
                         .Select(x => x.idx)
                         .ToList();

        if (empty.Count == 0) return;

        int bot = empty[rnd.Next(empty.Count)];
        board[bot] = "O";
        cells[bot].Text = "O";

        if (CheckWin("O"))
        {
            statusLabel.Text = "Бот выиграл 🤖";
            DisableBoard();
        }
        else
        {
            statusLabel.Text = "Твой ход (X)";
        }
    }

    private bool CheckWin(string player)
    {
        int[,] w = {
            {0,1,2},{3,4,5},{6,7,8},
            {0,3,6},{1,4,7},{2,5,8},
            {0,4,8},{2,4,6}
        };

        for (int i = 0; i < 8; i++)
            if (board[w[i, 0]] == player && board[w[i, 1]] == player && board[w[i, 2]] == player)
                return true;

        return false;
    }

    private void Reset()
    {
        board = new string[9];
        foreach (var b in cells) { b.Text = ""; b.Enabled = true; b.BackColor = Color.FromArgb(40, 40, 40); }
        statusLabel.Text = "Твой ход (X)";
    }

    private void DisableBoard()
    {
        foreach (var b in cells) b.Enabled = false;
    }
}



//cd "C:\Users\admin\Desktop\krestiki-noliki\KrestikiNoliki"
//dir *.csproj
//dotnet run