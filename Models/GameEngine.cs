using System;
using System.Collections.Generic;
using System.Linq;
using TowerDefense.Factories;
using TowerDefense.Strategies;

namespace TowerDefense.Models;

public enum GameState { Ready, Running, Won, Lost }

public class GameEngine
{
    private readonly EnemyFactory _factory;
    private readonly TowerFactory _towerFactory;
    private readonly IReadOnlyList<WaveDefinition> _waves;
    private readonly List<Enemy> _enemies = new();
    private readonly List<Tower> _towers = new();
    private int _waveIndex;
    private int _remainingToSpawn;
    private double _spawnDelay;

    public GameMap Map { get; }
    public IReadOnlyList<Enemy> Enemies { get; }
    public IReadOnlyList<Tower> Towers { get; }
    public int BaseHealth { get; private set; } = 20;
    public int Gold { get; private set; } = 150;
    public int Kills { get; private set; }
    public int Score => Kills * 100;
    public double SpellCooldown { get; private set; }
    public bool CanCastSpell => State == GameState.Running &&
        SpellCooldown == 0 && _enemies.Any(e => !e.IsDead);
    public int WaveNumber => _waveIndex + 1;
    public int TotalWaves => _waves.Count;
    public GameState State { get; private set; } = GameState.Ready;

    public GameEngine(GameMap map, EnemyFactory factory, TowerFactory towerFactory,
        IReadOnlyList<WaveDefinition> waves)
    {
        Map = map;
        _factory = factory;
        _towerFactory = towerFactory;
        _waves = new List<WaveDefinition>(waves).AsReadOnly();
        Enemies = _enemies.AsReadOnly();
        Towers = _towers.AsReadOnly();
        if (_waves.Count == 0) throw new ArgumentException("No waves");
        foreach (WaveDefinition wave in _waves)
            if (!_factory.Supports(wave.EnemyType))
                throw new ArgumentException("Unknown enemy type");
    }

    public Tower? TowerAt(MapCell cell) => _towers.FirstOrDefault(t => t.Cell == cell);
    private bool CanEdit => State == GameState.Ready || State == GameState.Running;

    public string Build(MapCell cell, string type, ITargetingStrategy strategy)
    {
        if (!CanEdit) return "Partie terminée.";
        if (!Map.Cells.Contains(cell) || !cell.IsBuildable) return "Case non constructible.";
        if (TowerAt(cell) != null) return "Case déjà occupée.";
        Tower tower = _towerFactory.Create(type, cell);
        if (Gold < tower.Cost) return "Or insuffisant.";
        tower.ChangeStrategy(strategy);
        Gold -= tower.Cost;
        _towers.Add(tower);
        return "Tour construite.";
    }

    public string Upgrade(MapCell cell)
    {
        if (!CanEdit) return "Partie terminée.";
        Tower? tower = TowerAt(cell);
        if (tower == null) return "Aucune tour.";
        if (!tower.CanUpgrade) return "Niveau maximal.";
        if (Gold < tower.UpgradeCost) return "Or insuffisant.";
        Gold -= tower.UpgradeCost;
        tower.Upgrade();
        return "Tour améliorée.";
    }

    public string Sell(MapCell cell)
    {
        if (!CanEdit) return "Partie terminée.";
        Tower? tower = TowerAt(cell);
        if (tower == null) return "Aucune tour.";
        Gold += tower.SellValue;
        _towers.Remove(tower);
        return "Tour revendue.";
    }

    public string SetStrategy(MapCell cell, ITargetingStrategy strategy)
    {
        if (!CanEdit) return "Partie terminée.";
        Tower? tower = TowerAt(cell);
        if (tower == null) return "Aucune tour.";
        tower.ChangeStrategy(strategy);
        return "Ciblage modifié.";
    }

    public void Reset()
    {
        _enemies.Clear();
        _towers.Clear();
        _waveIndex = 0;
        _remainingToSpawn = 0;
        _spawnDelay = 0;
        BaseHealth = 20;
        Gold = 150;
        Kills = 0;
        SpellCooldown = 0;
        State = GameState.Ready;
    }

    public void CastSpell()
    {
        if (!CanCastSpell) return;

        foreach (Enemy enemy in _enemies)
            if (!enemy.IsDead)
                enemy.TakeDamage(40);

        SpellCooldown = 20;
    }

    public void Start()
    {
        if (State != GameState.Ready) return;
        State = GameState.Running;
        _remainingToSpawn = _waves[0].Count;
        _spawnDelay = 0;
    }

    public void Update(double deltaTime)
    {
        if (State != GameState.Running) return;
        if (!double.IsFinite(deltaTime) || deltaTime < 0)
            throw new ArgumentOutOfRangeException(nameof(deltaTime));
        SpellCooldown = Math.Max(0, SpellCooldown - deltaTime);
        WaveDefinition wave = _waves[_waveIndex];
        _spawnDelay -= deltaTime;
        while (_remainingToSpawn > 0 && _spawnDelay <= 0)
        {
            Enemy enemy = _factory.Create(wave.EnemyType);
            enemy.Move(0, Map.Path);
            _enemies.Add(enemy);
            _remainingToSpawn--;
            _spawnDelay += wave.Interval;
        }

        foreach (Tower tower in _towers) tower.Update(deltaTime, Enemies);

        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = _enemies[i];
            if (enemy.IsDead)
            {
                Gold += enemy.Reward;
                Kills++;
                _enemies.RemoveAt(i);
            }
            else if (enemy.Move(deltaTime, Map.Path))
            {
                BaseHealth = Math.Max(0, BaseHealth - enemy.BaseDamage);
                _enemies.RemoveAt(i);
            }
        }

        if (BaseHealth == 0) { State = GameState.Lost; return; }
        if (_remainingToSpawn == 0 && _enemies.Count == 0)
        {
            if (_waveIndex == _waves.Count - 1) State = GameState.Won;
            else
            {
                _waveIndex++;
                _remainingToSpawn = _waves[_waveIndex].Count;
                _spawnDelay = 2;
            }
        }
    }
}
