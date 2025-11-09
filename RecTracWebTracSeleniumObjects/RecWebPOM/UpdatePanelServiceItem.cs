using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelServiceItem :IUpdatePanel
    {


        public void SetServiceItemCode(string value)
        {
            By by = By.XPath("//input[@name='psserviceitem_serviceitem']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetShortDescription(string value)
        {
            By by = By.XPath("//input[@name = 'psserviceitem_shortdescription']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SaveButtonClick()
        {
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        
    }
}
