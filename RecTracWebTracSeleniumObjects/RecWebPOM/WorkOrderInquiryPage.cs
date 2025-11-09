using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class WorkOrderInquiryPage
    {
        private static WorkOrderInquiryPage instance;

        private WorkOrderInquiryPage()
        {

        }

        public static WorkOrderInquiryPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new WorkOrderInquiryPage();
                }

                return instance;
            }
        }

        public Table DataTable
        {
            get
            {
                By by = By.XPath("//table[contains(@aria-describedby,'workorderinquiry_datagrid')]");
                return new Table(by);
            }
        }

        public void DetailButtonClick()
        {
            By by = By.XPath("//button[@title='Detail']");
            Element btn = new Element(by);
            btn.Click();
        }

        public void LogsButtonClick()
        {
            By by = By.XPath("//button[@title='Logs']");
            Element btn = new Element(by);
            btn.Click();
        }

        public void CoreTabClick()
        {
            By by = By.XPath("//a[text()='Core']");
            Element tab = new Element(by);
            tab.Click();
        }
        public void DocumentsTabClick()
        {
            By by = By.XPath("//a[text()='Documents']");
            Element tab = new Element(by);
            tab.Click();
        }
        public void PhotosTabClick()
        {
            By by = By.XPath("//a[text()='Photos']");
            Element tab = new Element(by);
            tab.Click();
        }
        public void TasksTabClick()
        {
            By by = By.XPath("//a[contains(text(),'Tasks')]");
            Element tab = new Element(by);
            tab.Click();
        }

        public void ServiceRequestsTabClick()
        {
            By by = By.XPath("//a[contains(text(),'Service')]");
            Element tab = new Element(by);
            tab.Click();
        }
        public void CloseUpdatePanel()
        {
            By by = By.XPath("//span[text()='Work Order Update']//..//button[@title='Close']");
            Element btn = new Element(by);
            btn.Click();
        }

        public void SetSourceCodeFilter(string filter)
        {
            By by = By.XPath("//input[contains(@name,'sourcecode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(filter,Textbox.KeyToPress.Enter);
        }
    }
}
