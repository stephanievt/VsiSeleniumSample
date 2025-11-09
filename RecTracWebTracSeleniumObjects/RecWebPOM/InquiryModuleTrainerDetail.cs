using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleTrainerDetail
    {

        private static InquiryModuleTrainerDetail instance;

        private InquiryModuleTrainerDetail()
        {

        }

        public static InquiryModuleTrainerDetail Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleTrainerDetail();
                }

                return instance;
            }
        }

        public Table DataTable =>
            new Table(By.XPath("//table[starts-with(@id, 'ptfacilityhhsadetailinquiry_datagrid')]/tbody"));

        public void SetTrainerCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode1')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }
    }
}
