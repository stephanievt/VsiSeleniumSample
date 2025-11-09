using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleHouseholdInventoryItem
    {
        private static InquiryModuleHouseholdInventoryItem instance;

        private InquiryModuleHouseholdInventoryItem()
        {

        }

        public static InquiryModuleHouseholdInventoryItem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleHouseholdInventoryItem();
                }

                return instance;

            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'psinventoryhhsadetailinquiry_datagrid')]"));

        public Textbox InventoryItemFilter => new Textbox(By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode1')]"));
    }
}
