using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volleyball_Tracker.Classes;
using System.Windows.Controls;

namespace Volleyball_Tracker.Classes
{
    public class Zone
    {
        public Player CurrentPlayer { get; set; }
        public Border Icon { get; set; }
        public Label JerseyLabel { get; set; }
    }
}
