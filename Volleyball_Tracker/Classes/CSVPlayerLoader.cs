using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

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

                players.Add(new Player(
                    fields[0],
                    fields[1],
                    fields[2],
                    fields[3],
                    fields[4],
                    int.Parse(fields[5]),
                    int.Parse(fields[6]),
                    float.Parse(fields[7]),
                    DateTime.ParseExact(fields[8], "dd/MM/yyyy", CultureInfo.InvariantCulture),
                    bool.Parse(fields[9]),
                    fields[10],
                    fields[11]));
            }

            return players;
        }
    }
}
