using ClassLibrary1;
using Statistics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Sudoku
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer gameTimer;
        private int count_errors;
        private int elapsed_time;
        private bool pause_game = false;
        private SudokuBoard sudokuBoard;

        public Form1()
        {
            InitializeComponent();
            sudokuBoard = new SudokuBoard(gamePanel, cell_keyPressed, cell_MouseClick);
            startNewGame();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            elapsed_time++;
            int minutes = elapsed_time / 60;
            int seconds = elapsed_time % 60;
            game_timer.Text = $"{minutes:D2}:{seconds:D2}";
        }

        private void cell_keyPressed(object sender, KeyPressEventArgs e)
        {
            var cell = sender as SudokuCell;
            if (cell.IsLocked)
                return;

            if (int.TryParse(e.KeyChar.ToString(), out int value))
            {
                if (value == 0)
                    cell.Clear();
                else
                    cell.Text = value.ToString();

                cell.ForeColor = SystemColors.ControlDarkDark;

                if (!sudokuBoard.IsValidNumber(value, cell.X, cell.Y))
                {
                    count_errors++;
                    cell.ForeColor = Color.Red;
                    errors.Text = $"{count_errors}";
                }
                else
                {
                    sudokuBoard.HighlightCells(value.ToString());
                }

                if (IsSudokuCompleted())
                {
                    gameTimer.Stop();
                    MessageBox.Show("Ви виграли!");
                    string difficulty = easyButton.Checked ? "Легкий" : IntermediateButton.Checked ? "Середній" : "Важкий";
                    SaveStats(difficulty, count_errors, game_timer.Text);
                }
            }
        }

        private bool IsSudokuCompleted()
        {
            foreach (var cell in sudokuBoard.Cells)
            {
                if (cell.Text == string.Empty || !sudokuBoard.IsValidNumber(int.Parse(cell.Text), cell.X, cell.Y))
                {
                    return false;
                }
            }
            return true;
        }

        private void cell_MouseClick(object sender, MouseEventArgs e)
        {
            var cell = sender as SudokuCell;
            if (cell.IsLocked)
            {
                sudokuBoard.HighlightCells(cell.Text);
            }
        }

        private void startNewGame()
        {

            sudokuBoard.ClearHighlights();
            sudokuBoard.LoadValues();
            int hintsCount = easyButton.Checked ? 46 : IntermediateButton.Checked ? 36 : 26;
            sudokuBoard.ShowRandomValuesHints(hintsCount);

            count_errors = 0;
            errors.Text = $"{count_errors}";

            elapsed_time = 0;

            if (gameTimer == null)
            {
                gameTimer = new System.Windows.Forms.Timer
                {
                    Interval = 1000
                };
                gameTimer.Tick += GameTimer_Tick;
            }

            gameTimer.Start();
        }

        private void SaveStats(string difficulty, int errorCount, string elapsedTime)
        {
            var stats = new GameStats
            {
                Difficulty = difficulty,
                ErrorCount = errorCount,
                ElapsedTime = elapsedTime,
                CompletionTime = DateTime.Now
            };

            List<GameStats> statistics = FileManager.LoadStats();
            statistics.Add(stats);
            FileManager.SaveStats(statistics);
        }

        public void stats_click(object sender, EventArgs e)
        {
            Form2 statsForm = new Form2();
            statsForm.ShowDialog();
        }

        private void newGameButton_Click(object sender, EventArgs e)
        {
            startNewGame();
        }

        private void pause_Click(object sender, EventArgs e)
        {
            if (!pause_game)
            {
                gameTimer.Stop();
                pause_game = true;

                foreach (var cell in sudokuBoard.Cells)
                {
                    cell.Enabled = false;
                }

                pause.Text = "▶";
            }
            else
            {
                gameTimer.Start();
                pause_game = false;

                foreach (var cell in sudokuBoard.Cells)
                {
                    cell.Enabled = true;
                }

                pause.Text = "⏸️";
            }
        }
    }
}
