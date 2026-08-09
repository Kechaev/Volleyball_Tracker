
using System;
using System.IO;using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Volleyball_Tracker.Classes;

namespace Volleyball_Tracker
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Player> team1Players;
        private Dictionary<Button, Border> buttonToIcon;
        private Dictionary<Button, Label> buttonToJerseyNumber;
        private Button selectedButton;

        public MainWindow()
        {
            InitializeComponent();
            WireButtonsToIcons();
            LoadPlayers();
        }

        private void LoadPlayers()
        {
            string csvPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Players.csv");
            team1Players = CSVPlayerLoader.LoadPlayers(csvPath);

            var buttons = new[] { T1Player1, T1Player2, T1Player3, T1Player4, T1Player5, T1Player6, T1PlayerL };

            for (int i = 0; i < buttons.Length && i < team1Players.Count; i++)
            {
                var player = team1Players[i];

                buttons[i].Content = player.FullName;
                buttons[i].Tag = player;

                if (buttonToJerseyNumber.TryGetValue(buttons[i], out var label))
                {
                    label.Content = player.JerseyNumber;
                }
            }
        }

        private void WireButtonsToIcons()
        {
            buttonToIcon = new Dictionary<Button, Border>
            {
                { T1Player1, T1Icon1 },
                { T1Player2, T1Icon2 },
                { T1Player3, T1Icon3 },
                { T1Player4, T1Icon4 },
                { T1Player5, T1Icon5 },
                { T1Player6, T1Icon6 },

                { T2Player1, T2Icon1 },
                { T2Player2, T2Icon2 },
                { T2Player3, T2Icon3 },
                { T2Player4, T2Icon4 },
                { T2Player5, T2Icon5 },
                { T2Player6, T2Icon6 }

                // Libero logic not figured out yet
            };

            buttonToJerseyNumber = new Dictionary<Button, Label>()
            {
                { T1Player1, T1Icon1Label },
                { T1Player2, T1Icon2Label },
                { T1Player3, T1Icon3Label },
                { T1Player4, T1Icon4Label },
                { T1Player5, T1Icon5Label },
                { T1Player6, T1Icon6Label },

                { T2Player1, T2Icon1Label },
                { T2Player2, T2Icon2Label },
                { T2Player3, T2Icon3Label },
                { T2Player4, T2Icon4Label },
                { T2Player5, T2Icon5Label },
                { T2Player6, T2Icon6Label }
            };
        }

        private void PlayerButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;

            if (selectedButton != null && buttonToIcon.TryGetValue(selectedButton, out var previousIcon))
            {
                StopPulse(previousIcon, 0);
            }

            selectedButton = button;

            if (buttonToIcon.TryGetValue(button, out var icon))
            {
                StartPulse(icon);
            }

            var player = button.Tag as Player;
            if (player == null) return;

            DetailPlayerName.Content = player.FullName;
            DetailNationality.Source = new BitmapImage(new Uri(player.FlagImagePath, UriKind.Absolute));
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
            if (button == selectedButton) return;

            if (buttonToIcon.TryGetValue(button, out var icon))
            {
                StartPulse(icon);
            }
        }

        private void PlayerButton_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var button = (Button)sender;
            if (button == selectedButton) return;

            if (buttonToIcon.TryGetValue(button, out var icon))
            {
                StopPulse(icon, 0);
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
    }
}