using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernFeesOnCheckoutProcess : IWebTracFeesOnCheckoutProcess
    {
        public bool Displayed
        {
            get
            {
                By by = By.XPath("//h3[text()='Fees']");
                Element ele = new Element(by);
                return ele.Visible;
            }
        }

        public void AddSelectionToListClick()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout * 2);
            By by = By.XPath("//a[text()='Add to Selection List']");
            Element ele = new Element(by);
            ele.Click();
        }
    }
}
