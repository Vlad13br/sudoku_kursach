using System.Drawing;
using System.IO;

namespace Sudoku
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            easyButton = new RadioButton();
            IntermediateButton = new RadioButton();
            hardButton = new RadioButton();
            text_timer = new Label();
            game_timer = new Label();
            text_errors = new Label();
            errors = new Label();
            game_difficulty = new Label();
            gamePanel = new Panel();
            game_button = new Button();
            stats_button = new Button();
            pause = new Label();
            SuspendLayout();
            // 
            // easyButton
            // 
            easyButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            easyButton.AutoSize = true;
            easyButton.Font = new Font("Calibri", 12F);
            easyButton.Location = new Point(1022, 400);
            easyButton.Name = "easyButton";
            easyButton.Size = new Size(144, 43);
            easyButton.TabIndex = 1;
            easyButton.TabStop = true;
            easyButton.Text = "Легкий";
            easyButton.UseVisualStyleBackColor = true;
            // 
            // IntermediateButton
            // 
            IntermediateButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            IntermediateButton.AutoSize = true;
            IntermediateButton.Checked = true;
            IntermediateButton.Font = new Font("Calibri", 12F);
            IntermediateButton.Location = new Point(1022, 450);
            IntermediateButton.Name = "IntermediateButton";
            IntermediateButton.Size = new Size(173, 43);
            IntermediateButton.TabIndex = 2;
            IntermediateButton.TabStop = true;
            IntermediateButton.Text = "Середній";
            IntermediateButton.UseVisualStyleBackColor = true;
            // 
            // hardButton
            // 
            hardButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            hardButton.AutoSize = true;
            hardButton.Font = new Font("Calibri", 12F);
            hardButton.Location = new Point(1022, 500);
            hardButton.Name = "hardButton";
            hardButton.Size = new Size(151, 43);
            hardButton.TabIndex = 3;
            hardButton.TabStop = true;
            hardButton.Text = "Важкий";
            hardButton.UseVisualStyleBackColor = true;
            // 
            // text_timer
            // 
            text_timer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            text_timer.AutoSize = true;
            text_timer.Font = new Font("Calibri", 12F);
            text_timer.Location = new Point(1022, 33);
            text_timer.Name = "text_timer";
            text_timer.Size = new Size(64, 39);
            text_timer.TabIndex = 4;
            text_timer.Text = "Час";
            // 
            // game_timer
            // 
            game_timer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            game_timer.AutoSize = true;
            game_timer.Font = new Font("Calibri", 12F);
            game_timer.Location = new Point(1199, 33);
            game_timer.Name = "game_timer";
            game_timer.Size = new Size(33, 39);
            game_timer.TabIndex = 5;
            game_timer.Text = "0";
            // 
            // text_errors
            // 
            text_errors.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            text_errors.AutoSize = true;
            text_errors.Font = new Font("Calibri", 12F);
            text_errors.Location = new Point(1022, 89);
            text_errors.Name = "text_errors";
            text_errors.Size = new Size(141, 39);
            text_errors.TabIndex = 6;
            text_errors.Text = "Помилки";
            // 
            // errors
            // 
            errors.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            errors.AutoSize = true;
            errors.Font = new Font("Calibri", 12F);
            errors.Location = new Point(1199, 89);
            errors.Name = "errors";
            errors.Size = new Size(33, 39);
            errors.TabIndex = 7;
            errors.Text = "0";
            // 
            // game_difficulty
            // 
            game_difficulty.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            game_difficulty.AutoSize = true;
            game_difficulty.Font = new Font("Calibri", 12F);
            game_difficulty.Location = new Point(1022, 324);
            game_difficulty.Name = "game_difficulty";
            game_difficulty.Size = new Size(104, 39);
            game_difficulty.TabIndex = 8;
            game_difficulty.Text = "Рівень";
            // 
            // gamePanel
            // 
            gamePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gamePanel.BackColor = SystemColors.Control;
            gamePanel.Location = new Point(24, 12);
            gamePanel.Name = "gamePanel";
            gamePanel.Size = new Size(1004, 933);
            gamePanel.TabIndex = 11;
            // 
            // game_button
            // 
            game_button.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            game_button.BackColor = Color.LightGray;
            game_button.FlatAppearance.BorderSize = 0;
            game_button.FlatStyle = FlatStyle.Flat;
            game_button.Font = new Font("Arial", 11F, FontStyle.Bold);
            game_button.ForeColor = Color.White;
            game_button.Location = new Point(1022, 570);
            game_button.Name = "game_button";
            game_button.Size = new Size(200, 70);
            game_button.TabIndex = 9;
            game_button.Text = "Нова гра";
            game_button.UseVisualStyleBackColor = false;
            game_button.Click += newGameButton_Click;
            // 
            // stats_button
            // 
            stats_button.BackColor = Color.LightGray;
            stats_button.FlatAppearance.BorderSize = 0;
            stats_button.FlatStyle = FlatStyle.Flat;
            stats_button.Font = new Font("Arial", 11F, FontStyle.Bold);
            stats_button.ForeColor = Color.White;
            stats_button.Location = new Point(1022, 800);
            stats_button.Name = "stats_button";
            stats_button.Size = new Size(200, 70);
            stats_button.TabIndex = 12;
            stats_button.Text = "Статистика";
            stats_button.UseVisualStyleBackColor = true;
            stats_button.Click += stats_click;
            // 
            // pause
            // 
            pause.Font = new Font("Arial", 30F);
            pause.Location = new Point(1045, 160);
            pause.Name = "pause";
            pause.Size = new Size(150, 121);
            pause.TabIndex = 13;
            pause.Text = "⏸️";
            pause.Click += pause_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1274, 979);
            Controls.Add(pause);
            Controls.Add(stats_button);
            Controls.Add(game_button);
            Controls.Add(game_difficulty);
            Controls.Add(errors);
            Controls.Add(text_errors);
            Controls.Add(game_timer);
            Controls.Add(text_timer);
            Controls.Add(hardButton);
            Controls.Add(IntermediateButton);
            Controls.Add(easyButton);
            Controls.Add(gamePanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MaximumSize = new Size(1300, 1050);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sudoku";
            ResumeLayout(false);
            PerformLayout();
        }

        private void Check_button_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

   private Panel gamePanel;
        private RadioButton easyButton;
        private RadioButton IntermediateButton;
        private RadioButton hardButton;
        private Label text_timer;
        private Label game_timer;
        private Label text_errors;
        private Label errors;
        private Label game_difficulty;
        private Button game_button;
        private Button stats_button;
        private Label pause;
    }
}
