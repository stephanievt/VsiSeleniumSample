using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleActivity
    {
        private static InquiryModuleActivity instance;

        private static readonly By byActivityCodeCell = By.XPath(".//td[@data-property='aractivity_activitycode']");

        private InquiryModuleActivity()
        {

        }

        public static InquiryModuleActivity Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleActivity();
                }

                return instance;
            }
        }

        public Table DataGrid=> new Table(By.XPath("//table[starts-with(@id, 'aractivityinquiry_datagrid')]"));

        public void SelectActivity(string activityCode)
        {
            Element ele = new Element(byActivityCodeCell);
            ele.Click();
        }

        public void SectionsButtonClick()
        {
            By bySectionsButton = By.XPath("//button[@title='Sections']");
            Button btn = new Button(bySectionsButton);
            btn.Click();
        }

    }
}
