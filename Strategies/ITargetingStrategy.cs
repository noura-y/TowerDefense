using System.Collections.Generic;
using System.Linq;
using TowerDefense.Models;

namespace TowerDefense.Strategies;

public interface ITargetingStrategy
{
    string Name { get; }
    Enemy? Select(Tower tower, IEnumerable<Enemy> enemies);
}

public class NearestStrategy : ITargetingStrategy
{
    public string Name => "Plus proche";
    public Enemy? Select(Tower tower, IEnumerable<Enemy> enemies)
    {
        return enemies.OrderBy(e => tower.DistanceTo(e)).FirstOrDefault();
    }
}

public class WeakestStrategy : ITargetingStrategy
{
    public string Name => "Plus faible";
    public Enemy? Select(Tower tower, IEnumerable<Enemy> enemies)
    {
        return enemies.OrderBy(e => e.Health).FirstOrDefault();
    }
}

public class FirstStrategy : ITargetingStrategy
{
    public string Name => "Plus avancé";
    public Enemy? Select(Tower tower, IEnumerable<Enemy> enemies)
    {
        return enemies.OrderByDescending(e => e.Progress).FirstOrDefault();
    }
}
