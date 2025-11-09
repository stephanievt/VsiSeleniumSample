using System;
using System.Collections.Generic;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class ActivityInfo :IComparable<ActivityInfo>, IComparer<ActivityInfo>
    {
        public string ActivityCode { get; set; } = GeneralHelpers.RandomString(10); // default value provided

        public override string ToString()
        {
            // I am using a list here just to make the string manipulation code 
            // easy and clear.
            List<string> toReturn = new List<string>();

            // As more properties are added, add to this list
            toReturn.Add("Activity Code: " + ActivityCode);

            string toReturnString = "";

            foreach (var item in toReturn)
            {
                toReturnString = toReturnString + item + System.Environment.NewLine;
            }

            return toReturnString;

        }

        public double Fee { get; set; }

        public string FeeCartFormat { 
            get
            {
                string wip = this.Fee.ToString("C");
                wip = wip.Replace("$", "$ ");
                return wip;
            }  
        }

        public bool Equals(ActivityInfo target)
        {
            if (ActivityCode != target.ActivityCode)
            {
                return false;
            }

            return true;
        }
        public int CompareTo(ActivityInfo other)
        {
            if (ReferenceEquals(this, other)) return 0;
            if (ReferenceEquals(null, other)) return 1;
            return string.Compare(ActivityCode, other.ActivityCode, StringComparison.Ordinal);
        }


        public int Compare(ActivityInfo x, ActivityInfo y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (ReferenceEquals(null, y)) return 1;
            if (ReferenceEquals(null, x)) return -1;
            return string.Compare(x.ActivityCode, y.ActivityCode, StringComparison.Ordinal);
        }
    }

}