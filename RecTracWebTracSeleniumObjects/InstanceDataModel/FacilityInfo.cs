using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class FacilityInfo
    {
        public FacilityInfo()
        {
            FacilityClassification = DefaultDataValuesConstants.Instance.FacilityClass;
            FacilityLocation = DefaultDataValuesConstants.Instance.FacilityLocation;
            FacilityCode = DefaultDataValuesConstants.Instance.FacilityCode;
            Description = DefaultDataValuesConstants.Instance.FacilityShortDescription;
        }

        public string FacilityClassification { get; set; }
        public string FacilityLocation { get; set; }
        public string FacilityCode { get; set; }

        public string DateMMDDYYY { get; set; }

        public string Description { get; set; }

        // format hh:mm am
        public string StartTime { get; set; }

        // format hh:mm am
        public string EndTime { get; set; }

        public bool Equals(FacilityInfo facility)
        {
            if (facility.Description == this.Description &&
                facility.DateMMDDYYY == this.DateMMDDYYY &&
                facility.StartTime == this.StartTime &&
                facility.EndTime == this.EndTime)
            {
                return true;
            }

            return false;
        }

        

        public Element ClickableOnPage { get; set; }

        public int SetupMinutes { get; set; }

        public int CleanupMinutes { get; set; }
    }
}
