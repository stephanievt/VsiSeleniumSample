using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class StaffInfo
    {
        public string FullName { get; set; }

        public bool IsPersonalTrainer { get; set; }

        public string Date { get; set; }

        public string StartTime { get; set; }

        public string EndTime { get; set; }

        public Element ClickableOnPage { get; set; }
    }
}
