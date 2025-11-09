using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.WebLoadPOM
{
    public class PageMain
    {
        private static PageMain instance;

        private PageMain()
        {

        }

        public static PageMain Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new PageMain();
                }

                return instance;
            }
        }

        public void TestMenuClick()
        {
            By by = By.XPath("//a[@href='/loadtest']");
            Element ele = new Element(by);
            ele.Click();
        }
    }
}
