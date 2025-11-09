using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class RentalItemInfo
    {
        public enum Availability
        {
            Available,
            Unavailable
        }

        public string Code { get; set; }

        public string ShortDesc { get; set; }

        public string LongDesc { get; set; }

        public Element ClickableOnPage { get; set; }

        public string Fee { get; set; }

        public RentalClassInfo RentalClass { get; set; }

        public int Quantity { get; set; }

        public Availability AvailabilityStatus { get; set; }
    }
}
