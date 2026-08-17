using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Volleyball_Tracker.Classes;

namespace Volleyball_Tracker
{
    public partial class MainWindow : Window
    {
        private List<Player> team1Players;
        private List<Player> team2Players;

        private Dictionary<Player, Border> playerToIcon;
        private Dictionary<Player, Label> playerToJerseyLabel;

        private Player selectedPlayer;

        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
            WireButtonsToIcons();
        }

        private void LoadPlayers()
        {
            string team1CsvPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Players.csv");
            team1Players = CSVPlayerLoader.LoadPlayers(team1CsvPath);
            Team1RosterControl.ItemsSource = team1Players;

            // Team 2 has no CSV yet
            team2Players = new List<Player>();
            Team2RosterControl.ItemsSource = team2Players;
        }

        private void WireButtonsToIcons()
        {
            var team1Icons = new[] { T1Icon1, T1Icon2, T1Icon3, T1Icon4, T1Icon5, T1Icon6 };
            var team1Labels = new[] { T1Icon1Label, T1Icon2Label, T1Icon3Label, T1Icon4Label, T1Icon5Label, T1Icon6Label };

            var team2Icons = new[] { T2Icon1, T2Icon2, T2Icon3, T2Icon4, T2Icon5, T2Icon6 };
            var team2Labels = new[] { T2Icon1Label, T2Icon2Label, T2Icon3Label, T2Icon4Label, T2Icon5Label, T2Icon6Label };

            playerToIcon = new Dictionary<Player, Border>();
            playerToJerseyLabel = new Dictionary<Player, Label>();

            for (int i = 0; i < team1Icons.Length && i < team1Players.Count; i++)
            {
                playerToIcon[team1Players[i]] = team1Icons[i];
                playerToJerseyLabel[team1Players[i]] = team1Labels[i];
                team1Labels[i].Content = team1Players[i].JerseyNumber;
            }

            for (int i = 0; i < team2Icons.Length && i < team2Players.Count; i++)
            {
                playerToIcon[team2Players[i]] = team2Icons[i];
                playerToJerseyLabel[team2Players[i]] = team2Labels[i];
                team2Labels[i].Content = team2Players[i].JerseyNumber;
            }
        }

        private void PlayerButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var player = button.DataContext as Player;
            if (player == null) return;

            if (selectedPlayer != null && playerToIcon.TryGetValue(selectedPlayer, out var previousIcon))
            {
                StopPulse(previousIcon, 0);
            }

            selectedPlayer = player;

            if (playerToIcon.TryGetValue(player, out var icon))
            {
                StartPulse(icon);
            }

