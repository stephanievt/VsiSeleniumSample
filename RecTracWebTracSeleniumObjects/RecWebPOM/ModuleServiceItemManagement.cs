using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleServiceItemManagement : ModuleCommon, IModule
    {
        private readonly By byDataTable = By.XPath("//table[starts-with(@id, 'psserviceitemmain_datagrid')]");
        private readonly By byItemCode = By.XPath("//td[@data-property='psserviceitem_serviceitem']");

        public Table DataGrid => new Table(byDataTable);

        public void SetItemCodeFilter(string value)
        {
            
            By byFilterBox = By.XPath("//input[contains(@name, 'filter_psserviceitem_serviceitem')]");
            Textbox txt = new Textbox(byFilterBox);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public void DoPrimaryFilter(string value)
        {
            SetItemCodeFilter(value);
        }

        public string GetChangedText()
        {
            return GetShortDescription();
        }

        public string GetShortDescription()
        {
            By by = By.XPath("//td[@data-property='psserviceitem_shortdescription']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);
            Table table = new Table(byDataTable);
            bool exists = table.IsItemExists(byItemCode, code);
            if (exists)
            {
                // select the row
                table.SelectRow(1);
            }
            return exists;
        }


        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
    }
}
