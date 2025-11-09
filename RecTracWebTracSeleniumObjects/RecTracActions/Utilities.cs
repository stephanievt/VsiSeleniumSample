using System;
using System.Linq;
using System.Text;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public static class Utilities
    {
        public static string RandomString(int length)
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string GetCurrentYearString() => DateTime.Now.Year.ToString();

        public static bool TryParseDouble(string input, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(input))
                return false;
            const string Numbers = "0123456789.";
            var numberBuilder = new StringBuilder();
            foreach (char c in input)
            {
                if (Numbers.IndexOf(c) > -1)
                    numberBuilder.Append(c);
            }
            return double.TryParse(numberBuilder.ToString(), out value);
        }
    }
}
