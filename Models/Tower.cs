using System;
using System.Collections.Generic;
using System.Linq;
using TowerDefense.Strategies;

namespace TowerDefense.Models;

public abstract class Tower
{
    public MapCell Cell { get; }
    public abstract string Name { get; }
    public abstract string Symbol { get; }
    public abstract int Cost { get; }
    protected abstract double BaseDamage { get; }
    public abstract double Range { get; }
    protected abstract double Cooldown { get; }
    public int Level { get; private set; } = 1;
    public int UpgradeCost => Cost * Level / 2;
    public bool CanUpgrade => Level < 3;
    public double Damage => BaseDamage * (1 + 0.5 * (Level - 1));
    public int SellValue => (Cost + _upgradeInvestment) * 70 / 100;
    public ITargetingStrategy Strategy { get; private set; } = new FirstStrategy();

    private int _upgradeInvestment;
    private double _remainingCooldown;

    protected Tower(MapCell cell) { Cell = cell; }

    public void ChangeStrategy(ITargetingStrategy strategy) { Strategy = strategy; }

    internal void Upgrade()
    {
        if (!CanUpgrade) return;
        _upgradeInvestment += UpgradeCost;
        Level++;
    }

    public double DistanceTo(Enemy enemy)
    {
        double dx = enemy.X - Cell.Column;
        double dy = enemy.Y - Cell.Row;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    public void Update(double deltaTime, IReadOnlyList<Enemy> enemies)
    {
        _remainingCooldown = Math.Max(0, _remainingCooldown - deltaTime);
        if (_remainingCooldown > 0) return;
        var candidates = enemies.Where(e => !e.IsDead && DistanceTo(e) <= Range);
        Enemy? target = Strategy.Select(this, candidates);
        if (target == null) return;
        Attack(target, enemies);
        _remainingCooldown = Cooldown;
    }

    protected abstract void Attack(Enemy target, IReadOnlyList<Enemy> enemies);
}

public class RoyalTower : Tower
{
    public RoyalTower(MapCell cell) : base(cell) { }
    public override string Name => "Tour Royale";
    public override string Symbol => "R";
    public override int Cost => 50;
    protected override double BaseDamage => 22;
    public override double Range => 2.5;
    protected override double Cooldown => 0.65;

    protected override void Attack(Enemy target, IReadOnlyList<Enemy> enemies)
    {
        target.TakeDamage(Damage);
    }
}

public class StellarTower : Tower
{
    public StellarTower(MapCell cell) : base(cell) { }
    public override string Name => "Magie Stellaire";
    public override string Symbol => "S";
    public override int Cost => 80;
    protected override double BaseDamage => 32;
    public override double Range => 3.2;
    protected override double Cooldown => 1.4;

    protected override void Attack(Enemy target, IReadOnlyList<Enemy> enemies)
    {
        foreach (Enemy enemy in enemies)
        {
            double dx = enemy.X - target.X;
            double dy = enemy.Y - target.Y;
            if (!enemy.IsDead && dx * dx + dy * dy <= 1.2 * 1.2)
                enemy.TakeDamage(Damage);
        }
    }
}

public class FrostTower : Tower
{
    public FrostTower(MapCell cell) : base(cell) { }
    public override string Name => "Givre Enchanté";
    public override string Symbol => "G";
    public override int Cost => 65;
    protected override double BaseDamage => 10;
    public override double Range => 2.5;
    protected override double Cooldown => 0.9;

    protected override void Attack(Enemy target, IReadOnlyList<Enemy> enemies)
    {
        target.TakeDamage(Damage);
        target.Slow(0.5, 1.5);
    }
}
