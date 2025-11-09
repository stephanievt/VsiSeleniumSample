using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using Button = RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements.Button;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelPass : UpdatePanelsCommonButtons, IUpdatePanel
    {

        private readonly By byPassCode = By.XPath("//input[@name='pmpass_passcode']");
        private readonly By byShortDescription = By.XPath("//input[@name='pmpass_shortdescription']");
        private readonly By byDefaultPeriod = By.XPath("//input[@name='pmpass_defaultperiod']");
        private static readonly By byAskCrossRefAtPurchase = By.XPath("//input[starts-with(@id, 'pmpass_askforcrossreferenceduringprint')]/..");

        public void AskCrossReferenceCheckClick()
        {
            Button btn = new Button(byAskCrossRefAtPurchase);
            btn.Click();
        }

        public void SetDefaultPeriod(int defaultPeriod)
        {
            Textbox txt = new Textbox(byDefaultPeriod);
            txt.SetText(defaultPeriod.ToString(), Textbox.MaskType.Numeric);

        }

        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetShortDescription(string value)
        {
            Textbox txt = new Textbox(byShortDescription);
            txt.SetText(value);
        }

        public void SetPassCode(string value)
        {
            Textbox txt = new Textbox(byPassCode);
            txt.SetText(value);
        }

        public override void SaveButtonClick()
        {
            By bySaveButton = By.XPath("//button[@title='Save']");
            Button btn = new Button(bySaveButton);
            btn.Click();
        }

        public bool ShortDescriptionEnabled
        {
            get
            {
                Textbox txt = new Textbox(byShortDescription);
                return txt.Enabled;
            }
        }

        public void FeesTabClick()
        {
            By by = By.XPath("//a[text()='Fees']");
            Element ele = new Element(by);
            ele.Click();
        }

        

        public Table FeeDataGrid => new Table(By.XPath("//table[starts-with(@id, 'pmpassupdate_feedatagrid')]/tbody"));

        public string GetFeeDescription(int rowIndex)
        {
            return FeeDataGrid.GetValueFromRowColumn(rowIndex, "safee_description");
        }

        public string GetFeeAmount(int rowIndex)
        {
            return FeeDataGrid.GetValueFromRowColumn(rowIndex, "safee_amount");
        }

    }
}
