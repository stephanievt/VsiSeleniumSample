using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracPreAddToCart : IWebTracPreAddToCart
    {
        public void ContinueButtonClick()
        {
            By by = By.XPath("//input[@id='webpreaddtocart_buttoncontinue']");
            Element btn = new Element(by);
            btn.Click();
        }
    }
}
