using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernSearchShared :IWebtracSearchShared
    {

        public void SearchClick()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By by = By.XPath("//button[contains(text(), 'Search')]");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
