using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModulePassVisit
    {
        private static InquiryModulePassVisit instance;

        private InquiryModulePassVisit()
        {

        }

        public static InquiryModulePassVisit Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModulePassVisit();
                }

                return instance;
            }
        }

        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'pmpasspmvsadetailinquiry_datagrid')]"));

        public void BackButtonClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'pmpasspmvsadetailinquiry_buttonback')]");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
