using System;
using System.Collections.Generic;
using TowerDefense.Models;

namespace TowerDefense.Factories;

public class EnemyFactory
{
    private readonly Dictionary<string, Func<Enemy>> _creators = new();

    public void Register(string name, Func<Enemy> creator)
    {
        _creators.Add(name, creator);
    }

    public bool Supports(string name)
    {
        return _creators.ContainsKey(name);
    }

    public Enemy Create(string name)
    {
        return _creators[name]();
    }
}