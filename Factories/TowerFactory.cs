using System;
using System.Collections.Generic;
using System.Linq;
using TowerDefense.Models;

namespace TowerDefense.Factories;

public class TowerFactory
{
    private readonly Dictionary<string, Func<MapCell, Tower>> _creators = new();
    public IReadOnlyList<string> Names => _creators.Keys.ToList().AsReadOnly();

    public void Register(string name, Func<MapCell, Tower> creator)
    {
        _creators.Add(name, creator);
    }

    public Tower Create(string name, MapCell cell)
    {
        return _creators[name](cell);
    }
}
