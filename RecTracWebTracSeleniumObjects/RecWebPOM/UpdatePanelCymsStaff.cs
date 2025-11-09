using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelCymsStaff : UpdatePanelsCommonButtons, IUpdatePanel
    {
        
        public void SetChangeValue(string value)
        {
            SetFirstName(value);
        }

        public void SetFirstName(string value)
        {
            By by = By.XPath("//input[@name='cystaffprovider_firstname']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetRecordCode(string value)
        {
            By by = By.XPath("//input[@name='cystaffprovider_recordcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetStatus(bool active)
        {

            By by = By.XPath("//select[@name='cystaffprovider_recordstatus']/following-sibling::input");
            Textbox txt = new Textbox(by);
            if (active)
            {
                txt.SetText("Active", Textbox.KeyToPress.Tab);
            }
            else
            {
                txt.SetText("Inactive", Textbox.KeyToPress.Tab);
            }
        }
    }
}
