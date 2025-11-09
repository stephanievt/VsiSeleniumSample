using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public static class InquiryModuleActivityVisits
    {

        private static readonly By byFeeGlButton =
            By.XPath("//button[starts-with(@id, 'sapersonarvsadetailinquiry_buttonfeeandgl')]");
        private static readonly By byBackButton = By.XPath("//button[starts-with(@id, 'sapersonarvsadetailinquiry_buttonback')]");

        public static Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'sapersonarvsadetailinquiry_datagrid')]"));

        public static bool FeeGlButtonEnabled
        {
            get
            {
                Button btn = new Button(byFeeGlButton);
                return btn.Enabled;
            }
        }

        public static void SetLastNameFilter(string value)
        {
            By byLastNameFilterTxt = By.XPath("//input[contains(@name, 'filter_sadetail_lastname')]");
            Textbox txt = new Textbox(byLastNameFilterTxt);
            txt.SetText(value, Textbox.KeyToPress.Enter);

        }

        public static void FeeGlButtonClick()
        {
            Button btn = new Button(byFeeGlButton);
            btn.Click();
        }

        public static bool BackButtonEnabled
        {
            get
            {
                Button btn = new Button(byBackButton);
                return btn.Enabled;

            }
        }

        public static void BackButtonClick()
        {
            Button btn = new Button(byBackButton);
            btn.Click();
        }

        public static Visits GetAllVisits()
        {
            Visits wip = new Visits();

            By byLastName = By.XPath(".//td[@data-property='sadetail_lastname']/div");
            By byFirstName = By.XPath(".//td[@data-property='sadetail_firstname']/div");
            By byStatus = By.XPath(".//td[@data-property='sadetail_recordstatus']/div");

            foreach (Element row in DataGrid.Rows)
            {
                Element lastName = new Element(row, byLastName);
                Element firstName = new Element(row, byFirstName);
                Element status = new Element(row, byStatus);
                Visit current = new Visit();
                current.TeamOrLastName = lastName.Text;
                current.FirstName = firstName.Text;
                current.Status = status.Text;
                wip.Add(current);
            }

            return wip;
        }
    }
}
