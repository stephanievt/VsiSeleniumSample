using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class KioskManualIdLookup
    {
        private static KioskManualIdLookup instance;
        private readonly By byLookupIdTxt = By.XPath("//input[@id='kiosk_manual_swipe']");
        private readonly By byLookupByIdButton = By.XPath("//button[contains(text(), 'Look Up ID')]");

        private KioskManualIdLookup()
        {

        }

        public static KioskManualIdLookup Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new KioskManualIdLookup();
                }

                return instance;
            }
        }

        public void SetLookupId(string value)
        {
            Textbox txt = new Textbox(byLookupIdTxt);
            txt.SetText(value);
        }

        public void LookupByIdClick()
        {
            Button btn = new Button(byLookupByIdButton);
            btn.Click();
        }
    }
}
