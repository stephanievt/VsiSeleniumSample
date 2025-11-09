using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleInstructor
    {
        private static InquiryModuleInstructor instance;

        private InquiryModuleInstructor() { }

        public static InquiryModuleInstructor Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleInstructor();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'sastaffinstinquiry_datagrid')]/tbody"));

        public void SetLastNameFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sastaff_lastname')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public void SetFirstNameFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sastaff_firstname')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }
    }
}
