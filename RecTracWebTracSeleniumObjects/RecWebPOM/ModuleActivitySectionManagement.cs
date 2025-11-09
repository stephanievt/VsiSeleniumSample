using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleActivitySectionManagement : ModuleCommon, IModule
    {

        // By objects for finding elements on page.
        private static readonly By byDataTable = By.XPath("//table[starts-with(@id, 'arsectionmain_datagrid')]");
        private static readonly By bySectionCodeFilter = By.XPath("//input[contains(@name,'filter_arsection_section')]");
        private static readonly By byShortDescription = By.XPath("//td[@data-property='arsection_shortdescription']/div"); // get the div within the cell for the text
        private static readonly By bySectionFilterType = By.XPath("//select[contains(@name,'filterby_arsection_section')]");


        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;

        public Table DataGrid => new Table(byDataTable);

        public void DoPrimaryFilter(string value)
        {
            SetSectionFilter(value);
        }

        public string GetChangedText()
        {
            return GetShortDescription();
        }

        public bool IsExists(string code)
        {
            SetSectionFilter(code);

            Table table = new Table(byDataTable);
            By byColumnsForSection = By.XPath("//td[@data-property='arsection_section']/div");
            return table.IsItemExists(byColumnsForSection, code);

        }

        public void SetSectionFilter(string value)
        {
            // Whoooo weeeeee selenium is fast. So fast, that though the text box can report clickable
            // and the entry still gets mucked up.
            Thread.Sleep(GenericConstantHelper.MediumTimeout);

            FilterType filterType = new FilterType(bySectionFilterType);
            filterType.SelectOption(RectracDomStringConstants.FilterEquals);

            Textbox txt = new Textbox(bySectionCodeFilter);
            txt.SetText(value);
            txt.GetWebElement().SendKeys(Keys.Tab);
        }

        public string GetShortDescription()
        {
            Element lbl = new Element(byShortDescription);
            return lbl.Text;
        }


    }
}
