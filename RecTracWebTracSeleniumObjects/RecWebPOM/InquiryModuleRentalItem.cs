using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleRentalItem
    {
        private static InquiryModuleRentalItem instance;

        private InquiryModuleRentalItem()
        {

        }

        public static InquiryModuleRentalItem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleRentalItem();
                }

                return instance;

            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'rnrentalitemhhsadetailinquiry_datagrid')]"));

        public Textbox RentalItemFilter => new Textbox(By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode2')]"));
    }
}
