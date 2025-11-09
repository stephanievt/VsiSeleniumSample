using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class GlobalSalesPaymentPage
    {

        public enum PayCodes
        {
            NotSelected,
            Cash
        }
        private static GlobalSalesPaymentPage instance;

        private static readonly By byProcessButton =
            By.XPath("//button[starts-with(@id, 'globalsalespayment_buttonprocess')]");
        private static readonly By byExpandPayCodeButton =
            By.XPath("//label[contains(@for,'globalsalespayment_paycode')]/..//button[1]");
        private static readonly By byInputPayCode =
            By.XPath("//label[contains(@for,'globalsalespayment_paycode')]/..//input[1]");


        private GlobalSalesPaymentPage()
        {

        }

        public static GlobalSalesPaymentPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesPaymentPage();
                }

                return instance;
            }
        }

        public void ClickProcessButton()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Button btn = new Button(byProcessButton);
            if (btn.Visible)
            {
                btn.Click();
            }
            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }

        public void SetPayCode(PayCodes code)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            string codeLong = GetPayCodeLong(code);
            SelectAggregate payCode = new SelectAggregate("globalsalespayment_paycode");
            payCode.SelectItem(codeLong);
        }

        public string GetPayCodeLong(PayCodes code)
        {
            string returnVal = null;
            switch (code)
            {
                case PayCodes.NotSelected:
                    returnVal = "Not Selected";
                    break;
                case PayCodes.Cash:
                    returnVal = "02 - Cash";
                    break;
            }

            return returnVal;
        }

        public void ClickExpandPayCodeButton()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Button btnExpandPayCode = new Button(byExpandPayCodeButton);
            btnExpandPayCode.Click();
        }

        public void SetTextPayCode(string text)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Textbox txtPayCode = new Textbox(byInputPayCode);
            txtPayCode.SetText(text, Textbox.KeyToPress.Tab);
        }

        public string GetTextPayCode()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Textbox txtPayCode = new Textbox(byInputPayCode);
            string value = txtPayCode.GetWebElement().GetAttribute("value");
            return value;
        }
    }
}
