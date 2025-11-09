using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracPurchaseOptions : IWebTracPurchaseOptions
    {
        public void ContinueClick()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath("//input[@id='webpreaddtocart_buttoncontinue']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void SetTripHeadcount(int count)
        {
            By by = By.Id("globalsalesarea_tpheadcount");
            Textbox txt = new Textbox(by);
            txt.SetText(count.ToString(), Textbox.MaskType.Numeric);
        }

        public void SetQuantity(int quanty)
        {
            By by = By.Name("globalsalesarea_psiitemquantity");
            Textbox txt = new Textbox(by);
            txt.SetText(quanty.ToString(), Textbox.MaskType.Numeric);
        }
    }
}
