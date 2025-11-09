using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleTripManagement : ModuleCommon, IModule
    {

        private readonly By byDataTable = By.XPath("//table[starts-with(@id, 'tptripmain_datagrid')]");
        private readonly By byTripCodeFilterSelect = By.XPath("//select[contains(@name, 'filterby_tptrip_tripcode')]");
        private readonly By byTripCodeFilterText = By.XPath("//input[contains(@name,'filter_tptrip_tripcode')]");
        private readonly By byTripCodeCell = By.XPath("//td[@data-property='tptrip_tripcode']/div"); // get the div within the cell for the text


        public Table DataGrid => new Table(byDataTable);

        public void SetTripCodeFilter(string value)
        {
            FilterType filter = new FilterType(byTripCodeFilterSelect);
            filter.SelectOption("Equals");
            Textbox txt = new Textbox(byTripCodeFilterText);
            txt.SetText(value, Textbox.KeyToPress.Tab);
        }

        public void DoPrimaryFilter(string value)
        {
            SetTripCodeFilter(value);
        }

        public string GetChangedText()
        {
            return GetShortDescription();

        }

        public string GetShortDescription()
        {
            Element lbl = new Element(byTripCodeCell);
            return lbl.Text;
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);
            Table table = new Table(byDataTable);
            bool exists = table.IsItemExists(byTripCodeCell, code);
            if (exists)
            {
                // select the wro
                table.SelectRow(1);
            }
            return exists;
        }

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
    }
}
