using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelFacilityLocation : UpdatePanelsCommonButtons, IUpdatePanel
    {
        private readonly By byFeesTab = By.XPath("//li[contains(@id,'frlocationupdate_tab2')]");
        private readonly By byRulesTab = By.XPath("//li[contains(@id,'frlocationupdate_tab3')]");
        private readonly By byQuestionsTab = By.XPath("//li[contains(@id,'frlocationupdate_tab4')]");
        private readonly By byEmailFeaturesTab = By.XPath("//li[contains(@id,'frlocationupdate_emailfeaturestab')]");
        private readonly By byCoreTabClick = By.XPath("//li[contains(@id,'frlocationupdate_tab1')]");
        
        //public void CloseButtonClick()
        //{
        //    By by = By.XPath("//div[@aria-labelledby!='ui-id-2']//button[contains(@class,'ui-dialog-titlebar-close')]");
        //    Button btn = new Button(by);
        //    btn.Click();
        //}

        //Core objects
        public void CoreTabClick()
        {
            Button btn = new Button(byCoreTabClick);
            btn.Click();
        }

        public bool CoreTabEnabled
        {
            get
            {
                Button btn = new Button(byCoreTabClick);
                return btn.Enabled;
            }
        }

        public bool FeesTabEnabled
        {
            get
            {
                Button btn = new Button(byFeesTab);
                return btn.Enabled;
            }
        }

        public void FeesTabClick()
        {

            Button btn = new Button(byFeesTab);
            btn.Click();
        }

        //Rules objects
        public bool RulesTabEnabled
        {
            get
            {
                Button btn = new Button(byRulesTab);
                return btn.Enabled;
            }
        }

        public void RulesTabClck()
        {
            Button btn = new Button(byRulesTab);
            btn.Click();
        }

        //Questions objects
        public void QuestionsTabClick()
        {
            Button btn = new Button(byQuestionsTab);
            btn.Click();
        }

        public bool QuestionsTabEnabled
        {
            get
            {
                Button btn = new Button(byQuestionsTab);
                return btn.Enabled;
            }
        }

        //Email Features objects
        public void EmailFeaturesTabClick()
        {
            Button btn = new Button(byEmailFeaturesTab);
            btn.Click();
        }

        public bool EmailFeaturesTabEnabled
        {
            get
            {
                Button btn = new Button(byEmailFeaturesTab);
                return btn.Enabled;
            }
        }

        public void SetChangeValue(string value)
        {
            SetName(value);
        }

        public void SetName(string value)
        {
            By by = By.XPath("//input[@name='frlocation_shortdescription']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetCode(string value)
        {
            By by = By.XPath("//input[@name='frlocation_facilitylocation']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }
    }
}
