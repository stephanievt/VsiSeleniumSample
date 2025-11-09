using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class WorkLogInquiryPage
    {
        private static WorkLogInquiryPage instance;

        private WorkLogInquiryPage()
        {

        }

        public static WorkLogInquiryPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new WorkLogInquiryPage();
                }

                return instance;
            }
        }

        public Table DataTable
        {
            get
            {
                By by = By.XPath("//table[contains(@aria-describedby,'combologinquiry_datagrid')]");
                return new Table(by);
            }
        }

        public void SetTaskCodeFilter(string filter)
        {
            By by = By.XPath("//input[contains(@name,'taskcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(filter, Textbox.KeyToPress.Enter);
        }

        public void BackButtonClick()
        {
            By by = By.XPath("//button[@title='Back']");
            Element btn = new Element(by);
            btn.Click();
        }
    }
}