            DetailPlayerName.Content = player.FullName;
            DetailNationality.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(player.FlagImagePath, UriKind.Absolute));
            DetailDateOfBirth.Content = player.DateOfBirthString;
            DetailAge.Content = $"({player.age})";
            DetailClub.Content = player.Club;
            DetailJerseyNumber.Content = "№" + player.JerseyNumber.ToString();
            DetailPosition.Content = "Position: " + player.Position;
            DetailHeight.Content = player.HeightCM + " cm (" + player.getHeightInFeetAndInches() + ")";
            DetailWeight.Content = player.WeightKG + " kg";
            DetailHand.Content = "Dominant Hand: " + (player.IsRightHanded ? "Right" : "Left");
            DetailServe.Content = "Serve: " + player.ServeType;
        }

        private void PlayerButton_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var button = (Button)sender;
            var player = button.DataContext as Player;
            if (player == null || player == selectedPlayer) return;

            if (playerToIcon.TryGetValue(player, out var icon))
            {
                StartPulse(icon);
            }
        }

        private void PlayerButton_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var button = (Button)sender;
            var player = button.DataContext as Player;
            if (player == null || player == selectedPlayer) return;

            if (playerToIcon.TryGetValue(player, out var icon))
            {
                StopPulse(icon, 0);
            }
        }

        private void FaceImage_ImageFailed(object sender, ExceptionRoutedEventArgs e)
        {
            var image = (Image)sender;
            image.Visibility = Visibility.Collapsed;

            if (image.Parent is Grid grid)
            {
                foreach (var child in grid.Children)
                {
                    if (child is TextBlock fallback)
                    {
                        fallback.Visibility = Visibility.Visible;
                    }
                }
            }
        }

        private void StartPulse(Border icon)
        {
            var brush = (SolidColorBrush)icon.BorderBrush;
            var pulse = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(1),
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };
            brush.BeginAnimation(Brush.OpacityProperty, pulse);
        }

        private void StopPulse(Border icon, double finalOpacity)
        {
            var brush = (SolidColorBrush)icon.BorderBrush;
            brush.BeginAnimation(Brush.OpacityProperty, null);
            brush.Opacity = finalOpacity;
        }

        // Score Logic

        private int team1Score = 0;
        private int team2Score = 0;
        private int team1Sets = 0;
        private int team2Sets = 0;
        private Stack<int> scoreHistory = new Stack<int>();

        private void Team1AddPoint_Click(object sender, RoutedEventArgs e)
        {
            team1Score++;
            scoreHistory.Push(1);
            T1ScoreText.Text = team1Score.ToString();
            CheckForSetWin();
        }

        private void Team2AddPoint_Click(object sender, RoutedEventArgs e)
        {
            team2Score++;
            scoreHistory.Push(2);
            T2ScoreText.Text = team2Score.ToString();
            CheckForSetWin();
        }

        private void UndoLastPoint_Click(object sender, RoutedEventArgs e)
        {
            if (scoreHistory.Count == 0) return;

            int lastScoringTeam = scoreHistory.Pop();

            if (lastScoringTeam == 1)
            {
                team1Score--;
                T1ScoreText.Text = team1Score.ToString();
            }
            else
            {
                team2Score--;
                T2ScoreText.Text = team2Score.ToString();
            }
        }

        private void CheckForSetWin()
        {
            int target = CurrentSetTarget;

            bool team1ReachedTarget = pointCapEnabled
                ? team1Score >= Math.Min(target, PointCap) && (team1Score - team2Score >= 2 || team1Score == PointCap)
                : team1Score >= target && (team1Score - team2Score) >= 2;

            bool team2ReachedTarget = pointCapEnabled
                ? team2Score >= Math.Min(target, PointCap) && (team2Score - team1Score >= 2 || team2Score == PointCap)
                : team2Score >= target && (team2Score - team1Score) >= 2;

            if (team1ReachedTarget)
            {
                team1Sets++;
                T1SetsText.Text = $"Sets: {team1Sets}";
                StartNewSet();
                CheckForMatchWin();
            }
            else if (team2ReachedTarget)
            {
                team2Sets++;
                T2SetsText.Text = $"Sets: {team2Sets}";
                StartNewSet();
                CheckForMatchWin();
            }
        }

        private void CheckForMatchWin()
        {
            if (team1Sets == SetsNeededToWin)
            {
                MessageBox.Show("Team 1 wins the match!", "Match Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else if (team2Sets == SetsNeededToWin)
            {
                MessageBox.Show("Team 2 wins the match!", "Match Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void StartNewSet()
        {
            team1Score = 0;
            team2Score = 0;
            T1ScoreText.Text = "0";
            T2ScoreText.Text = "0";
            scoreHistory.Clear();
        }

        private void ResetPoints_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
            "Reset the entire match? This will clear both teams' scores and sets.",
            "Confirm Reset",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            team1Score = 0;
            team2Score = 0;
            team1Sets = 0;
            team2Sets = 0;
            scoreHistory.Clear();

            T1ScoreText.Text = "0";
            T2ScoreText.Text = "0";
            T1SetsText.Text = "Sets: 0";
            T2SetsText.Text = "Sets: 0";
        }

        public enum MatchFormat { BestOfThree, BestOfFive }

        private MatchFormat matchFormat = MatchFormat.BestOfThree;
        private bool decidingSetTo15 = true;
        private bool pointCapEnabled = false;
        private const int PointCap = 30;

        private int SetsNeededToWin => matchFormat == MatchFormat.BestOfThree ? 2 : 3;
        private int TotalPossibleSets => matchFormat == MatchFormat.BestOfThree ? 3 : 5;

        private bool IsDecidingSet => (team1Sets + team2Sets + 1) == TotalPossibleSets;

        private int CurrentSetTarget => IsDecidingSet && decidingSetTo15 ? 15 : 25;

        private void BestOf3_Click(object sender, RoutedEventArgs e)
        {
            matchFormat = MatchFormat.BestOfThree;
            BestOf3MenuItem.IsChecked = true;
            BestOf5MenuItem.IsChecked = false;
        }

        private void BestOf5_Click(object sender, RoutedEventArgs e)
        {
            matchFormat = MatchFormat.BestOfFive;
            BestOf5MenuItem.IsChecked = true;
            BestOf3MenuItem.IsChecked = false;
        }

        private void DecidingSetToggle_Click(object sender, RoutedEventArgs e)
        {
            decidingSetTo15 = DecidingSetTo15MenuItem.IsChecked;
        }

        private void PointCapToggle_Click(object sender, RoutedEventArgs e)
        {
            pointCapEnabled = RallyPointCapMenuItem.IsChecked;
        }
    }
}