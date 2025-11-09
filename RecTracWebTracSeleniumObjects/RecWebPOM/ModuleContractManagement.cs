using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleContractManagement : ModuleCommon, IModule
    {
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'sacontractmain_datagrid')]"));
        public void DoPrimaryFilter(string value)
        {
            DoContractCodeFilter(value);
        }

        public string GetChangedText()
        {
            return ShortText;
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);

            By byColumnsForSection = By.XPath(".//td[@data-property='sacontract_contractcode']/div");
            return DataGrid.IsItemExists(byColumnsForSection, code);
        }

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;

        public void DoContractCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sacontract_contractcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string ShortText
        {
            get
            {
                By by = By.XPath("//td[@data-property='sacontract_shortdescription']/div");
                Element ele = new Element(by);
                return ele.Text;
            }
        }
    }
}
