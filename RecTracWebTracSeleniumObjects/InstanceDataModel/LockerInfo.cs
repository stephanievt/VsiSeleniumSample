using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class LockerInfo
    {

        public string LockerRoom { get; set; }

        public string LockerCode { get; set; }

        public string ShortDescription { get; set; }

        public string  LongDescription { get; set; }

        public Element ClickableOnPage { get; set; }

        public string TotalFees { get; set; }

        public bool Equals(LockerInfo locker)
        {
            bool codeMatch = locker.LockerCode == this.LockerCode;
            bool shortMatch = locker.ShortDescription == this.ShortDescription;
            if (codeMatch && shortMatch)
            {
                return true;
            }

            return false;
        }
    }
}
