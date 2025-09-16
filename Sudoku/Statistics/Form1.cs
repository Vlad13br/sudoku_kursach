using ClassLibrary1;

namespace Statistics
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            List<GameStats> statistics = FileManager.LoadStats();

            if (statistics != null && statistics.Count > 0)
            {
                dataGridView1.DataSource = statistics;
                CustomizeDataGridView();
            }
            else
            {
                dataGridView1.DataSource = new List<GameStats>();
                MessageBox.Show("No statistics found in the file.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CustomizeDataGridView()
        {
            // Встановити назви колонок на українську мову
            if (dataGridView1.Columns["Difficulty"] != null)
            {
                dataGridView1.Columns["Difficulty"].HeaderText = "Рівень складності";
            }
            if (dataGridView1.Columns["ErrorCount"] != null)
            {
                dataGridView1.Columns["ErrorCount"].HeaderText = "Кількість помилок";
            }
            if (dataGridView1.Columns["ElapsedTime"] != null)
            {
                dataGridView1.Columns["ElapsedTime"].HeaderText = "Час проходження";
            }
            if (dataGridView1.Columns["CompletionTime"] != null)
            {
                dataGridView1.Columns["CompletionTime"].HeaderText = "Час завершення";
            }
        }
    }
}
