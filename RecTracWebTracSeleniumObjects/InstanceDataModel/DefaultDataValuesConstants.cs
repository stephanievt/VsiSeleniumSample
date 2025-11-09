using System;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public  class DefaultDataValuesConstants
    {

        private static DefaultDataValuesConstants instance;
        

        private DefaultDataValuesConstants()
        {
        }

        public static DefaultDataValuesConstants Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new DefaultDataValuesConstants();
                }

                return instance;
            }
        }

        public string ActivityCode => "ZZDefaultActivity";

        public string AssetCategoryFacility => "DefaultAssetCategory";

        public string Season => "Fall";

        public string Year => "2021";

        public DateTime ActivitySectionStartTime => Convert.ToDateTime("01:00 PM");
        public DateTime ActivitySectionEndTime => Convert.ToDateTime("02:00 PM");

        public string FacilityClass => "Lap pool";

        public string FacilityLocation => "Fantasy Land";

        public string FacilityCode => "Fantasy Land Fitness Pool Two";

        public string FacilityShortDescription => "Pool 2 at Fantasy Land Fitness";

        public string SystemCodeType => "Activity Type";

        public TimeSpan TimerPollingWait => new TimeSpan(0, 0, 1, 30); // polling happens every minute, hard coded into timer

        public string ActivityCodeExistsOnInstall => "ZZDefaultActivity";

        public string LockerRoomCode => "Default Locker Room for Test";

        public string RentalClass => "ZZDefaultRentalClass";

        public string DefaultCommentCodeRecordType => "Activity Brochure";

        public string FacilityWhole => "Lap pool_Fantasy Land_Fantasy Land Fitness Pool Two";

        
    }
}
