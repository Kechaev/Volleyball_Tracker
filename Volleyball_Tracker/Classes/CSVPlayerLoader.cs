using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Volleyball_Tracker.Classes
{
    public static class CSVPlayerLoader
    {
        public static List<Player> LoadPlayers(string filePath)
        {
            var players = new List<Player>();
            var lines = File.ReadAllLines(filePath);


            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var fields = line.Split(',').Select(f => f.Trim()).ToArray();

                players.Add(new Player
                {
                    FirstName = fields[0],
                    LastName = fields[1],
                    Nationality = fields[2],
                    Club = fields[3],
                    Position = fields[4],
                    JerseyNumber = int.Parse(fields[5]),
                    HeightCM = int.Parse(fields[6]),
                    WeightKG = float.Parse(fields[7]),
                    IsRightHanded = bool.Parse(fields[8]),
                    ServeType = fields[9],
                    AvatarFilePath = fields[10]
                });
            }

            return players;
        }
    }
}
