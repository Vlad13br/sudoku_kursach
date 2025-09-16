using Newtonsoft.Json;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System;

namespace StatsForm
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            LoadStatistics();
        }
        private string statisticsFilePath = "statistics.json";

        private void LoadStatistics()
        {
            if (File.Exists(statisticsFilePath))
            {
                string json = File.ReadAllText(statisticsFilePath);
                var statistics = JsonConvert.DeserializeObject<List<GameStats>>(json);
                dataGridView1.DataSource = statistics;
            }
            else
            {
                MessageBox.Show("No statistics file found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    public class GameStats
    {
        public string Difficulty { get; set; }
        public int ErrorCount { get; set; }
        public string ElapsedTime { get; set; }
        public DateTime CompletionTime { get; set; }
    }
}