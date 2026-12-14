using System;
using System.IO;
using System.Linq;
using System.Collections.ObjectModel;
using TowerDefense.Models;

namespace TowerDefense.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public GameMap Map { get; }

    public ObservableCollection<TileViewModel> Tiles { get; }

    public double BoardWidth => Map.Columns * TileViewModel.Size;
    public double BoardHeight => Map.Rows * TileViewModel.Size;

    public MainWindowViewModel()
    {
        string filename = Path.Combine(
            AppContext.BaseDirectory, "Data", "map.txt");

        Map = new GameMap(filename);

        Tiles = new ObservableCollection<TileViewModel>(
            Map.Cells.Select(cell => new TileViewModel(cell)));
    }
}