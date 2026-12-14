using System;
using System.IO;
using System.Collections.Generic;

namespace TowerDefense.Models;

public class WaveDefinition
{
    public string EnemyType { get; }
    public int Count { get; }
    public double Interval { get; }

    public WaveDefinition(string enemyType, int count, double interval)
    {
        EnemyType = enemyType;
        Count = count;
        Interval = interval;
    }

    public static List<WaveDefinition> Load(string filename)
    {
        List<WaveDefinition> waves = new();

        foreach (string line in File.ReadAllLines(filename))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split(',');

            if (parts.Length != 3)
                throw new FormatException("Invalid wave format");

            int count = int.Parse(parts[1]);
            int interval = int.Parse(parts[2]);

            if (count <= 0 || interval <= 0)
                throw new FormatException("Invalid wave values");

            waves.Add(new WaveDefinition(
                parts[0].Trim(), count, interval / 1000.0));
        }

        if (waves.Count == 0)
            throw new FormatException("No waves defined");

        return waves;
    }
}