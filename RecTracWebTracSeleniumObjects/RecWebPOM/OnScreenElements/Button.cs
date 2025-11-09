using OpenQA.Selenium;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class Button : Element
    {
        public Button(By finder) : base(finder)
        {
        }

        public Button(IWebElement root, By finder) : base(root, finder)
        {

        }

        public Button(IWebElement webElement) : base(webElement)
        {

        }

        public Button(Element root, By finder) : base(root, finder)
        {

        }

        public Button()
        {

        }
    }
}
