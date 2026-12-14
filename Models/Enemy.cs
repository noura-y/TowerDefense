using System;
using System.Collections.Generic;

namespace TowerDefense.Models;

public abstract class Enemy
{
    public abstract string Name { get; }
    public abstract double Speed { get; }
    public abstract double Resistance { get; }
    public abstract int BaseDamage { get; }
    public abstract int Reward { get; }

    public double Health { get; private set; }
    public double MaxHealth { get; }
    public double X { get; private set; }
    public double Y { get; private set; }
    public double Progress { get; private set; }
    public bool IsDead => Health <= 0;

    private double _slowTime;
    private double _slowFactor = 1;
    public bool IsSlowed => _slowTime > 0;

    protected Enemy(double health)
    {
        Health = health;
        MaxHealth = health;
    }

    public void TakeDamage(double damage)
    {
        Health = Math.Max(0,
            Health - Math.Max(0, damage) * (1 - Resistance));
    }

    public void Slow(double factor, double duration)
    {
        if (duration <= 0 || factor <= 0 || factor > 1)
            throw new ArgumentOutOfRangeException();
        if (!IsSlowed || factor <= _slowFactor)
        {
            _slowFactor = factor;
            _slowTime = Math.Max(_slowTime, duration);
        }
    }

    public bool Move(double deltaTime, IReadOnlyList<MapCell> path)
    {
        double slowedTime = Math.Min(deltaTime, _slowTime);
        double distance = Speed * (slowedTime * _slowFactor + deltaTime - slowedTime);
        _slowTime = Math.Max(0, _slowTime - deltaTime);
        if (_slowTime == 0) _slowFactor = 1;
        Progress = Math.Min(Progress + distance, path.Count - 1);
        int index = (int)Progress;
        int next = Math.Min(index + 1, path.Count - 1);
        double ratio = Progress - index;
        X = path[index].Column + ratio * (path[next].Column - path[index].Column);
        Y = path[index].Row + ratio * (path[next].Row - path[index].Row);
        return Progress >= path.Count - 1;
    }
}

public class NormalEnemy : Enemy
{
    public NormalEnemy() : base(60) { }
    public override string Name => "Normal";
    public override double Speed => 1;
    public override double Resistance => 0;
    public override int BaseDamage => 1;
    public override int Reward => 12;
}

public class FastEnemy : Enemy
{
    public FastEnemy() : base(35) { }
    public override string Name => "Fast";
    public override double Speed => 2;
    public override double Resistance => 0.1;
    public override int BaseDamage => 1;
    public override int Reward => 15;
}

public class TankEnemy : Enemy
{
    public TankEnemy() : base(150) { }
    public override string Name => "Tank";
    public override double Speed => 0.6;
    public override double Resistance => 0.4;
    public override int BaseDamage => 3;
    public override int Reward => 30;
}
