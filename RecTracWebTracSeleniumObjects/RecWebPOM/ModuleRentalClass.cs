using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleRentalClass : ModuleCommon, IModule
    {

        //finders
        private readonly By byDataTable = By.XPath("//table[starts-with(@id, 'rnrentalclassmain_datagrid')]");
        private readonly By byRentalClassFilter = By.XPath("//input[contains(@name,'filter_rnrentalclass_rentalclass')]");
        private readonly By byRentalClassCell = By.XPath("//td[@data-property='rnrentalclass_rentalclass']");
        private readonly By byShortDescription = By.XPath("//td[@data-property='rnrentalclass_shortdescription']/div"); // get the div within the cell for the text
        private readonly By byRentalClassFilterSelect = By.XPath("//select[contains(@name, 'filterby_rnrentalclass_rentalclass')]");

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public Table DataGrid => new Table(byDataTable);

        public void DoPrimaryFilter(string value)
        {
            SetRentalClassFilter(value);
        }

        public string GetChangedText()
        {
            return GetShortDescription;
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);
            Table table = new Table(byDataTable);
            bool exists = table.IsItemExists(byRentalClassCell, code);
            if (exists)
            {
                // select the row
                table.SelectRow(1);
            }
            return exists;
        }

        public void SetRentalClassFilter(string rentalClass)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            FilterType filter = new FilterType(byRentalClassFilterSelect);
            filter.SelectOption("Equals");
            Textbox txt = new Textbox(byRentalClassFilter);
            txt.SetText(rentalClass, Textbox.KeyToPress.Tab);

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