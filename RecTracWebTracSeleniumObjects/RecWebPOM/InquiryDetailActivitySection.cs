using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryDetailActivitySection : ModalPanel
    {
        private const string dataAutoId = "dialog-screen-arsectioninquiry_buttonview";
        private static readonly By byFeesTab =
            By.XPath(".//li[starts-with(@id, 'arsectionupdate_tab2')]/a[text()='Fees']");
        private static readonly By byRulesTab =
            By.XPath(".//li[starts-with(@id, 'arsectionupdate_tab3')]/a[text()='Rules']");
        private static readonly By byQuestionsTab =
            By.XPath(".//li[starts-with(@id, 'arsectionupdate_tab4')]/a[text()='Questions']");
        private static readonly By byEmailFeaturesTab =
            By.XPath(".//li[starts-with(@id, 'arsectionupdate_emailfeaturestab')]/a[text()='Email Features']");
        private static readonly By byCommentsTab =
            By.XPath(".//li[starts-with(@id, 'arsectionupdate_tab5')]/a[text()='Comments']");
        private static readonly By byInstructorsTab =
            By.XPath(".//li[starts-with(@id, 'arsectionupdate_tab6')]/a[text()='Instructors']");

        public InquiryDetailActivitySection() : base(dataAutoId)
        {

        }

        public bool IsFeesTabEnabled()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Element ele = new Element(byFeesTab);
            return ele.Enabled;
        }

        public bool IsRulesEnabled()
        {
            Element ele = new Element(byRulesTab);
            return ele.Enabled;
        }

        public bool IsQuestionsTabEnabled()
        {
            Element ele = new Element(byQuestionsTab);
            return ele.Enabled;
        }

        public bool IsEmailFeaturesTabEnabled()
        {
            Element ele = new Element(byEmailFeaturesTab);
            return ele.Enabled;
        }

        public bool IsCommentsTabEnabled()
        {
            Element ele = new Element(byCommentsTab);
            return ele.Enabled;
        }

        public bool IsInstructorsTabEnabled()
        {
            Element ele = new Element(byInstructorsTab);
            return ele.Enabled;
        }

        public void ClassCountButtonClick()
        {
            By byClassCount = By.XPath(".//button[@title='Class Count']");
            Element btnClassCount = new Element(this, byClassCount);
            btnClassCount.Click();
        }

        public void Close()
        {
            By by = By.XPath("//div[contains(@class,'ui-dialog') and contains(@style,'display: block;')]//div[contains(@class,'ui-dialog-titlebar')]//button[@title='Close']");
            Button btn = new Button(this, by);
            btn.Click();
        }

        public void CloseSectionMeetingCountPanel()
        {
            By by = By.XPath("//div[contains(@class,'ui-dialog-buttons') and contains(@style,'display: block;')]//div[contains(@class,'ui-dialog-buttonpane')]//button[1]");
            Button btn = new Button(this, by);
            btn.Click();
        }        
    }
}
