using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebtracSearchShared : IWebtracSearchShared
    {
        private static readonly By bySearchButton = By.XPath("//input[contains(@id, 'websearch_buttonsearch')]");


        public void SearchClick()
        {
            Button btnSearch = new Button(bySearchButton);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            btnSearch.Click();
        }

    }
}
