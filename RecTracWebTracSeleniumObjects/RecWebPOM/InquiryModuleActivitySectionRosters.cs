using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public static class InquiryModuleActivitySectionRosters
    {
        private static readonly By byFeesButton = By.XPath("//button[starts-with(@id, 'arsectionsadetailinquiry_buttonfeeandgl')]");
        private static readonly By byQAButton = By.XPath("//button[starts-with(@id, 'arsectionsadetailinquiry_buttonquestions')]");
        private static readonly By byVisitsButton = By.XPath("//button[starts-with(@id, 'arsectionsadetailinquiry_buttonvisits')]");
        private static readonly By byBackButton = By.XPath("//button[starts-with(@id, 'arsectionsadetailinquiry_buttonback')]");

        public static Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'arsectionsadetailinquiry_datagrid')]"));

        public static void VisitsButtonClick()
        {
            Button btn = new Button(byVisitsButton);
            btn.Click();
        }

        public static void FeesButtonClick()
        {
            Button btn = new Button(byFeesButton);
            btn.Click();
        }

        public static bool IsFeesButtonEnabled()
        {
            Button btn = new Button(byFeesButton);
            return btn.Enabled;
        }

        public static bool IsQaButtonEnabled()
        {
            Button btn = new Button(byQAButton);
            return btn.Enabled;
        }

        public static void QaButtonClick()
        {
            Button btn = new Button(byQAButton);
            btn.Click();
        }

        public static bool IsVisitsButtonEnabled()
        {
            Button btn = new Button(byVisitsButton);
            return btn.Enabled;
        }

        public static bool IsBackButtonEnabled()
        {
            Button btn = new Button(byBackButton);
            return btn.Enabled;
        }

        public static void BackButtonClick()
        {
            Button btn = new Button(byBackButton);
            btn.Click();
        }

        public static Enrollments GetAllEnrollments()
        {
            Enrollments wip = new Enrollments();

            By byLastName = By.XPath(".//td[@data-property='sadetail_lastname']/div");
            By byFirstName = By.XPath(".//td[@data-property='sadetail_firstname']/ div");
            By byStatus = By.XPath(".//td[@data-property='sadetail_recordstatus']/ div");
            foreach (Element row in DataGrid.Rows)
            {
                Element lastName = new Element(row, byLastName);
                Element firstName = new Element(row, byFirstName);
                Element status = new Element(row, byStatus);
                
                Enrollment current = new Enrollment();
                current.LastName = lastName.Text;
                current.FirstName = firstName.Text;
                current.Status = status.Text;
                wip.Add(current);
            }

            return wip;
        }

        public static void SetLastNameFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, '_filter_sadetail_lastname')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }


    }
}
