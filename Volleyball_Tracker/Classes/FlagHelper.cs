using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Volleyball_Tracker.Classes
{
    public static class FlagHelper
    {
        public static string CountryCodeToFlagEmoji(string countryCode)
        {
            if (string.IsNullOrEmpty(countryCode) || countryCode.Length != 2)
                return string.Empty;

            // Convert to uppercase to ensure consistency
            countryCode = countryCode.ToUpper();

            // Calculate the Unicode code points for the regional indicator symbols
            int offset = 0x1F1E6 - 'A';
            int firstChar = countryCode[0] + offset;
            int secondChar = countryCode[1] + offset;

            // Convert code points to a string
            return char.ConvertFromUtf32(firstChar) + char.ConvertFromUtf32(secondChar);
        }
    }
}
