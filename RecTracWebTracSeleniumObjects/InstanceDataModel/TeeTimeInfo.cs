using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class TeeTimeInfo
    {

        public string GolfCourseCode { get; set; }

        public string Time { get; set; }

        public string Date { get; set; }

        public string Holes { get; set; }

        public int Slots { get; set; }

        public Element ClickableOnPage { get; set; }
    }
}
