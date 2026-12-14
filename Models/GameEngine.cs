using System;
using System.Collections.Generic;
using TowerDefense.Factories;

namespace TowerDefense.Models;

public enum GameState
{
    Ready,
    Running,
    Won,
    Lost
}

public class GameEngine
{
    private readonly EnemyFactory _factory;
    private readonly IReadOnlyList<WaveDefinition> _waves;
    private readonly List<Enemy> _enemies = new();

    private int _waveIndex;
    private int _remainingToSpawn;
    private double _spawnDelay;

    public GameMap Map { get; }

    public IReadOnlyList<Enemy> Enemies { get; }

    public int BaseHealth { get; private set; } = 20;

    public int WaveNumber => _waveIndex + 1;
    public int TotalWaves => _waves.Count;

    public GameState State { get; private set; } = GameState.Ready;

    public GameEngine(
        GameMap map,
        EnemyFactory factory,
        IReadOnlyList<WaveDefinition> waves)
    {
        Map = map;
        _factory = factory;
        _waves = new List<WaveDefinition>(waves).AsReadOnly();
        Enemies = _enemies.AsReadOnly();

        foreach (WaveDefinition wave in _waves)
        {
            if (!_factory.Supports(wave.EnemyType))
                throw new ArgumentException("Unknown enemy type");
        }

        if (_waves.Count == 0)
            throw new ArgumentException("No waves");
    }

    public void Start()
    {
        if (State != GameState.Ready)
            return;

        State = GameState.Running;
        _remainingToSpawn = _waves[0].Count;
        _spawnDelay = 0;
    }

    public void Update(double deltaTime)
    {
        if (State != GameState.Running)
            return;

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

        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = _enemies[i];

            if (enemy.IsDead)
            {
                _enemies.RemoveAt(i);
            }
            else if (enemy.Move(deltaTime, Map.Path))
            {
                BaseHealth = Math.Max(
                    0, BaseHealth - enemy.BaseDamage);

                _enemies.RemoveAt(i);
            }
        }

        if (BaseHealth == 0)
        {
            State = GameState.Lost;
            return;
        }

        if (_remainingToSpawn == 0 && _enemies.Count == 0)
        {
            if (_waveIndex == _waves.Count - 1)
            {
                State = GameState.Won;
            }
            else
            {
                _waveIndex++;
                _remainingToSpawn = _waves[_waveIndex].Count;
                _spawnDelay = 2;
            }
        }
    }
}