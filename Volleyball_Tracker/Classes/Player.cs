using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Volleyball_Tracker.Classes
{
    public class Player
    {
        private string firstName;
        private string lastName;
        private string nationality; // Stored as the Country Code (CC)
        private string club;
        private DateTime DateOfBirth;
        private string position;
        private int jerseyNumber;
        private int heightCM;
        private float weightKG;
        private bool isRightHanded;
        private string serveType;
        private string avatarFilePath;

        public Player(string firstName, string lastName, string nationality, string club, string position, int jerseyNumber, int heightCM, float weightKG, DateTime DateOfBirth, bool isRightHanded, string serveType, string avatarFilePath)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.nationality = nationality;
            this.club = club;
            this.position = position;
            this.jerseyNumber = jerseyNumber;
            this.heightCM = heightCM;
            this.weightKG = weightKG;
            this.DateOfBirth = DateOfBirth;
            this.isRightHanded = isRightHanded;
            this.serveType = serveType;
            this.avatarFilePath = avatarFilePath;
        }

        public string FirstName { get => firstName; set => firstName = value; }
        public string LastName { get => lastName; set => lastName = value; }
        public string Nationality { get => nationality; set => nationality = value; }
        public string Club { get => club; set => club = value; }
        public string Position { get => position; set => position = value; }
        public int JerseyNumber { get => jerseyNumber; set => jerseyNumber = value; }
        public int HeightCM { get => heightCM; set => heightCM = value; }

        public string getHeightInFeetAndInches()
        {
            int totalInches = (int)(heightCM / 2.54);
            int feet = totalInches / 12;
            int inches = totalInches % 12;
            return $"{feet}' {inches}\"";
        }

        public float WeightKG { get => weightKG; set => weightKG = value; }
        public bool IsRightHanded { get => isRightHanded; set => isRightHanded = value; }
        public string ServeType { get => serveType; set => serveType = value; }
        public string AvatarFilePath { get => avatarFilePath; set => avatarFilePath = value; }
        public string FullName => $"{FirstName} {LastName}";
        public string FlagImagePath => $"pack://application:,,,/Files/Flags/{Nationality.ToLower()}.png";
        public int age
        {
            get
            {
                var today = DateTime.Today;
                int age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
        public string DateOfBirthString
        {
            get
            {
                return $"{DateOfBirth:dd/MM/yyyy}";
            }
        }
        public string FaceShotPath => $"pack://application:,,,/Files/faceshot/{avatarFilePath}";
        public bool HasFaceShot => AvatarFilePath.EndsWith("/");
        public Visibility ImageVisibility => HasFaceShot ? Visibility.Collapsed : Visibility.Visible;
        public Visibility NameVisibility => HasFaceShot ? Visibility.Visible : Visibility.Collapsed;
    }
}
