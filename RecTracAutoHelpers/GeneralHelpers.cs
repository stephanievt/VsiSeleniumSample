using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace RecTracAutoHelpers
{
    public static class GeneralHelpers
    {
        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dtDateTime;
        }

        public static string GetEnumDescription(Enum value)
        {
            Type type = value.GetType();
            string name = Enum.GetName(type, value);
            if (name != null)
            {
                FieldInfo field = type.GetField(name);
                if (field != null)
                {
                    DescriptionAttribute attr =
                        Attribute.GetCustomAttribute(field,
                            // ReSharper disable once UsePatternMatching
                            typeof(DescriptionAttribute)) as DescriptionAttribute;
                    if (attr != null)
                    {
                        return attr.Description;
                    }
                }
            }
            return null;
        }
        public static string RandomString(int length)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string GetCurrentYearString() => DateTime.Now.Year.ToString();

        public static string GetDateStringFromDateTime(DateTime dt)
        {
            return $"{dt:MM/dd/yyyy}";
        }

        public static DateTime SetTimeFromText(string hh, string mm, AmPm timeOfDay)
        {
            int hour = Convert.ToInt16(hh);
            int minute = Convert.ToInt16(mm);
            if (timeOfDay == AmPm.pm)
            {
                if (hour < 13)
                {
                    hour = hour + 12;
                }
            }
            DateTime dtWip = DateTime.Today;
            TimeSpan ts = new TimeSpan(hour, minute, 0);
            dtWip = dtWip.Date + ts;
            return dtWip;
        }

        public enum AmPm
        {
            am,
            pm
        }

        public static string ProperCase(string value)
        {
            CultureInfo culture_info = Thread.CurrentThread.CurrentCulture;
            TextInfo text_info = culture_info.TextInfo;
            return text_info.ToTitleCase(value);
        }

        public static bool StringInArray(string stringToEval, string[] array)
        {
            
            foreach (string x in array)
            {
                if (stringToEval.Equals(x))
                {
                    return true;
                }

                
            }

            return false;
        }

        public static void clearFolder(string FolderName)
        {
            DirectoryInfo dir = new DirectoryInfo(FolderName);

            foreach (FileInfo fi in dir.GetFiles())
            {
                fi.Delete();
            }

            foreach (DirectoryInfo di in dir.GetDirectories())
            {
                clearFolder(di.FullName);
                di.Delete();
            }
        }
    }

}
