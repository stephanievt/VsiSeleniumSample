using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleHouseholdPasses
    {
        private static InquiryModuleHouseholdPasses instance;

        private InquiryModuleHouseholdPasses()
        {

        }

        public static InquiryModuleHouseholdPasses Instance
        {
            get
            {
                if (instance == null)
                {
                    instance  = new InquiryModuleHouseholdPasses();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'pmpasshhsadetailinquiry_datagrid')]"));

        public void SetPassCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode1')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }
    }
}
