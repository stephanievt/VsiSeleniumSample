using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleFacilityManagement : ModuleCommon, IModule
    {

        private static readonly By byFacilityDataTable = By.XPath("//table[starts-with(@id, 'frfacilitymain_datagrid')]");
        private static readonly By byFacilityCodeFilterType = By.XPath("//select[contains(@name, 'filterby_frfacility_facilitycod')]");
        private static readonly By byFaciltyCodeFilter = By.XPath("//input[contains(@name,'filter_frfacility_facilitycode')]");
        private static readonly By byShortDescription = By.XPath("//td[@data-property='frfacility_shortdescription']/div"); // get the div within the cell for the text
        private static readonly By byFacilityClassFilter =
            By.XPath("//input[contains(@name, 'filter_frfacility_facilityclass')]");
        private static readonly By byFacilityLocationFilter = By.XPath("//input[contains(@name, 'filter_frfacility_facilitylocation')]");


        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;

        public Table DataGrid => new Table(byFacilityDataTable);

        public void DoPrimaryFilter(string value)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            SetFacilityCodeFilter(value);
            if (DataGrid.RowCount > 0)
            {
                DataGrid.SelectRow(1);
            }
        }

        public string GetChangedText()
        {
            return GetShortDescription();
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);


            Table table = new Table(byFacilityDataTable);
            By byColumnsForSection = By.XPath("//td[@data-property='frfacility_facilitycode']/div");
            return table.IsItemExists(byColumnsForSection, code);
        }

        public bool IsExists(FacilityInfo facility)
        {
            SetFacilityClassificationFilter(facility.FacilityClassification);
            SetFacilityLocationFilter(facility.FacilityLocation);
            SetFacilityCodeFilter(facility.FacilityCode);

            Table table = new Table(byFacilityDataTable);
            By byColumnsForSection = By.XPath("//td[@data-property='frfacility_facilitycode']/div");
            return table.IsItemExists(byColumnsForSection, facility.FacilityCode);
        }

        public void SetFacilityClassificationFilter(string value)
        {
            Textbox txt = new Textbox(byFacilityClassFilter);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public void SetFacilityLocationFilter(string value)
        {
            Textbox txt = new Textbox(byFacilityLocationFilter);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public void SetFacilityCodeFilter(string value)
        {
            FilterType filterType = new FilterType(byFacilityCodeFilterType);
            filterType.SelectOption("Equals");
            Textbox txtActivityCodeFilter = new Textbox(byFaciltyCodeFilter);
            txtActivityCodeFilter.SetText(value, Textbox.KeyToPress.Enter);

        }

        public string GetShortDescription()
        {
            Element lbl = new Element(byShortDescription);
            return lbl.Text;
        }
    }
}
