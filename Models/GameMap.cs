using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace TowerDefense.Models;

public class MapCell
{
    public int Row { get; }
    public int Column { get; }
    public char Symbol { get; }

    public MapCell(int row, int column, char symbol)
    {
        Row = row;
        Column = column;
        Symbol = symbol;
    }

    public bool IsBuildable => Symbol == '.';
}

public class GameMap
{
    public int Rows { get; }
    public int Columns { get; }
    public IReadOnlyList<MapCell> Cells { get; }
    public IReadOnlyList<MapCell> Path { get; }

    public GameMap(string filename)
    {
        string[] lines = File.ReadAllLines(filename);

        if (lines.Length == 0 || lines[0].Length == 0)
            throw new Exception("Empty map");

        Rows = lines.Length;
        Columns = lines[0].Length;

        List<MapCell> cells = new();

        for (int row = 0; row < Rows; row++)
        {
            if (lines[row].Length != Columns)
                throw new Exception("Invalid map dimensions");

            for (int col = 0; col < Columns; col++)
            {
                char symbol = lines[row][col];

                if (!".PSB".Contains(symbol))
                    throw new Exception("Invalid map symbol");

                cells.Add(new MapCell(row, col, symbol));
            }
        }

        Cells = cells.AsReadOnly();
        Path = BuildPath(cells).AsReadOnly();
    }

    private List<MapCell> BuildPath(List<MapCell> cells)
    {
        MapCell current = cells.Single(c => c.Symbol == 'S');
        MapCell end = cells.Single(c => c.Symbol == 'B');

        List<MapCell> path = new() { current };

        List<MapCell> remaining = cells
            .Where(c => c.Symbol == 'P' || c.Symbol == 'B')
            .ToList();

        while (current != end)
        {
            MapCell next = remaining.Single(c =>
                Math.Abs(c.Row - current.Row) +
                Math.Abs(c.Column - current.Column) == 1);

            path.Add(next);
            remaining.Remove(next);
            current = next;
        }

        if (remaining.Count != 0)
            throw new Exception("Invalid path");

        return path;
    }
}