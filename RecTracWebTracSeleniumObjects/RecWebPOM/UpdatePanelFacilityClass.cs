using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelFacilityClass : UpdatePanelsCommonButtons, IUpdatePanel
    {
        public void SetChangeValue(string value)
        {
            SetShortDesc(value);
        }


        public void SetShortDesc(string value)
        {
            By by = By.XPath("//input[@name='frclass_shortdescription']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetCode(string value)
        {
            By by = By.XPath("//input[@name='frclass_facilityclass']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }
    }
}
