using Avalonia.Media;
using TowerDefense.Models;

namespace TowerDefense.ViewModels;

public class TileViewModel
{
    public const int Size = 48;

    public MapCell Cell { get; }

    public TileViewModel(MapCell cell)
    {
        Cell = cell;
    }

    public double X => Cell.Column * Size;
    public double Y => Cell.Row * Size;

    public IBrush Background => Cell.Symbol switch
    {
        'S' => Brushes.SteelBlue,
        'B' => Brushes.IndianRed,
        'P' => Brushes.Tan,
        _ => Brushes.ForestGreen
    };

    public string Label => Cell.Symbol switch
    {
        'S' => "x(t)",
        'B' => "y(t)",
        _ => ""
    };
}