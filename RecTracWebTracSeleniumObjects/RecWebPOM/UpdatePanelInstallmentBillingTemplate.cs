using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using System.ComponentModel;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelInstallmentBillingTemplate : UpdatePanelsCommonButtons, IUpdatePanel
    {

        public enum DefaultPayOption
        {
            [Description("Auto-Debit ACH")]
            AutoDebitAch,
            [Description("Auto-Debit from Credit Card")]
            AutoDebitCreditCard,
            [Description("Installment Bill")]
            InstallmentBill,
            [Description("Payroll Deduction")]
            PayrollDeduction
        }

        // add more values as they become necessary
        public enum BillingFrequencey
        {
            [Description("Weekly on This Day")]
            WeeklyOnThisDay,
            [Description("Monthly on This Day")]
            MonthlyOnThisDay
        }

        public void SetBillingFrequency(BillingFrequencey freq)
        {
            SelectAggregate sele = new SelectAggregate("sabillingtemplate_billingfrequency");
            string select = GeneralHelpers.GetEnumDescription(freq);
            sele.SelectItem(select);
                 
        }

        public void SetDay(int day)
        {
            if (day <1 || day > 28)
            {
                throw new System.Exception("The DAY must be between 1 and 28");
            }
            SelectAggregate sele = new SelectAggregate("sabillingtemplate_billingstartday1");
            sele.SelectItem(day.ToString());
        }
        public void SetCode(string value)
        { 
            By by = By.CssSelector("input[name='sabillingtemplate_installmentbillingcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }
        public void SetChangeValue(string value)
        {
            SetDescription(value);
        }

        public void SetDescription(string value)
        {
            By by = By.XPath("//input[@name='sabillingtemplate_description']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);

        }

        public void SetInstallmentBillPaymentOption()
        {
            By by = By.XPath("//input[@name='sabillingtemplate_installmentbill']//parent::button");
            Checkbox chk = new Checkbox(by);
            chk.SetValue(true);
        }

        public void SetAudtoDebitPaymentOption()
        {
            By by = By.XPath("//input[@name='sabillingtemplate_autodebitcreditcard']//parent::button");
            Checkbox chk = new Checkbox(by);
            chk.SetValue(true);
        }

        public void SetDefaultAutoPayOption(DefaultPayOption payOption = DefaultPayOption.AutoDebitCreditCard)
        {
            string select = GeneralHelpers.GetEnumDescription(payOption);
            SelectAggregate sele = new SelectAggregate("sabillingtemplate_defaultpayoption");
            sele.SelectItem(select);
        }
    }
}
