using System;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class RentalClassInfo
    {

        public RentalClassInfo()
        {
            DefaultEndDate = DateTime.MinValue;
            DefaultBeginDate = DateTime.MinValue;
        }
        public string Code { get; set; }

        public int DefaultRentalDays { get; set; }

        public DateTime DefaultBeginDate { get; set; }

        public DateTime DefaultEndDate { get; set; } 

        public TimeSpan SundayDefaultBeginTime { get; set; }

        public TimeSpan SundayDefaultEndTime { get; set; }

        public TimeSpan MondayDefaultBeginTime { get; set; }

        public TimeSpan MondayDefaultEndTime { get; set; }

        public TimeSpan TuesdayDefaultBeginTime { get; set; }

        public TimeSpan TuesdayDefaultEndTime { get; set; }

        public TimeSpan WednesdayDefaultBeginTime { get; set; }

        public TimeSpan WednesdayDefaultEndTime { get; set; }


        public TimeSpan ThursdayDefaultBeginTime { get; set; }

        public TimeSpan ThursdayDefaultEndTime { get; set; }

        public TimeSpan FridayDefaultBeginTime { get; set; }

        public TimeSpan FridayDefaultEndTime { get; set; }

        public TimeSpan SaturdayDefaultBeginTime { get; set; }

        public TimeSpan SaturdayDefaultEndTime { get; set; }

        public bool AllEndTimesSame { get; private set;  }
        
        public bool AllBeginTimesSame { get; private set; }

        public void SetAllEndTimes(TimeSpan toSet)
        {
            SundayDefaultEndTime = toSet;
            MondayDefaultEndTime = toSet;
            TuesdayDefaultEndTime = toSet;
            WednesdayDefaultEndTime = toSet;
            ThursdayDefaultEndTime = toSet;
            FridayDefaultEndTime = toSet;
            SaturdayDefaultEndTime = toSet;
            AllEndTimesSame = true;
        }

        public void SetAllBeginTimes(TimeSpan toSet)
        {
            SundayDefaultBeginTime = toSet;
            MondayDefaultBeginTime = toSet;
            TuesdayDefaultBeginTime = toSet;
            WednesdayDefaultBeginTime = toSet;
            ThursdayDefaultBeginTime = toSet;
            FridayDefaultBeginTime = toSet;
            SaturdayDefaultBeginTime = toSet;
            AllBeginTimesSame = true;
        }

        
    }
}
