using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernTransactionComplete : IWebTracTransactionComplete
    {
        public bool Visible
        {
            get
            {
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
                By by = By.XPath("//h1[@id='webconfirmation_pageheader']");
                Element ele = new Element(by);
                if (ele.Visible && ele.Text.Contains("Your Online transaction is complete."))
                {
                    return true;
                }

                return false;
            }
        }

        public bool EmailConfirmationLableVisible {
            get
            {
                By by = By.XPath("//p[starts-with(text(), 'A copy of your receipt has been sent to')]");
                Element ele = new Element(by);
                if (ele.Visible)
                {
                    return true;
                }

                return false;
            }
        }

    }
}
