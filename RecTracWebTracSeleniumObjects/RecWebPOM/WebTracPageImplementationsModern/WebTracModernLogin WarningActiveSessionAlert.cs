using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernLogin_WarningActiveSessionAlert
    {

        private static WebTracModernLogin_WarningActiveSessionAlert instance;

        private WebTracModernLogin_WarningActiveSessionAlert()
        {

        }

        public static WebTracModernLogin_WarningActiveSessionAlert Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new WebTracModernLogin_WarningActiveSessionAlert();
                }

                return instance;
            }
        }

        public bool Displayed
        {
            get
            {
                By by = By.XPath("//h1[text()='Login Warning - Active Session Alert']");
                Element ele = new Element(by);
                return ele.Visible;
            }
        }

        public void ContinueWithLoginClick()
        {
            By by = By.XPath("//a[@id='websessionalert_buttoncontinue']");
            Element ele = new Element(by);
            ele.Click();
        }
    }
}
