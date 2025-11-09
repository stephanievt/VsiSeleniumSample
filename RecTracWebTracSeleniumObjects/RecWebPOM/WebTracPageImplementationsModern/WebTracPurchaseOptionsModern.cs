using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracPurchaseOptionsModern : IWebTracPurchaseOptions
    {
        public void ContinueClick()
        {
            By by = By.XPath("//button[@id='webpreaddtocart_buttoncontinue']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void SetTripHeadcount(int count)
        {
            By by = By.XPath("//input[@id='globalsalesarea_tpheadcount']");
            Textbox txt = new Textbox(by);
            txt.SetText(count.ToString(), Textbox.MaskType.Numeric);
        }

        public void SetQuantity(int quanty)
        {
            By by = By.XPath("//input[@id='globalsalesarea_psiitemquantity']");
            Textbox txt = new Textbox(by);
            txt.SetText(quanty.ToString(), Textbox.MaskType.Numeric);
        }
    }
}
