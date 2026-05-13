using Minesweeper.Data;
using Minesweeper.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Linq;

namespace Minesweeper
{
    public partial class MainWindow : Window
    {
        private GameBoard _board;
        private DispatcherTimer _timer;
        private int _seconds;
        private int _openedCells;

        private int _boardSize = 10;
        private int _mines = 15;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LevelBox.SelectedIndex = 1;
            SetupTimer();
            StartNewGame();
        }

        private void ApplyLevel()
        {
            if (LevelBox.SelectedItem is not ComboBoxItem item)
                return; 

            string level = item.Content.ToString();

            switch (level)
            {
                case "Easy":
                    _boardSize = 8;
                    _mines = 10;
                    break;

                case "Medium":
                    _boardSize = 12;
                    _mines = 20;
                    break;

                case "Hard":
                    _boardSize = 16;
                    _mines = 40;
                    break;
            }
        }

        private void SetupTimer()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += (s, e) =>
            {
                _seconds++;
                if (TimeText != null)
                    TimeText.Text = _seconds.ToString();
            };
        }

        private void StartNewGame()
        {
            if (MinesText == null || TimeText == null || BoardGrid == null)
                return;

            ApplyLevel();

            _board = new GameBoard(_boardSize, _mines);

            _board.CellRevealed += OnCellRevealed;
            _board.MineExploded += OnMineExploded;
            _board.GameWon += OnGameWon;

            MinesText.Text = _mines.ToString();
            _seconds = 0;
            _openedCells = 0;
            TimeText.Text = "0";

            _timer?.Stop();
            _timer?.Start();

            DrawBoard();
        }

        private void DrawBoard()
        {
            BoardGrid.Children.Clear();
            BoardGrid.Rows = _boardSize;
            BoardGrid.Columns = _boardSize;

            for (int r = 0; r < _boardSize; r++)
            {
                for (int c = 0; c < _boardSize; c++)
                {
                    var btn = new Button
                    {
                        Tag = (r, c),
                        Style = (Style)FindResource("CellButton")
                    };

                    btn.Click += Cell_LeftClick;
                    btn.MouseRightButtonUp += Cell_RightClick;

                    BoardGrid.Children.Add(btn);
                }
            }
        }

        private void UpdateBoard()
        {
            int index = 0;

            for (int r = 0; r < _boardSize; r++)
            {
                for (int c = 0; c < _boardSize; c++)
                {
                    var btn = (Button)BoardGrid.Children[index++];
                    var cell = _board.Cells[r, c];

                    if (!cell.IsRevealed)
                    {
                        btn.Background = cell.IsFlagged ? Brushes.Gold : (Brush)FindResource("SurfaceDark");
                        btn.Content = cell.IsFlagged ? "🚩" : "";
                        continue;
                    }

                    if (cell.HasMine)
                    {
                        btn.Background = (Brush)FindResource("Danger");
                        btn.Content = "💣";
                        continue;
                    }

                    btn.Background = Brushes.White;

                    if (cell.AdjacentMines > 0)
                    {
                        btn.Content = cell.AdjacentMines.ToString();
                        btn.Foreground = GetColor(cell.AdjacentMines);
                    }
                    else
                    {
                        btn.Content = "";
                    }
                }
            }
        }

        private void LevelBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;         
            if (MinesText == null) return; 

            StartNewGame();
        }

        private Brush GetColor(int n) =>
            n switch
            {
                1 => Brushes.Blue,
                2 => Brushes.Green,
                3 => Brushes.Red,
                4 => Brushes.DarkBlue,
                5 => Brushes.DarkRed,
                6 => Brushes.Teal,
                7 => Brushes.Black,
                8 => Brushes.Gray,
                _ => Brushes.Black
            };

        private void OnCellRevealed(Cell cell)
        {
            _openedCells++;
            UpdateBoard();
        }

        private void OnMineExploded(Cell cell)
        {
            _timer?.Stop();
            UpdateBoard();

            //_ = SaveScoreAsync();

            MessageBox.Show($"You hit a mine!");
        }

        private async void OnGameWon()
        {
            _timer?.Stop();
            UpdateBoard();

            await SaveScoreAsync();

            MessageBox.Show($"Victory!");
        }

        private async Task SaveScoreAsync()
        {
            using var db = new ScoresContext();

            var score = new ScoreRecord
            {
                PlayerName = "Player",
                Time = _seconds,
                OpenedCells = _openedCells,
                BoardSize = _boardSize,
                Mines = _mines,
                Level = ((ComboBoxItem)LevelBox.SelectedItem).Content.ToString(),
                Date = DateTime.Now
            };

            await db.Scores.AddAsync(score);
            await db.SaveChangesAsync();
        }

        private void Cell_LeftClick(object sender, RoutedEventArgs e)
        {
            if (_board.IsGameOver) return;

            var btn = (Button)sender;
            var (r, c) = ((int, int))btn.Tag;

            _board.RevealCell(r, c);
        }

        private void Cell_RightClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_board.IsGameOver) return;

            var btn = (Button)sender;
            var (r, c) = ((int, int))btn.Tag;

            _board.ToggleFlag(r, c);
            UpdateBoard();
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }

        private async void ShowScores_Click(object sender, RoutedEventArgs e)
        {
            await LoadScoresAsync();
            GamePanel.Visibility = Visibility.Collapsed;
            ScoresPanel.Visibility = Visibility.Visible;
        }

        private void BackToGame_Click(object sender, RoutedEventArgs e)
        {
            ScoresPanel.Visibility = Visibility.Collapsed;
            GamePanel.Visibility = Visibility.Visible;
        }

        private async Task LoadScoresAsync()
        {
            using var db = new ScoresContext();

            var scores = await db.Scores
                .OrderByDescending(s => s.Date)
                .ToListAsync();
            ScoresGrid.ItemsSource = scores;
            

        }
    }
}
