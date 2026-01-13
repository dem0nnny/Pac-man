using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace HighScoreLibrary
{
    public class HighScoreManager
    {
        public string HighScoreFile { get; }
        public HighScoreManager(string path)
        {
            HighScoreFile = path;
        }
        public void EndOfGame(int score, string result)
        {
            Console.Write("\nEnter your name: ");
            string name = Console.ReadLine();

            SaveHighScore(name, score, result);

            Console.WriteLine("\nHigh Scores:\n");
            DisplayHighScores();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey(true);
        }
        public void SaveHighScore(string name, int score, string result)
        {
            using (StreamWriter writer = new StreamWriter(HighScoreFile, true))
            {
                writer.WriteLine($"{name},{score},{result}");
            }
        }
        public void DisplayHighScores()
        {
            if (!File.Exists(HighScoreFile))
            {
                Console.WriteLine("No high scores yet!");
                return;
            }
            var entries = new List<ScoreEntry>();
            using (StreamReader reader = new StreamReader(HighScoreFile))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');

                    if (parts.Length == 3 && int.TryParse(parts[1], out int score))
                    {
                        entries.Add(new ScoreEntry
                        {
                            Name = parts[0],
                            Score = score,
                            Result = parts[2]
                        });
                    }
                }
            }
            var sorted = entries
                .OrderByDescending(e => e.Score)              
                .ThenByDescending(e => e.Result == "WIN")     
                .ThenBy(e => e.Name)                          
                .ToList();

            Console.WriteLine("Name\tScore\tResult");
            foreach (var e in sorted)
                Console.WriteLine($"{e.Name}\t{e.Score}\t{e.Result}");
        }
        private class ScoreEntry
        {
            public string Name { get; set; }
            public int Score { get; set; }
            public string Result { get; set; }
        }
    }
}
