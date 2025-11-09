using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelLocker : UpdatePanelsCommonButtons, IUpdatePanel
    {

        public enum Condition
        {
            Good,
            Damaged,
            Totaled
        }

        public void SetConditionByText(Condition condition)
        {
            By by = By.XPath("//select[@name='lklocker_condition']/following-sibling::input");
            Textbox txt = new Textbox(by);
            txt.SetText(condition.ToString(), Textbox.KeyToPress.Tab);

        }

        public void SetChangeValue(string value)
        {
            SetCommentText(value);
        }

        public void SetCommentText(string value)
        {
            By by = By.XPath("//textarea[@name='lklocker_comments']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetLockerCode(string value)
        {
            By by = By.XPath("//input[@name='lklocker_lockercode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }
    }
}
