using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelStaff : UpdatePanelsCommonButtons, IUpdatePanel
    {

        public void SetCode(string value)
        {
            By by = By.XPath("//input[@name = 'sastaff_recordcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetChangeValue(string value)
        {
            SetLastName(value);
        }

        public void SetLastName(string value)
        {
            By by = By.XPath("//input[@name='sastaff_lastname']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void CheckPersonalTrainerFlag()
        {
            // Personal trainer check
            By by = By.XPath("//input[@name='sastaff_personaltrainer']//parent::button");
            Checkbox chk = new Checkbox(by);
            chk.Click();
        }

        public void TrainerLinksTabClick()
        {
            By by = By.XPath("//a[text()='Trainer Links']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void AddTrainerLinkButtonClick()
        {
            By by = By.XPath("//button[@title='Add Trainer Link']");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
