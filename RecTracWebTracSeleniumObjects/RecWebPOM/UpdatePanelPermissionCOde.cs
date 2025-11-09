using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelPermissionCode : UpdatePanelsCommonButtons, IUpdatePanel
    {


        public void SetChangeValue(string value)
        {
            SetDescription(value);
        }

        public void SetDescription(string value)
        {
            By by = By.XPath("//input[@name='sapermissioncode_description']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetRecordCode(string value)
        {
            By by = By.XPath("//input[@name='sapermissioncode_recordcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }
    }
}
