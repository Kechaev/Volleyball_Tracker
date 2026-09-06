using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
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

            FindLiberos();

            ApplyInitialLiberoSubstitution(team1Zones, ref team1BenchedMiddle, team1LiberoPlayer);
            ApplyInitialLiberoSubstitution(team2Zones, ref team2BenchedMiddle, team2LiberoPlayer);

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
                team1Icons[i].Background = GetPositionBrush(team1Zones[i]);
                if (team1Zones[i] != null)
                {
                    team1Labels[i].Content = team1Zones[i].JerseyNumber;
                    playerToIcon[team1Zones[i]] = team1Icons[i];
                    playerToJerseyLabel[team1Zones[i]] = team1Labels[i];
                }

                team2Icons[i].Background = GetPositionBrush(team2Zones[i]);
                if (team2Zones[i] != null)
                {
                    team2Labels[i].Content = team2Zones[i].JerseyNumber;
                    playerToIcon[team2Zones[i]] = team2Icons[i];
                    playerToJerseyLabel[team2Zones[i]] = team2Labels[i];
                }
            }
        }

        private Player team1BenchedMiddle;
        private Player team2BenchedMiddle;

        private Player team1LiberoPlayer;
        private Player team2LiberoPlayer;

        private void FindLiberos()
        {
            team1LiberoPlayer = team1Players.Find(p => p.Position != null && p.Position.Equals("Libero", StringComparison.OrdinalIgnoreCase));
            team2LiberoPlayer = team2Players.Find(p => p.Position != null && p.Position.Equals("Libero", StringComparison.OrdinalIgnoreCase));
        }

        private void CheckLiberoSubstitution(List<Player> zones, ref Player benchedMiddle, Player liberoPlayer)
        {
            if (liberoPlayer == null) return;

            if (benchedMiddle == null && zones[5] != null &&
                zones[5].Position != null && zones[5].Position.Equals("Middle", StringComparison.OrdinalIgnoreCase))
            {
                benchedMiddle = zones[5];
                zones[5] = liberoPlayer;
            }
            else if (benchedMiddle != null && zones[3] == liberoPlayer)
            {
                zones[3] = benchedMiddle;
                benchedMiddle = null;
            }
        }

        private void CheckLiberoEntryOnLoseServe(List<Player> zones, ref Player benchedMiddle, Player liberoPlayer)
        {
            if (liberoPlayer == null || benchedMiddle != null) return; // already benched

            if (zones[0] != null && zones[0].Position != null &&
                zones[0].Position.Equals("Middle", StringComparison.OrdinalIgnoreCase))
            {
                benchedMiddle = zones[0];
                zones[0] = liberoPlayer;
            }
        }

        private void CheckLiberoExitOnRotate(List<Player> zones, ref Player benchedMiddle, Player liberoPlayer)
        {
            if (benchedMiddle != null && zones[3] == liberoPlayer)
            {
                zones[3] = benchedMiddle;
                benchedMiddle = null;
            }
        }

        private void ApplyInitialLiberoSubstitution(List<Player> zones, ref Player benchedMiddle, Player liberoPlayer)
        {
            if (liberoPlayer == null) return;

            int[] backRowIndices = { 0, 4, 5 };

            foreach (int i in backRowIndices)
            {
                if (zones[i] != null && zones[i].Position != null &&
                    zones[i].Position.Equals("Middle", StringComparison.OrdinalIgnoreCase))
                {
                    benchedMiddle = zones[i];
                    zones[i] = liberoPlayer;
                    return; 
                }
            }
        }

        private void ResetZonesForNewSet()
        {
            team1Zones = new List<Player>(new Player[6]);
            team2Zones = new List<Player>(new Player[6]);

            for (int i = 0; i < 6 && i < team1Players.Count; i++)
                team1Zones[i] = team1Players[i];

            for (int i = 0; i < 6 && i < team2Players.Count; i++)
                team2Zones[i] = team2Players[i];

            team1BenchedMiddle = null;
            team2BenchedMiddle = null;

            ApplyInitialLiberoSubstitution(team1Zones, ref team1BenchedMiddle, team1LiberoPlayer);
            ApplyInitialLiberoSubstitution(team2Zones, ref team2BenchedMiddle, team2LiberoPlayer);

            RefreshIconDisplay();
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

        private void PreRotateTeam(List<Player> zones, ref Player benchedMiddle, Player liberoPlayer)
        {
            // Bench middle in place for rotations
            if (benchedMiddle != null)
            {
                int liberoIndex = zones.IndexOf(liberoPlayer);
                if (liberoIndex >= 0) zones[liberoIndex] = benchedMiddle;
                benchedMiddle = null;
            }

            RotateTeam(zones);

            ApplyInitialLiberoSubstitution(zones, ref benchedMiddle, liberoPlayer);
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
            bool setNotYetStarted = (team1Score == 0 && team2Score == 0);

            SwapServeButton.Visibility = setNotYetStarted ? Visibility.Visible : Visibility.Hidden;
            RotateTeam1.Visibility = setNotYetStarted ? Visibility.Visible : Visibility.Hidden;
            RotateTeam2.Visibility = setNotYetStarted ? Visibility.Visible : Visibility.Hidden;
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
            public bool SideOutOccurred;
            public List<Player> Team1ZonesSnapshot;
            public List<Player> Team2ZonesSnapshot;
            public Player Team1BenchedMiddleSnapshot;
            public Player Team2BenchedMiddleSnapshot;
        }

        private Stack<PointRecord> scoreHistory = new Stack<PointRecord>();

        private void Team1AddPoint_Click(object sender, RoutedEventArgs e)
        {
            var record = new PointRecord { ScoringTeam = 1, PreviousServingTeam = servingTeam };

            if (servingTeam != 1)
            {
                // Side-out: Team 2 just lost their serve, Team 1 gains it and rotates
                record.SideOutOccurred = true;
                record.Team1ZonesSnapshot = new List<Player>(team1Zones);
                record.Team2ZonesSnapshot = new List<Player>(team2Zones);
                record.Team1BenchedMiddleSnapshot = team1BenchedMiddle;
                record.Team2BenchedMiddleSnapshot = team2BenchedMiddle;

                CheckLiberoEntryOnLoseServe(team2Zones, ref team2BenchedMiddle, team2LiberoPlayer);

                RotateTeam(team1Zones);
                CheckLiberoExitOnRotate(team1Zones, ref team1BenchedMiddle, team1LiberoPlayer);

                servingTeam = 1;
                RefreshIconDisplay();
                UpdateBallVisibility();
            }

            team1Score++;
            scoreHistory.Push(record);
            T1ScoreText.Text = team1Score.ToString();

            UpdateSwapServeButtonAvailability();
            CheckForSetWin();

            currentSetLog.Add(new PointLogEntry { ScoringTeam = 1, Team1Score = team1Score, Team2Score = team2Score });
        }

        private void Team2AddPoint_Click(object sender, RoutedEventArgs e)
        {
            var record = new PointRecord { ScoringTeam = 2, PreviousServingTeam = servingTeam };

            if (servingTeam != 2)
            {
                record.SideOutOccurred = true;
                record.Team1ZonesSnapshot = new List<Player>(team1Zones);
                record.Team2ZonesSnapshot = new List<Player>(team2Zones);
                record.Team1BenchedMiddleSnapshot = team1BenchedMiddle;
                record.Team2BenchedMiddleSnapshot = team2BenchedMiddle;

                CheckLiberoEntryOnLoseServe(team1Zones, ref team1BenchedMiddle, team1LiberoPlayer);

                RotateTeam(team2Zones);
                CheckLiberoExitOnRotate(team2Zones, ref team2BenchedMiddle, team2LiberoPlayer);

                servingTeam = 2;
                RefreshIconDisplay();
                UpdateBallVisibility();
            }

            team2Score++;
            scoreHistory.Push(record);
            T2ScoreText.Text = team2Score.ToString();

            UpdateSwapServeButtonAvailability();
            CheckForSetWin();

            currentSetLog.Add(new PointLogEntry { ScoringTeam = 2, Team1Score = team1Score, Team2Score = team2Score });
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

            if (record.SideOutOccurred)
            {
                team1Zones = record.Team1ZonesSnapshot;
                team2Zones = record.Team2ZonesSnapshot;
                team1BenchedMiddle = record.Team1BenchedMiddleSnapshot;
                team2BenchedMiddle = record.Team2BenchedMiddleSnapshot;
                RefreshIconDisplay();
            }

            UpdateBallVisibility();
            UpdateSwapServeButtonAvailability();

            if (currentSetLog.Count > 0)
                currentSetLog.RemoveAt(currentSetLog.Count - 1);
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
                finalSetScores.Add($"{team1Score}-{team2Score}");
                completedSetLogs.Add(currentSetLog);
                currentSetLog = new List<PointLogEntry>();
                StartNewSet();
                CheckForMatchWin();
                return;
            }
            else if (team2ReachedTarget)
            {
                team2Sets++;
                T2SetsText.Text = $"Sets: {team2Sets}";
                finalSetScores.Add($"{team1Score}-{team2Score}");
                completedSetLogs.Add(currentSetLog);
                currentSetLog = new List<PointLogEntry>();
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
            else if (team1Score == team2Score)
            {
                Team1Status.Text = "";
                Team2Status.Text = "";
            }
        }

        private void CheckForMatchWin()
        {
            bool isWon = false;
            
            if (team1Sets == SetsNeededToWin)
            {
                MessageBox.Show("Team 1 wins the match!", "Match Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                isWon = true;
            }
            else if (team2Sets == SetsNeededToWin)
            {
                MessageBox.Show("Team 2 wins the match!", "Match Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                isWon = true;
            }

            if (isWon)
            {
                var dialog = new SaveFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt|CSV files (*.csv)|*.csv",
                    FileName = $"VolleyballMatch_{DateTime.Now:yyyy-MM-dd_HHmm}.txt"
                };

                if (dialog.ShowDialog() == true)
                {
                    try
                    {
                        ExportMatchLog(dialog.FileName);
                        MessageBox.Show("Match saved.", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to save match: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ExportMatchLog(string filePath)
        {
            var sb = new StringBuilder();

            sb.AppendLine($"Team A: Team 1");  
            sb.AppendLine($"Team A: Team 2");

            for (int i = 0; i < completedSetLogs.Count; i++)
            {
                sb.AppendLine($"Set {i + 1}:");
                sb.AppendLine("A | B | Score");

                foreach (var point in completedSetLogs[i])
                {
                    string a = point.ScoringTeam == 1 ? "x" : " ";
                    string b = point.ScoringTeam == 2 ? "x" : " ";
                    sb.AppendLine($"{a} | {b} | {point.Team1Score}-{point.Team2Score}");
                }
            }

            sb.AppendLine("Final Score:");
            sb.AppendLine($"Team 1 {team1Sets}:{team2Sets} Team 2");
            sb.AppendLine(string.Join(" ", finalSetScores));

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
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

            ResetZonesForNewSet();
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

        private MatchFormat matchFormat = MatchFormat.BestOfFive;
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

        private static readonly Dictionary<string, Color> positionColors = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase)
        {
            { "Outside",  Color.FromRgb(0x6E, 0x8B, 0x5E) }, 
            { "Middle",   Color.FromRgb(0xA6, 0x5A, 0x5A) }, 
            { "Opposite", Color.FromRgb(0xC4, 0x8A, 0x4E) }, 
            { "Setter",   Color.FromRgb(0xD2, 0xB4, 0x50) }, 
            { "Libero",   Color.FromRgb(0x5C, 0x82, 0xA6) },
        };

        private Brush GetPositionBrush(Player player)
        {
            if (player != null && player.Position != null && positionColors.TryGetValue(player.Position, out var color))
                return new SolidColorBrush(color);
            return Brushes.White; // fallback
        }

        private void RotateTeam1_Click(object sender, RoutedEventArgs e)
        {
            if (team1Score != 0 || team2Score != 0) return;

            PreRotateTeam(team1Zones, ref team1BenchedMiddle, team1LiberoPlayer);
            RefreshIconDisplay();
        }

        private void RotateTeam2_Click(object sender, RoutedEventArgs e)
        {
            if (team1Score != 0 || team2Score != 0) return;

            PreRotateTeam(team2Zones, ref team2BenchedMiddle, team2LiberoPlayer);
            RefreshIconDisplay();
        }

        // Substitution state
        private Player pendingSubPlayer;
        private Button pendingSubButton;
        private Dictionary<Player, Button> playerToRosterButton = new Dictionary<Player, Button>();

        private void RosterButton_Loaded(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            if (button.DataContext is Player player)
            {
                playerToRosterButton[player] = button;
                UpdateOneRosterIndicator(player, button);
            }
        }

        private void UpdateOneRosterIndicator(Player player, Button button)
        {
            bool onCourt = team1Zones.Contains(player) || team2Zones.Contains(player);
            button.BorderBrush = onCourt ? new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x50)) : Brushes.Transparent;
            button.BorderThickness = onCourt ? new Thickness(3) : new Thickness(0);
        }

        private void UpdateRosterCourtIndicators()
        {
            foreach (var kvp in playerToRosterButton)
                UpdateOneRosterIndicator(kvp.Key, kvp.Value);
        }

        private void SubButtonTeam1_Click(object sender, RoutedEventArgs e)
        {
            var subButton = (Button)sender;
            var player = subButton.DataContext as Player;
            if (player == null) return;

            if (pendingSubPlayer == null)
            {
                pendingSubPlayer = player;
                pendingSubButton = subButton;
                subButton.Background = new SolidColorBrush(Color.FromRgb(0xFF, 0xA5, 0x00));
                subButton.Foreground = Brushes.Black;
                subButton.Content = "CANCEL";
                return;
            }

            // Cancel
            if (pendingSubPlayer == player)
            {
                ResetPendingSub();
                return;
            }

            bool pendingIsTeam1 = team1Players.Contains(pendingSubPlayer);
            bool clickedIsTeam1 = team1Players.Contains(player);

            if (pendingIsTeam1 != clickedIsTeam1)
            {
                MessageBox.Show("Substitutions must be between two players on the same team.",
                    "Invalid Substitution", MessageBoxButton.OK, MessageBoxImage.Warning);
                ResetPendingSub();
                return;
            }

            var zones = pendingIsTeam1 ? team1Zones : team2Zones;
            int idxA = zones.IndexOf(pendingSubPlayer);
            int idxB = zones.IndexOf(player);

            if (idxA == -1 && idxB == -1)
            {
                MessageBox.Show("At least one of the two selected players must currently be on court.",
                    "Invalid Substitution", MessageBoxButton.OK, MessageBoxImage.Warning);
                ResetPendingSub();
                return;
            }

            if (idxA >= 0) zones[idxA] = player;
            if (idxB >= 0) zones[idxB] = pendingSubPlayer;

            RefreshIconDisplay();
            ResetPendingSub();
        }

        private void SubButtonTeam2_Click(object sender, RoutedEventArgs e)
        {
            var subButton = (Button)sender;
            var player = subButton.DataContext as Player;
            if (player == null) return;

            if (pendingSubPlayer == null)
            {
                pendingSubPlayer = player;
                pendingSubButton = subButton;
                subButton.Background = new SolidColorBrush(Color.FromRgb(0xFF, 0xA5, 0x00));
                subButton.Foreground = Brushes.Black;
                subButton.Content = "CANCEL";
                return;
            }

            // Cancel
            if (pendingSubPlayer == player)
            {
                ResetPendingSub();
                return;
            }

            bool pendingIsTeam2 = team2Players.Contains(pendingSubPlayer);
            bool clickedIsTeam2 = team2Players.Contains(player);

            if (pendingIsTeam2 != clickedIsTeam2)
            {
                MessageBox.Show("Substitutions must be between two players on the same team.",
                    "Invalid Substitution", MessageBoxButton.OK, MessageBoxImage.Warning);
                ResetPendingSub();
                return;
            }

            var zones = pendingIsTeam2 ? team2Zones : team1Zones;
            int idxA = zones.IndexOf(pendingSubPlayer);
            int idxB = zones.IndexOf(player);

            if (idxA == -1 && idxB == -1)
            {
                MessageBox.Show("At least one of the two selected players must currently be on court.",
                    "Invalid Substitution", MessageBoxButton.OK, MessageBoxImage.Warning);
                ResetPendingSub();
                return;
            }

            if (idxA >= 0) zones[idxA] = player;
            if (idxB >= 0) zones[idxB] = pendingSubPlayer;

            RefreshIconDisplay();
            ResetPendingSub();
        }

        private void ResetPendingSub()
        {
            if (pendingSubButton != null)
            {
                pendingSubButton.ClearValue(Button.BackgroundProperty);
                pendingSubButton.ClearValue(Button.ForegroundProperty);
                pendingSubButton.Content = "SUB";
            }
            pendingSubPlayer = null;
            pendingSubButton = null;
        }

        // Logging points
        private class PointLogEntry
        {
            public int ScoringTeam;  
            public int Team1Score;
            public int Team2Score;
        }

        private List<PointLogEntry> currentSetLog = new List<PointLogEntry>();
        private List<List<PointLogEntry>> completedSetLogs = new List<List<PointLogEntry>>();

        // Final score per set (25-20)
        private List<string> finalSetScores = new List<string>();
    }
}