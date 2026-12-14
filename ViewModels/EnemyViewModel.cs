using Avalonia.Media;
using TowerDefense.Models;

namespace TowerDefense.ViewModels;

public class EnemyViewModel : ViewModelBase
{
    public Enemy Enemy { get; }

    public EnemyViewModel(Enemy enemy)
    {
        Enemy = enemy;
    }

    public double X => Enemy.X * TileViewModel.Size + 12;
    public double Y => Enemy.Y * TileViewModel.Size + 12;

    public IBrush Color => Enemy.Name switch
    {
        "Normal" => Brushes.Red,
        "Fast" => Brushes.Gold,
        "Tank" => Brushes.DarkViolet,
        _ => Brushes.Gray
    };

    public void Refresh()
    {
        OnPropertyChanged(nameof(X));
        OnPropertyChanged(nameof(Y));
    }
}