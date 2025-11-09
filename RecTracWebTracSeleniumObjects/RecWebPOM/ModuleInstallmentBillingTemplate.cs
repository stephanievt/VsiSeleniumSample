using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleInstallmentBillingTemplate : ModuleCommon, IModule
    {
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'sabillingtemplatemain_datagrid')]"));


        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;

        public void DoPrimaryFilter(string value)
        {
            SetCodeFilter(value);
        }

        public void SetCodeFilter(string code)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sabillingtemplate_installmentbillingcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(code, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            return GetDescription();
        }

        public string GetDescription()
        {
            By byShortDescription = By.XPath(".//td[@data-property='sabillingtemplate_description']/div"); // get the div within the cell for the text
            Element ele = new Element(byShortDescription);
            return ele.Text;
        }

        public bool IsExists(string code)
        {
            SetCodeFilter(code);
            int rowCount = DataGrid.RowCount;
            if (rowCount == 1)
            {
                DataGrid.SelectRow(1);
                return true;
            }
            return false;
        }
    }
}
