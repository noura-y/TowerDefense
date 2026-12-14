using System;
using Avalonia.Media;
using TowerDefense.Models;

namespace TowerDefense.ViewModels;

public class EnemyViewModel : ViewModelBase
{
    private static readonly IBrush MinionColor = new SolidColorBrush(Avalonia.Media.Color.Parse("#AC4767"));
    private static readonly IBrush ScoutColor = new SolidColorBrush(Avalonia.Media.Color.Parse("#D89B3C"));
    private static readonly IBrush ColossusColor = new SolidColorBrush(Avalonia.Media.Color.Parse("#5F467A"));
    private static readonly IBrush IceColor = new SolidColorBrush(Avalonia.Media.Color.Parse("#BCEBFF"));
    private double _previousHealth;
    private double _sparkTime;

    public Enemy Enemy { get; }
    public EnemyViewModel(Enemy enemy)
    {
        Enemy = enemy;
        _previousHealth = enemy.MaxHealth;
    }
    public double X => Enemy.X * TileViewModel.Size + 12;
    public double Y => Enemy.Y * TileViewModel.Size + 12;
    public IBrush Color => Enemy.Name switch
    {
        "Normal" => MinionColor,
        "Fast" => ScoutColor,
        "Tank" => ColossusColor,
        _ => Brushes.Gray
    };
    public IBrush Outline => Enemy.IsSlowed ? IceColor : Brushes.DarkSlateGray;
    public double HealthWidth => 24 * Enemy.Health / Enemy.MaxHealth;
    public bool ShowSpark => _sparkTime > 0;

    public void Refresh(double deltaTime)
    {
        _sparkTime = Math.Max(0, _sparkTime - deltaTime);
        if (Enemy.Health < _previousHealth) _sparkTime = 0.18;
        _previousHealth = Enemy.Health;
        OnPropertyChanged(nameof(X));
        OnPropertyChanged(nameof(Y));
        OnPropertyChanged(nameof(Outline));
        OnPropertyChanged(nameof(HealthWidth));
        OnPropertyChanged(nameof(ShowSpark));
    }
}
