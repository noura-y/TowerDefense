using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TowerDefense.Services;

public class ScoreStore
{
    private readonly string _filename;

    public ScoreStore() : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RoyaumeStellaire", "scores.txt"))
    {
    }

    public ScoreStore(string filename)
    {
        _filename = Path.GetFullPath(filename);
    }

    public List<int> Load()
    {
        List<int> scores = new();
        if (!File.Exists(_filename)) return scores;

        foreach (string line in File.ReadAllLines(_filename))
        {
            if (int.TryParse(line, out int score) && score >= 0)
                scores.Add(score);
        }

        return scores.OrderByDescending(s => s).Take(5).ToList();
    }

    public void Save(int score)
    {
        List<int> scores = Load();
        scores.Add(score);
        scores = scores.OrderByDescending(s => s).Take(5).ToList();
        Directory.CreateDirectory(Path.GetDirectoryName(_filename)!);
        File.WriteAllLines(_filename, scores.Select(s => s.ToString()));
    }
}
