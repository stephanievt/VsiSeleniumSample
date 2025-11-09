using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class PanelPurchase
    {
        private readonly By byContinue = By.XPath("//button[contains(@id,'processingprompts_buttoncontinue')]");

        private static PanelPurchase instance;

        private PanelPurchase()
        {

        }

        public static PanelPurchase Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new PanelPurchase();
                }
                return instance;
            }
        }



        public void ClickContinueButton()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Button btnContinue = new Button(byContinue);
            btnContinue.Click();
        }
    }
}
