using System;
using Avalonia;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using TowerDefense.Models;

namespace TowerDefense.ViewModels;

public class TileViewModel : ViewModelBase
{
    public const int Size = 48;
    private readonly GameEngine _engine;
    private bool _selected;
    private static readonly IBrush Royal = new SolidColorBrush(Color.Parse("#AC4779"));
    private static readonly IBrush Stellar = new SolidColorBrush(Color.Parse("#7354A6"));
    private static readonly IBrush Frost = new SolidColorBrush(Color.Parse("#3981A5"));
    private static readonly IBrush Spawn = new SolidColorBrush(Color.Parse("#567E9F"));
    private static readonly IBrush Base = new SolidColorBrush(Color.Parse("#BD6287"));
    private static readonly IBrush Path = new SolidColorBrush(Color.Parse("#E8D4BD"));
    private static readonly IBrush Meadow = new SolidColorBrush(Color.Parse("#AAC6AD"));
    private static readonly IBrush Border = new SolidColorBrush(Color.Parse("#788B82"));
    private static readonly IBrush Selected = new SolidColorBrush(Color.Parse("#F3C46B"));
    private static readonly IBrush Ink = new SolidColorBrush(Color.Parse("#30243D"));

    public MapCell Cell { get; }
    public RelayCommand SelectCommand { get; }
    private Tower? CurrentTower => _engine.TowerAt(Cell);
    public double X => Cell.Column * Size;
    public double Y => Cell.Row * Size;

    public IBrush Background => CurrentTower switch
    {
        RoyalTower => Royal,
        StellarTower => Stellar,
        FrostTower => Frost,
        Tower => Brushes.SlateBlue,
        _ => Cell.Symbol switch
        {
            'S' => Spawn,
            'B' => Base,
            'P' => Path,
            _ => Meadow
        }
    };
    public IBrush Outline => _selected ? Selected : Border;
    public Thickness OutlineWidth => new Thickness(_selected ? 3 : 1);
    public IBrush Foreground => CurrentTower != null || Cell.Symbol == 'S' || Cell.Symbol == 'B'
        ? Brushes.White : Ink;
    public string Label => CurrentTower is Tower tower ? $"{tower.Symbol}{tower.Level}" : Cell.Symbol switch
    {
        'S' => "x(t)",
        'B' => "y(t)",
        _ => ""
    };
    public TileViewModel(MapCell cell, GameEngine engine, Action<MapCell> select)
    {
        Cell = cell;
        _engine = engine;
        SelectCommand = new RelayCommand(() => select(Cell));
    }
    public void Refresh(bool selected)
    {
        _selected = selected;
        OnPropertyChanged(nameof(Background));
        OnPropertyChanged(nameof(Outline));
        OnPropertyChanged(nameof(OutlineWidth));
        OnPropertyChanged(nameof(Foreground));
        OnPropertyChanged(nameof(Label));
    }
}
