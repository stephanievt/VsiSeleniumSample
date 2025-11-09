using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelLock : UpdatePanelsCommonButtons, IUpdatePanel
    {

        // finders
        private readonly By byLockMake = By.XPath("//input[starts-with(@id,'lklock_make')]");
        private readonly By byLockNumber = By.XPath("//input[starts-with(@id,'lklock_lockcode')]");

        public void SetChangeValue(string value)
        {
            SetLockMake(value);
        }

        public void SetLockMake(string value)
        {
            Textbox txt = new Textbox(byLockMake);
            txt.SetText(value);
        }

        public void SetLockNumber(string value)
        {
            Textbox txt = new Textbox(byLockNumber);
            txt.SetText(value);
        }
    }
}
