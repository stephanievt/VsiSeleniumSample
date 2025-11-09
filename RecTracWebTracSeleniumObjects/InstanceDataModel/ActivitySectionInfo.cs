using System;
using System.Collections.Generic;
using System.Globalization;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class ActivitySectionInfo : IComparable<ActivitySectionInfo>
    {
        private bool allDays;
        // These values only apply to activities thus are constants here rather than available through a resource.
        private static readonly DateTime defaultBeginTime = DefaultDataValuesConstants.Instance.ActivitySectionStartTime;
        private static readonly DateTime defaultEndTime = DefaultDataValuesConstants.Instance.ActivitySectionEndTime;


        // bear in mind it might make sense down the line to see of this enum should be stand alone instead of inside activity
        public enum SectionStatus
        {
            Active,
            Inactive,
            Pending,
            Cancelled,
            Default,
            Deleted,
            Enrolled
        }

        
        public enum SnapshotFrequencies
        {
            SectionBeginDate,
            FiscalYear,
            Year
        }

        public enum PatronAvailability
        {
            Undefinied,
            Available,
            Unavailable,
            CheckAvailability,
            Full
        }

        public string PatronAvailabilityToString(PatronAvailability value)
        {
            switch (value)
            {
                case PatronAvailability.CheckAvailability:
                    return "Check Availability";
                    
                default:
                    return value.ToString();

            }
        }
        

        public ActivitySectionInfo(ActivityInfo activityInfo)
        {
            ActivityInfo = activityInfo;
            SectionCode = GeneralHelpers.RandomString(10); // default value provided
        }

        public ActivitySectionInfo()
        {
            SectionCode = GeneralHelpers.RandomString(10); // default value provided
            FeeSingle = new FeeInfo();
        }

        public ActivityInfo ActivityInfo { get; set; }

        public Element  AddToCartButton { get; set; }

        public Element ActivityCodeLink { get; set; }

        public ElementVisibility.Color DisplayBackgroundColor { get; set; }

        /// <summary>  This property is set by the test. This can used when creating pre-requisite data for searching. Set this property for the EXPECTED result and then for the actual for compare.</summary>
        /// <value>
        ///   <c>true</c> if [available web trac]; otherwise, <c>false</c>.</value>
        public PatronAvailability AvailableToPatronListView { get; set; }

        public PatronAvailability AvailableToPatronCalendarView { get; set; }

        public string SectionCode { get; set; }

        public string TotalAmount { get; set; }

        public string TotalPaid { get; set; }

        public string TotalDue { get; set; }



        public SectionStatus Status { get; set; } = SectionStatus.Active;

        public string LongDescription { get; set; }

        public string ShortDescription { get; set; }
        public int OverallMaxCount { get; set; }

        public int MinimumCount { get; set; }

        public int MaximumWaitlistCount { get; set; }

        public bool Continuous { get; set; }

        public SnapshotFrequencies SnapshotFrequency { get; set; } = SnapshotFrequencies.SectionBeginDate;

        public string Year { get; set; } = GeneralHelpers.GetCurrentYearString();

        public string Season { get; set; } = DefaultDataValuesConstants.Instance.Season;

        public string Facility { get; } = ConstructFacilityText();

        public DateTime BeginDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(30);

        public FeeInfo FeeSingle { get; set; }


        public DateTime SetBeginTimeByText(string hh, string mm, GeneralHelpers.AmPm timeOfDay)
        {
            BeginTime = GeneralHelpers.SetTimeFromText(hh, mm, timeOfDay);
            return BeginTime;
        }

        public DateTime SetEndTimeByText(string hh, string mm, GeneralHelpers.AmPm timeOfDay)
        {
            EndTime = GeneralHelpers.SetTimeFromText(hh, mm, timeOfDay);
            return EndTime;
        }

        public DateTime BeginTime { get; set; } = defaultBeginTime;
        public DateTime EndTime { get; set; } = defaultEndTime;

        public bool AllDays
        {
            get
            {
                if (Monday && Tuesday && Wednesday && Thursday && Friday && Saturday && Sunday)
                {
                    allDays = true;
                    return allDays;
                }

                allDays = false;
                return false;
            }
            set
            {
                allDays = value;
                if (value)
                {
                    Monday = true;
                    Tuesday = true;
                    Wednesday = true;
                    Thursday = true;
                    Friday = true;
                    Saturday = true;
                    Sunday = true;
                }
            }
        }

        public void SetAllDays(bool value)
        {
            Monday = value;
            Tuesday = value;
            Wednesday = value;
            Thursday = value;
            Friday = value;
            Saturday = value;
            Sunday = value;
        }

        public bool Monday { get; set; } = true;
        public bool Tuesday { get; set; } = true;
        public bool Wednesday { get; set; } = true;
        public bool Thursday { get; set; } = true;
        public bool Friday { get; set; } = true;
        public bool Saturday { get; set; } = true;
        public bool Sunday { get; set; } = true;

        public bool AllowEnrollmentsByDay { get; set; } 

        public override string ToString()
        {
            // I am using a list here just to make the string manipulation code 
            // easy and clear.
            List<string> toReturn = new List<string>();
            toReturn.Add("Section code: " + SectionCode);
            toReturn.Add("Available to patron: " + AvailableToPatronListView);
            toReturn.Add("Status: " + Status);
            toReturn.Add("Long description: " + LongDescription);
            toReturn.Add("Short Description: " + ShortDescription);
            toReturn.Add("Overall Max Count: " + OverallMaxCount);
            toReturn.Add("Minimum Count: " + MinimumCount);
            toReturn.Add("Maximum Waitlist Count" + MaximumWaitlistCount);
            toReturn.Add("Continuous: " + Continuous);
            toReturn.Add("Snapshot Frequency: " + SnapshotFrequency);
            toReturn.Add("Year: " + Year);
            toReturn.Add("Season: " + Season);
            toReturn.Add("Facility: " + Facility);
            toReturn.Add("Begin date: " + BeginDate.ToString(CultureInfo.InvariantCulture));
            toReturn.Add("End date: " + EndDate.ToString(CultureInfo.InvariantCulture));
            toReturn.Add("Begin time: " + BeginTime);
            toReturn.Add("End time: " + EndTime);
            toReturn.Add("All days: " + AllDays);
            toReturn.Add("Monday: " + Monday);
            toReturn.Add("Tuesday: " + Tuesday);
            toReturn.Add("Wednesday: " + Wednesday);
            toReturn.Add("Thursday: " + Thursday);
            toReturn.Add("Friday: " + Friday);
            toReturn.Add("Saturday: " + Saturday);
            toReturn.Add("Sunday: " + Sunday);
            toReturn.Add("Allow Enrollments By Day: " + AllowEnrollmentsByDay);
            string toReturnString = "";

            foreach (var item in toReturn)
            {
                toReturnString = toReturnString + item + Environment.NewLine;
            }

            return toReturnString;

        }

        /// <summary>
        ///   <para>
        ///  This method checks a small set of properties to check for activity section equality:</para>
        ///   <list type="bullet">
        ///     <item>
        ///       <font color="#2a2a2a">Short description.</font>
        ///     </item>
        ///     <item>
        ///       <font color="#2a2a2a">Available to patron.</font>
        ///     </item>
        ///     <item>
        ///       <font color="#2a2a2a">
        ///         <font color="#2a2a2a">Begin time.</font>
        ///       </font>
        ///     </item>
        ///     <item>
        ///       <font color="#2a2a2a">End time.</font>
        ///     </item>
        ///     <item>
        ///       <font color="#2a2a2a">Background color.</font>
        ///     </item>
        ///   </list>
        ///   <para>This method is helpful when comparing an expected activity section with the results in WebTrac searches where only a subset of activity section infromation is available.</para>
        ///   <para>Note that the begin date is not checked. When an activity section is added, it is added with a begin date, but the EqualsWithListViewAvailabilityCheck does not consider this as these recurring events will have a different date.</para>
        /// </summary>
        /// <param name="target">The target.</param>
        /// <returns>
        ///   <c>true</c> if all properties equal, <c>false</c> otherwise.</returns>
        public bool EqualsWithListViewAvailabilityCheck(ActivitySectionInfo target)
        {
            // I removed the check of SectionCode since section code is not readily or consistently detreminant in WebTrac calendar search
            if (ShortDescription != target.ShortDescription)
            {
                return false;
            }

            if (AvailableToPatronListView != target.AvailableToPatronListView)
            {
                return false;
            }

            if (BeginTime.ToShortTimeString() != target.BeginTime.ToShortTimeString())
            {
                return false;
            }

            if (EndTime.ToShortTimeString() != target.EndTime.ToShortTimeString())
            {
                return false;
            }

            

            return true;
        }

        public bool EqualsWithCalendarViewAvailabilityCheck(ActivitySectionInfo target)
        {
            // I removed the check of SectionCode since section code is not readily or consistently detreminant in WebTrac calendar search
            if (ShortDescription != target.ShortDescription)
            {
                return false;
            }

            if (AvailableToPatronCalendarView != target.AvailableToPatronCalendarView)
            {
                return false;
            }

            if (BeginTime.ToShortTimeString() != target.BeginTime.ToShortTimeString())
            {
                return false;
            }

            if (EndTime.ToShortTimeString() != target.EndTime.ToShortTimeString())
            {
                return false;
            }



            return true;
        }

        
        public bool EqualsAvailabilityListViewCheck(ActivitySectionInfo target)
        {
            // if any property is not the same between two objects, then the objects are not the EQUAL
            // assume EQUALS until one mismatch - I could do a big OR instead, but this seems easier to read
            // and add to as more properties are added.
            if (!ActivityInfo.Equals(target.ActivityInfo))
            {
                return false;
            }

            if (SectionCode != target.SectionCode)
            {
                return false;
            }

            if (AvailableToPatronListView != target.AvailableToPatronListView)
            {
                return false;
                

            }

            if (Status != target.Status)
            {
                return false;
            }

            if (ShortDescription != target.ShortDescription)
            {
                return false;
            }

            if (Year != target.Year)
            {
                return false;
            }

            if (BeginDate != target.BeginDate)
            {
                return false;
            }


            if (BeginTime != target.BeginTime)
            {
                return false;
            }

            if (EndTime != target.EndTime)
            {
                return false;
            }

            if (Monday != target.Monday)
            {
                return false;
            }
            if (Tuesday != target.Tuesday)
            {
                return false;
            }
            if (Wednesday != target.Wednesday)
            {
                return false;
            }
            if (Thursday != target.Thursday)
            {
                return false;
            }
            if (Friday != target.Friday)
            {
                return false;
            }
            if (Saturday != target.Saturday)
            {
                return false;
            }
            if (Sunday != target.Sunday)
            {
                return false;
            }

            return true;
        }

        public bool EqualsNoAvailabilityCheck(ActivitySectionInfo target)
        {
            // if any property is not the same between two objects, then the objects are not the EQUAL
            // assume EQUALS until one mismatch - I could do a big OR instead, but this seems easier to read
            // and add to as more properties are added.
            if (!ActivityInfo.Equals(target.ActivityInfo))
            {
                return false;
            }

            if (SectionCode != target.SectionCode)
            {
                return false;
            }


            if (Status != target.Status)
            {
                return false;
            }

            if (ShortDescription != target.ShortDescription)
            {
                return false;
            }

            if (Year != target.Year)
            {
                return false;
            }

            if (BeginDate != target.BeginDate)
            {
                return false;
            }


            if (BeginTime != target.BeginTime)
            {
                return false;
            }

            if (EndTime != target.EndTime)
            {
                return false;
            }

            if (Monday != target.Monday)
            {
                return false;
            }
            if (Tuesday != target.Tuesday)
            {
                return false;
            }
            if (Wednesday != target.Wednesday)
            {
                return false;
            }
            if (Thursday != target.Thursday)
            {
                return false;
            }
            if (Friday != target.Friday)
            {
                return false;
            }
            if (Saturday != target.Saturday)
            {
                return false;
            }
            if (Sunday != target.Sunday)
            {
                return false;
            }

            return true;
        }

        public bool EqualsAvailabilityCalendarViewCheck(ActivitySectionInfo target)
        {
            // if any property is not the same between two objects, then the objects are not the EQUAL
            // assume EQUALS until one mismatch - I could do a big OR instead, but this seems easier to read
            // and add to as more properties are added.
        
            if (AvailableToPatronCalendarView != target.AvailableToPatronCalendarView)
            {
                return false;


            }

            if (Status != target.Status)
            {
                return false;
            }

            if (ShortDescription != target.ShortDescription)
            {
                return false;
            }

            if (Year != target.Year)
            {
                return false;
            }

            if (BeginDate != target.BeginDate)
            {
                return false;
            }


            if (BeginTime != target.BeginTime)
            {
                return false;
            }

            if (EndTime != target.EndTime)
            {
                return false;
            }

            if (Monday != target.Monday)
            {
                return false;
            }
            if (Tuesday != target.Tuesday)
            {
                return false;
            }
            if (Wednesday != target.Wednesday)
            {
                return false;
            }
            if (Thursday != target.Thursday)
            {
                return false;
            }
            if (Friday != target.Friday)
            {
                return false;
            }
            if (Saturday != target.Saturday)
            {
                return false;
            }
            if (Sunday != target.Sunday)
            {
                return false;
            }

            return true;
        }

        private static string ConstructFacilityText()
        {
            return DefaultDataValuesConstants.Instance.FacilityClass + "_" + DefaultDataValuesConstants.Instance.FacilityLocation + "_" + DefaultDataValuesConstants.Instance.FacilityCode;
        }


        public int CompareTo(ActivitySectionInfo other)
        {
            if (ReferenceEquals(this, other)) return 0;
            if (ReferenceEquals(null, other)) return 1;
            int activityInfoComparison = Comparer<ActivityInfo>.Default.Compare(ActivityInfo, other.ActivityInfo);
            if (activityInfoComparison != 0) return activityInfoComparison;
            int sectionCodeComparison = string.Compare(SectionCode, other.SectionCode, StringComparison.Ordinal);
            if (sectionCodeComparison != 0) return sectionCodeComparison;
            return BeginDate.CompareTo(other.BeginDate);
        }
    }
}