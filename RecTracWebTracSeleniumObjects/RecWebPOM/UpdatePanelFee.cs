using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelFee : UpdatePanelsCommonButtons, IUpdatePanel
    {
        

        public void SetChangeValue(string value)
        {
            By by = By.XPath("//select[@name = 'safee_feetype']/following-sibling::input");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Tab);
        }

        public void SetFeeDescription(string value)
        {
            By by = By.XPath("//input[@name='safee_description']");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Tab);
        }

        public void SetRevenueGlCodeDefault()
        {
            const string DefaultRevenueGlCode = "999999999";
            By by = By.XPath("//input[@name='safee_revenueglcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(DefaultRevenueGlCode, Textbox.MaskType.Numeric);
        }

    }
}
