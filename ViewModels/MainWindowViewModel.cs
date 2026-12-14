using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using TowerDefense.Models;
using TowerDefense.Factories;

namespace TowerDefense.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _clock = new();

    private readonly Dictionary<Enemy, EnemyViewModel>
        _enemyViews = new();

    public GameMap Map { get; }
    public GameEngine Engine { get; }

    public ObservableCollection<TileViewModel> Tiles { get; }

    public ObservableCollection<EnemyViewModel> Enemies { get; }
        = new();

    public RelayCommand StartCommand { get; }

    public double BoardWidth => Map.Columns * TileViewModel.Size;
    public double BoardHeight => Map.Rows * TileViewModel.Size;

    public string Status =>
        $"Base : {Engine.BaseHealth} PV | " +
        $"Vague : {Engine.WaveNumber}/{Engine.TotalWaves} | " +
        Engine.State;

    public MainWindowViewModel()
    {
        string dataFolder = Path.Combine(
            AppContext.BaseDirectory, "Data");

        Map = new GameMap(Path.Combine(dataFolder, "map.txt"));

        Tiles = new ObservableCollection<TileViewModel>(
            Map.Cells.Select(cell => new TileViewModel(cell)));

        EnemyFactory factory = new();

        factory.Register("Normal", () => new NormalEnemy());
        factory.Register("Fast", () => new FastEnemy());
        factory.Register("Tank", () => new TankEnemy());

        var waves = WaveDefinition.Load(
            Path.Combine(dataFolder, "waves.txt"));

        Engine = new GameEngine(Map, factory, waves);

        StartCommand = new RelayCommand(
            Start, () => Engine.State == GameState.Ready);

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1.0 / 60)
        };

        _timer.Tick += (_, _) => Tick();
    }

    private void Start()
    {
        Engine.Start();

        StartCommand.NotifyCanExecuteChanged();

        _clock.Restart();
        _timer.Start();
    }

    private void Tick()
    {
        double deltaTime = Math.Min(
            _clock.Elapsed.TotalSeconds, 0.1);

        _clock.Restart();

        Engine.Update(deltaTime);

        foreach (Enemy enemy in _enemyViews.Keys.ToList())
        {
            if (!Engine.Enemies.Contains(enemy))
            {
                Enemies.Remove(_enemyViews[enemy]);
                _enemyViews.Remove(enemy);
            }
        }

        foreach (Enemy enemy in Engine.Enemies)
        {
            if (!_enemyViews.ContainsKey(enemy))
            {
                EnemyViewModel view = new(enemy);

                _enemyViews.Add(enemy, view);
                Enemies.Add(view);
            }

            _enemyViews[enemy].Refresh();
        }

        OnPropertyChanged(nameof(Status));

        if (Engine.State != GameState.Running)
            _timer.Stop();
    }
}