using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleMaintracFacility : ModuleCommon, IModule
    {
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'mtfacilitymain_datagrid')]"));

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public void DoPrimaryFilter(string value)
        {
            SetFacilityCodeFilter(value);
        }

        public void SetFacilityCodeFilter(string value)
        {
            
            By by = By.XPath("//input[contains(@name, 'filter_mtfacility_facilitycode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            return GetDescription();
        }

        public string GetDescription()
        {
            By by = By.XPath("//td[@data-property='mtfacility_description']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public bool IsExists(string code)
        {
            By byCellToSearch = By.XPath("//td[@data-property='mtfacility_facilitycode']");
            SetFacilityCodeFilter(code);
            return DataGrid.IsItemExists(byCellToSearch, code);

        }
    }
}
