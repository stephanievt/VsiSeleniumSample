using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelProfilePayment
    {

        private static readonly By byPayCodeText = By.XPath("//input[@name = 'saprofiledetails_allowedpaycodes']");
        private static readonly By byPayCodeRestrictionHeader = By.XPath("//h4[text()='Pay Code Restrictions']");

        public void SetPayCodeByText(string payCodeValue)
        {
            ExpandPayCodeRestrictions();
            Textbox txt = new Textbox(byPayCodeText);
            txt.SetText(payCodeValue);
        }

        public void ClickPayCodeRestrictions()
        {
            Element ele = new Element(byPayCodeRestrictionHeader);
            ele.Click();
        }

        public void ExpandPayCodeRestrictions()
        {
            Textbox txt = new Textbox(byPayCodeText);
            do
            {
                ClickPayCodeRestrictions();
                Thread.Sleep(GenericConstantHelper.MediumTimeout);

            } while (!txt.Visible);
            
        }
    }
}
