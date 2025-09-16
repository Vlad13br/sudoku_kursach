using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Sudoku
{
    public class SudokuBoard
    {
        public SudokuCell[,] Cells { get; private set; } = new SudokuCell[9, 9];
        private Random random = new Random();

        public SudokuBoard(Panel gamePanel, KeyPressEventHandler keyPressHandler, MouseEventHandler mouseClickHandler)
        {
            AdjustPanelAndCells(gamePanel, keyPressHandler, mouseClickHandler);
        }

        private void AdjustPanelAndCells(Panel gamePanel, KeyPressEventHandler keyPressHandler, MouseEventHandler mouseClickHandler)
        {
            gamePanel.SuspendLayout();
            int panelWidth = gamePanel.ClientSize.Width;
            int panelHeight = gamePanel.ClientSize.Height;
            int cellPadding = 1;
            int blockPadding = 3;
            int cellSize = Math.Min(panelWidth, panelHeight) / 9 - cellPadding;

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    Cells[i, j] = new SudokuCell
                    {
                        Font = new Font("Calibri", 16),
                        ForeColor = SystemColors.ControlDarkDark,
                        FlatStyle = FlatStyle.Flat,
                        FlatAppearance = { BorderColor = Color.Black },
                        X = i,
                        Y = j
                    };
                    Cells[i, j].KeyPress += keyPressHandler;
                    Cells[i, j].MouseClick += mouseClickHandler;
                    gamePanel.Controls.Add(Cells[i, j]);

                    int additionalPaddingX = (i / 3) * blockPadding;
                    int additionalPaddingY = (j / 3) * blockPadding;
                    Cells[i, j].Size = new Size(cellSize, cellSize);
                    Cells[i, j].Location = new Point(
                        i * (cellSize + cellPadding) + additionalPaddingX,
                        j * (cellSize + cellPadding) + additionalPaddingY
                    );
                }
            }
            gamePanel.ResumeLayout();
        }


        public bool IsValidNumber(int value, int x, int y)
        {
            for (int i = 0; i < 9; i++)
            {
                if (i != y && Cells[x, i].Value == value)
                    return false;
                if (i != x && Cells[i, y].Value == value)
                    return false;
            }

            for (int i = x - (x % 3); i < x - (x % 3) + 3; i++)
            {
                for (int j = y - (y % 3); j < y - (y % 3) + 3; j++)
                {
                    if (i != x && j != y && Cells[i, j].Value == value)
                        return false;
                }
            }

            return true;
        }

        public void HighlightCells(string value)
        {
            foreach (var cell in Cells)
            {
                cell.BackColor = cell.Text == value ? Color.Yellow : Color.White;
            }
        }
        public void ClearHighlights()
        {
            foreach (var cell in Cells)
            {
                cell.BackColor = SystemColors.Window; 
                cell.ForeColor = SystemColors.ControlText; 
            }
        }

        public void LoadValues()
        {
            foreach (var cell in Cells)
            {
                cell.Value = 0;
                cell.Clear();
            }
            FindValueForNextCell();
        }

        private bool FindValueForNextCell()
        {
            int i = 0, j = 0;
            var numsLeft = new List<int>[9, 9];

            for (i = 0; i < 9; i++)
            {
                for (j = 0; j < 9; j++)
                {
                    numsLeft[i, j] = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                }
            }

            i = 0;
            j = 0;

            while (i < 9)
            {
                bool backtrack = false;

                while (numsLeft[i, j].Count > 0)
                {
                    int value = numsLeft[i, j][random.Next(numsLeft[i, j].Count)];
                    Cells[i, j].Value = value;

                    if (IsValidNumber(value, i, j))
                    {
                        numsLeft[i, j].Remove(value);

                        if (j == 8)
                        {
                            if (i == 8)
                            {
                                return true;
                            }
                            else
                            {
                                i++;
                                j = 0;
                            }
                        }
                        else
                        {
                            j++;
                        }

                        backtrack = false;
                        break;
                    }
                    else
                    {
                        numsLeft[i, j].Remove(value);
                    }
                }

                if (numsLeft[i, j].Count == 0 || backtrack)
                {
                    Cells[i, j].Value = 0;
                    numsLeft[i, j] = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

                    if (j == 0)
                    {
                        if (i == 0)
                        {
                            return false;
                        }
                        else
                        {
                            i--;
                            j = 8;
                        }
                    }
                    else
                    {
                        j--;
                    }

                    backtrack = true;
                }
            }

            return false;
        }

        public void ShowRandomValuesHints(int hintsCount)
        {
            for (int i = 0; i < hintsCount; i++)
            {
                int rX = random.Next(9);
                int rY = random.Next(9);
                Cells[rX, rY].Text = Cells[rX, rY].Value.ToString();
                Cells[rX, rY].ForeColor = Color.Black;
                Cells[rX, rY].IsLocked = true;
            }
        }
    }
}
