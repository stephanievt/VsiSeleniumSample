using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleRentalItem : ModuleCommon, IModule
    {
        
        //finders
        private readonly By byDataTable = By.XPath("//table[starts-with(@id, 'rnrentalitemmain_datagrid')]");
        private readonly By byRentalItemFilter = By.XPath("//input[contains(@name,'filter_rnrentalitem_rentalitemcode')]");
        private readonly By byRentalItemCell = By.XPath("//td[@data-property='rnrentalitem_rentalitemcode']");
        private readonly By byShortDescription = By.XPath("//td[@data-property='rnrentalitem_shortdescription']/div"); // get the div within the cell for the text
        private readonly By byRentalItemFilterSelect = By.XPath("//select[contains(@name, 'filterby_rnrentalitem_rentalitemcode')]");


        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public Table DataGrid => new Table(byDataTable);

        public void DoPrimaryFilter(string value)
        {
            SetRentalItemFilter(value);
        }

        public string GetChangedText()
        {
            return GetShortDescription;
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);
            Table table = new Table(byDataTable);
            bool exists = table.IsItemExists(byRentalItemCell, code);
            if (exists)
            {
                // select the row
                table.SelectRow(1);
            }
            return exists;
        }

        public void SetRentalItemFilter(string rentalItem)
        {
            FilterType filter = new FilterType(byRentalItemFilterSelect);
            filter.SelectOption("Equals");
            Textbox txt = new Textbox(byRentalItemFilter);
            txt.SetText(rentalItem, Textbox.KeyToPress.Tab);

        }

        public string GetShortDescription
        {
            get
            {
                Element lbl = new Element(byShortDescription);
                return lbl.Text;
            }
        }

    }
}