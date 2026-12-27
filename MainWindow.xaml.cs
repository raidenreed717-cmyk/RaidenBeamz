using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using RayzGamez.Models;
using RayzGamez.Services;

namespace RayzGamez;

public partial class MainWindow : Window
{
    private readonly GameLibraryService _libraryService = new();
    private readonly ObservableCollection<GameEntry> _games = [];

    public MainWindow()
    {
        InitializeComponent();
        GamesList.ItemsSource = _games;
        foreach (var game in _libraryService.Load())
            _games.Add(game);
        UpdateCount();
    }

    private void AddGame_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select a game's executable",
            Filter = "Windows executable (*.exe)|*.exe",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog() != true) return;

        if (_games.Any(g => string.Equals(g.ExePath, dialog.FileName, StringComparison.OrdinalIgnoreCase)))
        {
            StatusText.Text = "That game is already in your library.";
            return;
        }

        var game = new GameEntry
        {
            Name = Path.GetFileNameWithoutExtension(dialog.FileName),
            ExePath = dialog.FileName
        };

        _games.Add(game);
        SaveGames();
        GamesList.SelectedItem = game;
        UpdateCount();
        StatusText.Text = $"Added {game.Name}";
    }

    private void PlayGame_Click(object sender, RoutedEventArgs e)
    {
        if (GamesList.SelectedItem is not GameEntry game)
        {
            StatusText.Text = "Select a game first.";
            return;
        }

        if (!File.Exists(game.ExePath))
        {
            MessageBox.Show("The executable could not be found. It may have been moved or uninstalled.",
                "Game file not found", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = game.ExePath,
                WorkingDirectory = Path.GetDirectoryName(game.ExePath)!,
                UseShellExecute = true
            };
            Process.Start(startInfo);
            StatusText.Text = $"Launching {game.Name}...";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Windows couldn't launch this game:\n{ex.Message}", "Launch failed",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RemoveGame_Click(object sender, RoutedEventArgs e)
    {
        if (GamesList.SelectedItem is not GameEntry game) return;
        if (MessageBox.Show($"Remove {game.Name} from Rayz Gamez? The game itself will not be uninstalled.",
            "Remove game", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _games.Remove(game);
        SaveGames();
        UpdateCount();
        StatusText.Text = "Game removed from library.";
    }

    private void GamesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (GamesList.SelectedItem is GameEntry game)
            StatusText.Text = $"Selected: {game.Name}";
    }

    private void SaveGames() => _libraryService.Save(_games);
    private void UpdateCount() => GameCountText.Text = _games.Count.ToString();

    private void ShowInfo(string title, string description)
    {
        DashboardPage.Visibility = Visibility.Collapsed;
        InfoPage.Visibility = Visibility.Visible;
        PageTitle.Text = title;
        PageSubtitle.Text = description;
        InfoTitle.Text = title;
        InfoDescription.Text = description;
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e)
    {
        InfoPage.Visibility = Visibility.Collapsed;
        DashboardPage.Visibility = Visibility.Visible;
        PageTitle.Text = "Dashboard";
        PageSubtitle.Text = "Your games, all in one place.";
    }

    private void Library_Click(object sender, RoutedEventArgs e) => Dashboard_Click(sender, e);
    private void Graphics_Click(object sender, RoutedEventArgs e) =>
        ShowInfo("Graphics", "Manage supported graphics settings and save per-game profiles.");
    private void Performance_Click(object sender, RoutedEventArgs e) =>
        ShowInfo("Performance", "Hardware monitoring and in-game FPS tools are planned for a future update.");
    private void Mods_Click(object sender, RoutedEventArgs e) =>
        ShowInfo("Mods", "Organize compatible mod files and game-specific mod profiles.");
}
