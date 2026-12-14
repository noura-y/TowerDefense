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
using TowerDefense.Strategies;
using TowerDefense.Services;

namespace TowerDefense.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _clock = new();
    private readonly Dictionary<Enemy, EnemyViewModel> _enemyViews = new();
    private readonly TowerFactory _towerFactory = new();
    private readonly Dictionary<string, ITargetingStrategy> _strategies = new();
    private readonly ScoreStore _scoreStore = new();
    private string _bestScores = "Aucun score enregistré.";
    private MapCell? _selectedCell;
    private string _selectedType = "";
    private string _selectedStrategy = "";
    private string _message = "Choisis une case de prairie pour construire.";

    public GameMap Map { get; }
    public GameEngine Engine { get; }
    public ObservableCollection<TileViewModel> Tiles { get; }
    public ObservableCollection<EnemyViewModel> Enemies { get; } = new();
    public IReadOnlyList<string> TowerTypes => _towerFactory.Names;
    public IReadOnlyList<string> StrategyNames { get; }
    public RelayCommand StartCommand { get; }
    public RelayCommand BuildCommand { get; }
    public RelayCommand UpgradeCommand { get; }
    public RelayCommand SellCommand { get; }
    public RelayCommand StrategyCommand { get; }
    public RelayCommand ResetCommand { get; }
    public RelayCommand SpellCommand { get; }
    public string BestScores
    {
        get => _bestScores;
        private set => SetProperty(ref _bestScores, value);
    }
    public string SpellInfo => Engine.SpellCooldown > 0
        ? $"Recharge : {Math.Ceiling(Engine.SpellCooldown)} s"
        : "Pluie d'étoiles : 40 dégâts sur chaque ennemi.";
    public double BoardWidth => Map.Columns * TileViewModel.Size;
    public double BoardHeight => Map.Rows * TileViewModel.Size;

    public string SelectedType
    {
        get => _selectedType;
        set
        {
            if (value != null && SetProperty(ref _selectedType, value))
                OnPropertyChanged(nameof(BuildInfo));
        }
    }
    public string SelectedStrategy
    {
        get => _selectedStrategy;
        set { if (value != null) SetProperty(ref _selectedStrategy, value); }
    }
    public string Message { get => _message; private set => SetProperty(ref _message, value); }
    public string Status => $"Base : {Engine.BaseHealth} PV | Or : {Engine.Gold} | " +
        $"Vague : {Engine.WaveNumber}/{Engine.TotalWaves} | Score : {Engine.Score} | {StateLabel}";
    private string StateLabel => Engine.State switch
    {
        GameState.Ready => "Préparation",
        GameState.Running => "En cours",
        GameState.Won => "Victoire",
        _ => "Défaite"
    };
    public string BuildInfo => _selectedCell == null || string.IsNullOrEmpty(SelectedType)
        ? "Sélectionne une case." : $"Prix : {_towerFactory.Create(SelectedType, _selectedCell).Cost} or";
    public string SelectedInfo
    {
        get
        {
            if (_selectedCell == null) return "Aucune case sélectionnée.";
            Tower? tower = Engine.TowerAt(_selectedCell);
            if (tower == null) return _selectedCell.IsBuildable ? "Terrain libre" : "Terrain non constructible";
            string upgrade = tower.CanUpgrade ? $"Améliorer : {tower.UpgradeCost} or" : "Niveau maximal";
            return $"{tower.Name} | Niveau {tower.Level}\n" +
                $"Dégâts : {tower.Damage:0.#} | Portée : {tower.Range:0.#}\n" +
                $"Ciblage : {tower.Strategy.Name}\n{upgrade}\nRevente : {tower.SellValue} or";
        }
    }

    public MainWindowViewModel()
    {
        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
        Map = new GameMap(Path.Combine(dataFolder, "map.txt"));
        EnemyFactory factory = new();
        factory.Register("Normal", () => new NormalEnemy());
        factory.Register("Fast", () => new FastEnemy());
        factory.Register("Tank", () => new TankEnemy());
        _towerFactory.Register("Tour Royale", cell => new RoyalTower(cell));
        _towerFactory.Register("Magie Stellaire", cell => new StellarTower(cell));
        _towerFactory.Register("Givre Enchanté", cell => new FrostTower(cell));
        foreach (ITargetingStrategy strategy in new ITargetingStrategy[]
            { new FirstStrategy(), new NearestStrategy(), new WeakestStrategy() })
            _strategies.Add(strategy.Name, strategy);
        StrategyNames = _strategies.Keys.ToList().AsReadOnly();
        _selectedType = TowerTypes[0];
        _selectedStrategy = StrategyNames[0];
        var waves = WaveDefinition.Load(Path.Combine(dataFolder, "waves.txt"));
        Engine = new GameEngine(Map, factory, _towerFactory, waves);
        Tiles = new ObservableCollection<TileViewModel>(Map.Cells.Select(c => new TileViewModel(c, Engine, SelectCell)));
        StartCommand = new RelayCommand(Start, () => Engine.State == GameState.Ready);
        BuildCommand = new RelayCommand(() => Act(c => Engine.Build(c, SelectedType, _strategies[SelectedStrategy])));
        UpgradeCommand = new RelayCommand(() => Act(Engine.Upgrade));
        SellCommand = new RelayCommand(() => Act(Engine.Sell));
        StrategyCommand = new RelayCommand(() => Act(c => Engine.SetStrategy(c, _strategies[SelectedStrategy])));
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.0 / 60) };
        ResetCommand = new RelayCommand(Reset);
        SpellCommand = new RelayCommand(CastSpell, () => Engine.CanCastSpell);
        _timer.Tick += (_, _) => Tick();
        LoadBestScores();
    }

    private void SelectCell(MapCell cell)
    {
        _selectedCell = cell;
        Tower? tower = Engine.TowerAt(cell);
        if (tower != null) SelectedStrategy = tower.Strategy.Name;
        Message = "Case sélectionnée.";
        RefreshSelection();
    }

    private void Act(Func<MapCell, string> action)
    {
        if (_selectedCell == null) { Message = "Sélectionne une case."; return; }
        Message = action(_selectedCell);
        RefreshSelection();
        OnPropertyChanged(nameof(Status));
    }

    private void RefreshSelection()
    {
        foreach (TileViewModel tile in Tiles) tile.Refresh(tile.Cell == _selectedCell);
        OnPropertyChanged(nameof(SelectedInfo));
        OnPropertyChanged(nameof(BuildInfo));
    }

    private void LoadBestScores()
    {
        try
        {
            var scores = _scoreStore.Load();
            BestScores = scores.Count == 0 ? "Aucun score enregistré." : string.Join("  |  ", scores);
        }
        catch (IOException)
        {
            BestScores = "Impossible de lire les scores.";
        }
        catch (UnauthorizedAccessException)
        {
            BestScores = "Accès aux scores refusé.";
        }
    }

    private void SaveScore()
    {
        try
        {
            _scoreStore.Save(Engine.Score);
            LoadBestScores();
        }
        catch (IOException)
        {
            Message += " Score non sauvegardé.";
        }
        catch (UnauthorizedAccessException)
        {
            Message += " Score non sauvegardé : accès refusé.";
        }
    }

    private void Reset()
    {
        _timer.Stop();
        _clock.Reset();
        Engine.Reset();
        Enemies.Clear();
        _enemyViews.Clear();
        _selectedCell = null;
        SelectedType = TowerTypes[0];
        SelectedStrategy = StrategyNames[0];
        Message = "Nouvelle partie. Choisis une case pour construire.";
        RefreshSelection();
        RefreshStatus();
    }

    private void CastSpell()
    {
        if (!Engine.CanCastSpell) return;
        Engine.CastSpell();
        Message = "Pluie d'étoiles lancée !";
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        OnPropertyChanged(nameof(Status));
        OnPropertyChanged(nameof(SpellInfo));
        StartCommand.NotifyCanExecuteChanged();
        SpellCommand.NotifyCanExecuteChanged();
    }

    private void Start()
    {
        Engine.Start();
        RefreshStatus();
        _clock.Restart();
        _timer.Start();
    }

    private void Tick()
    {
        double deltaTime = Math.Min(_clock.Elapsed.TotalSeconds, 0.1);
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
            _enemyViews[enemy].Refresh(deltaTime);
        }
        RefreshStatus();
        if (Engine.State != GameState.Running)
        {
            _timer.Stop();

            Message = Engine.State == GameState.Won
                ? "Victoire !"
                : "Défaite !";

            SaveScore();

            Enemies.Clear();
            _enemyViews.Clear();
        }
    }
}
