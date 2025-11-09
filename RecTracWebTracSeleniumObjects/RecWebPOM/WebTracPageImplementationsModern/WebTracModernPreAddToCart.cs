using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernPreAddToCart : IWebTracPreAddToCart
    {
        public void ContinueButtonClick() 
        {
            By by = By.XPath("//button[@id='webpreaddtocart_buttoncontinue']");
            Element btn = new Element(by);
            btn.Click();
        }
    }
}