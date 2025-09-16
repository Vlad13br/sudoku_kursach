using Newtonsoft.Json;

namespace ClassLibrary1
{
    public static class FileManager
    {
        private static readonly string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "gamestats.json");

        public static List<GameStats> LoadStats()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    return JsonConvert.DeserializeObject<List<GameStats>>(json) ?? new List<GameStats>();
                }
                catch (Exception ex)
                {
                    return new List<GameStats>();
                }
            }
            return new List<GameStats>();
        }

        public static void SaveStats(List<GameStats> statistics)
        {
                string json = JsonConvert.SerializeObject(statistics, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(filePath, json);
            
        }
    }
}
