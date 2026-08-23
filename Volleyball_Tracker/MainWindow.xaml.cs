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

        private List<Player> team1Zones;
        private List<Player> team2Zones;

        private Dictionary<Player, Border> playerToIcon;
        private Dictionary<Player, Label> playerToJerseyLabel;

        private Player selectedPlayer;

        private int servingTeam = 1; // Team 1 serves first by default

        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
            InitializeZones();
        }

        private void LoadPlayers()
        {
            string team1CsvPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Team1Players.csv");
            team1Players = CSVPlayerLoader.LoadPlayers(team1CsvPath);
            Team1RosterControl.ItemsSource = team1Players;

            // Team 2 has no CSV yet
            string team2CsvPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Team2Players.csv");
            team2Players = CSVPlayerLoader.LoadPlayers(team2CsvPath);
            Team2RosterControl.ItemsSource = team2Players;
        }

        private void InitializeZones()
        {
            team1Zones = new List<Player>(new Player[6]);
            team2Zones = new List<Player>(new Player[6]);

            for (int i = 0; i < 6 && i < team1Players.Count; i++)
                team1Zones[i] = team1Players[i];

            for (int i = 0; i < 6 && i < team2Players.Count; i++)
                team2Zones[i] = team2Players[i];

            RefreshIconDisplay();
            UpdateBallVisibility();
            UpdateSwapServeButtonAvailability();
        }

        private void RefreshIconDisplay()
        {
            var team1Icons = new[] { T1Icon1, T1Icon2, T1Icon3, T1Icon4, T1Icon5, T1Icon6 };
            var team1Labels = new[] { T1Icon1Label, T1Icon2Label, T1Icon3Label, T1Icon4Label, T1Icon5Label, T1Icon6Label };

            var team2Icons = new[] { T2Icon1, T2Icon2, T2Icon3, T2Icon4, T2Icon5, T2Icon6 };
            var team2Labels = new[] { T2Icon1Label, T2Icon2Label, T2Icon3Label, T2Icon4Label, T2Icon5Label, T2Icon6Label };

            playerToIcon = new Dictionary<Player, Border>();
            playerToJerseyLabel = new Dictionary<Player, Label>();

            for (int i = 0; i < 6; i++)
            {
                if (team1Zones[i] != null)
                {
                    team1Labels[i].Content = team1Zones[i].JerseyNumber;
                    playerToIcon[team1Zones[i]] = team1Icons[i];
                    playerToJerseyLabel[team1Zones[i]] = team1Labels[i];
                }

                if (team2Zones[i] != null)
                {
                    team2Labels[i].Content = team2Zones[i].JerseyNumber;
                    playerToIcon[team2Zones[i]] = team2Icons[i];
                    playerToJerseyLabel[team2Zones[i]] = team2Labels[i];
                }
            }
        }

        private void RotateTeam(List<Player> zones)
        {
            var last = zones[0];
            for (int i = 0; i < 5; i++)
            {
                zones[i] = zones[i + 1];
            }
            zones[5] = last;
        }

        private void UpdateBallVisibility()
        {
            BallTopHalf.Visibility = servingTeam == 1 ? Visibility.Visible : Visibility.Hidden;
            BallBottomHalf.Visibility = servingTeam == 2 ? Visibility.Visible : Visibility.Hidden;
            UpdateServeIndicator();
        }

        private void UpdateServeIndicator()
        {
            ServeIndicatorLeft.Visibility = servingTeam == 1 ? Visibility.Visible : Visibility.Collapsed;
            ServeIndicatorRight.Visibility = servingTeam == 2 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void UpdateSwapServeButtonAvailability()
        {
            // Only allow changing who serves before any point has been played this set
            SwapServeButton.Visibility = (team1Score == 0 && team2Score == 0) ? Visibility.Visible : Visibility.Hidden;
        }

        private void SwapServeButton_Click(object sender, RoutedEventArgs e)
        {
            if (team1Score != 0 || team2Score != 0) return; 

            servingTeam = servingTeam == 1 ? 2 : 1;
            UpdateBallVisibility();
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

        private class PointRecord
        {
            public int ScoringTeam;
            public int PreviousServingTeam;
            public List<Player> RotationSnapshot;
            public bool SnapshotIsTeam1;
        }

        private Stack<PointRecord> scoreHistory = new Stack<PointRecord>();

        private void Team1AddPoint_Click(object sender, RoutedEventArgs e)
        {
            var record = new PointRecord { ScoringTeam = 1, PreviousServingTeam = servingTeam };

            if (servingTeam != 1)
            {
                record.RotationSnapshot = new List<Player>(team1Zones);
                record.SnapshotIsTeam1 = true;

                RotateTeam(team1Zones);
                servingTeam = 1;
                RefreshIconDisplay();
                UpdateBallVisibility();
            }

            team1Score++;
            scoreHistory.Push(record);
            T1ScoreText.Text = team1Score.ToString();

            UpdateSwapServeButtonAvailability();
            CheckForSetWin();
        }

        private void Team2AddPoint_Click(object sender, RoutedEventArgs e)
        {
            var record = new PointRecord { ScoringTeam = 2, PreviousServingTeam = servingTeam };

            if (servingTeam != 2)
            {
                record.RotationSnapshot = new List<Player>(team2Zones);
                record.SnapshotIsTeam1 = false;

                RotateTeam(team2Zones);
                servingTeam = 2;
                RefreshIconDisplay();
                UpdateBallVisibility();
            }

            team2Score++;
            scoreHistory.Push(record);
            T2ScoreText.Text = team2Score.ToString();

            UpdateSwapServeButtonAvailability();
            CheckForSetWin();
        }

        private void UndoLastPoint_Click(object sender, RoutedEventArgs e)
        {
            if (scoreHistory.Count == 0) return;

            var record = scoreHistory.Pop();

            if (record.ScoringTeam == 1)
            {
                team1Score--;
                T1ScoreText.Text = team1Score.ToString();
            }
            else
            {
                team2Score--;
                T2ScoreText.Text = team2Score.ToString();
            }

            servingTeam = record.PreviousServingTeam;

            if (record.RotationSnapshot != null)
            {
                if (record.SnapshotIsTeam1)
                    team1Zones = record.RotationSnapshot;
                else
                    team2Zones = record.RotationSnapshot;

                RefreshIconDisplay();
            }

            UpdateBallVisibility();
            UpdateSwapServeButtonAvailability();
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
                return;
            }
            else if (team2ReachedTarget)
            {
                team2Sets++;
                T2SetsText.Text = $"Sets: {team2Sets}";
                StartNewSet();
                CheckForMatchWin();
                return;
            }

            bool team1OnSetPoint = pointCapEnabled ? team1Score == PointCap - 1 || 
            (team1Score >= CurrentSetTarget - 1 && team1Score - team2Score >= 1) : 
            team1Score >= CurrentSetTarget - 1 && team1Score - team2Score >= 1;

            bool team2OnSetPoint = pointCapEnabled ? team2Score == PointCap - 1 ||
            (team2Score >= CurrentSetTarget - 1 && team2Score - team1Score >= 1) :
            team2Score >= CurrentSetTarget - 1 && team2Score - team1Score >= 1;

            bool team1OnMatchPoint = team1Sets == SetsNeededToWin - 1 && team1OnSetPoint;

            bool team2OnMatchPoint = team2Sets == SetsNeededToWin - 1 && team2OnSetPoint;

            if (team1OnMatchPoint)
            {
                Team1Status.Text = "Match Point";
            }
            else if (team2OnMatchPoint)
            {
                Team2Status.Text = "Match Point";
            }
            else if (team1OnSetPoint)
            {
                Team1Status.Text = "Set Point";
            }
            else if (team2OnSetPoint)
            {
                Team2Status.Text = "Set Point";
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
            Team1Status.Text = "";
            Team2Status.Text = "";
            scoreHistory.Clear();

            UpdateSwapServeButtonAvailability();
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

            UpdateSwapServeButtonAvailability();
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