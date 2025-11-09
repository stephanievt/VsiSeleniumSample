using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class WebTracSelectAggregate 
    {
        private readonly By byButtonForExpand;

        public WebTracSelectAggregate(By bybuttonForExpand)
        {
            this.byButtonForExpand = bybuttonForExpand;

        }

        public void SelectOption(string optionText)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Element btnForDrop = new Element(byButtonForExpand);
            btnForDrop.Click();

            By bySpanToClick = By.XPath("//span[text()='" +  optionText + "']");
            Element liToClick = new Element(bySpanToClick);
            liToClick.Click();


        }
    }
}
