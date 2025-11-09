using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleFacilityHistoryDetail
    {
        private static InquiryModuleFacilityHistoryDetail instance;

        private InquiryModuleFacilityHistoryDetail()
        {

        }

        public Table DataTable =>
            new Table(By.XPath("//table[starts-with(@id, 'frfacilitysadetailinquiry_datagrid')]/tbody"));

        public static InquiryModuleFacilityHistoryDetail Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleFacilityHistoryDetail();
                }

                return instance;
            }
        }

        public void SetLastNameFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_lastname')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public void SetFirstNameFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_firstname')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }
    }
}
