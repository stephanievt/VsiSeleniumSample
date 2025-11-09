using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class TrainerInfo
    {
        public string ReservationDate { get; set; }

        public string TrainerName { get; set; }

        public string Location { get; set; }

        public string  Price { get; set; }

        public string TimeBlock { get; set; }

        public Element ClickableOnPage { get; set; }

        public string TrainerCode { get; set; }
    }
}
