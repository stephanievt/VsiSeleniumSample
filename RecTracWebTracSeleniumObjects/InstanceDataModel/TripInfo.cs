using System;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class TripInfo
    {
        public enum TripStatus
        {
            Full,
            Unspecififed
        }

        public string ShortDescription { get; set; }

        public DateTime DepartureDate { get; set; } = DateTime.Today;

        public DateTime ReturnDate { get; set; } = DateTime.Today;

        public TripStatus Status { get; set; }

        public Element ClickableOnPage { get; set; }

        public bool Equals(TripInfo target)
        {
            if (ShortDescription != target.ShortDescription)
            {
                return false;
            }

            if (DepartureDate.Date != target.DepartureDate.Date)
            {
                return false;
            }

            if (ReturnDate.Date != target.ReturnDate.Date)
            {
                return false;
            }

            if (Status != target.Status)
            {
                return false;
            }

            return true;
        }

        
    }
}
