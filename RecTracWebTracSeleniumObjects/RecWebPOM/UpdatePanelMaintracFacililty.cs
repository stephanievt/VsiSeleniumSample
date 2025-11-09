using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelMaintracFacililty : UpdatePanelsCommonButtons, IUpdatePanel
    {

        public void SetChangeValue(string value)
        {
            SetDescription(value);
        }

        public void SetCategoryByText(string value)
        {
            By by = By.XPath("//input[@name='mtfacility_categorycode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Tab);
        }

        public void SetDescription(string value)
        {
            By by = By.XPath("//input[@name='mtfacility_description']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetFacilityCode(string value)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath("//input[@name='mtfacility_facilitycode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }
    }
}
