using System.ComponentModel;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelContract : UpdatePanelsCommonButtons, IUpdatePanel
    {
        private const string defaultHouseholdNum = "999999996";
        public enum InstallmentBillingTemplate
        {
            [Description("Always Charge")]
            AlwaysCharge,
            [Description("Charge When Not Billed")]
            ChargeWhenNotBilled

        }

        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetShortDescription(string value)
        {
            By by = By.XPath("//input[@name='sacontract_shortdescription']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetContractCode(string value)
        {
            By by = By.XPath("//input[@name = 'sacontract_contractcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetHouseholdNumByTextbox(string value = defaultHouseholdNum)
        {
            By by = By.XPath("//input[@name='sacontract_householdnumber']");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Tab);
        }

        public void SetInstallmentBillingTemplate(InstallmentBillingTemplate template)
        {
            SelectAggregate sele = new SelectAggregate("sacontract_installmentbillingcode");
            string selection = GeneralHelpers.GetEnumDescription(template);
            sele.SelectItem(selection);

        }

    }
}
