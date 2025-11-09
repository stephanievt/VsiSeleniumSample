using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class KioskHome
    {
        private static KioskHome instance;

        private readonly By byHeader = By.XPath("//div[@id='kiosk-start']/div[@class='kiosk-center-container-outer']/div/h1");
        private readonly By byManuallyEnterIDButton = By.XPath("//button[contains(text(), 'Manually Enter ID')]"); // spaces are in the button. Could also use contains without spaces


        public string ExpectedHeader
        {
            get
            {
                return "Scan or Swipe to Begin";
            }
        }

        private KioskHome()
        {

        }

        public static KioskHome Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new KioskHome();
                }

                return instance;
            }
        }

        public string GetHeader()
        {
            Element ele = new Element(byHeader);
            return ele.Text;
        }

        public void ManuallyEnterIdClick()
        {
            Button btn = new Button(byManuallyEnterIDButton);
            btn.Click();
        }


    }
}
