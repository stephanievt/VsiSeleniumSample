using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModulePosServiceItem
    {
        private static InquiryModulePosServiceItem instance;

        private InquiryModulePosServiceItem()
        {

        }

        public static InquiryModulePosServiceItem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModulePosServiceItem();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'psserviceitemhhsadetailinquiry_datagrid')]"));

        public bool IsExists(string serviceItemCode)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode1')]");
            Textbox txt = new Textbox(by);
            txt.SetText(serviceItemCode, Textbox.KeyToPress.Enter);

            if (DataTable.RowCount >= 1)
            {
                DataTable.SelectRow(1);
                return true;
            }

            return false;
        }

    }
}
