using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleFacilityClassManagement : ModuleCommon, IModule
    {

        private readonly By byShortDescription = By.XPath(".//td[@data-property='frclass_shortdescription']/div");

        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'frclassmain_datagrid')]"));

        public void DoPrimaryFilter(string value)
        {
            SetFacilityClassFilter(value);
        }

        public string GetShortDesc()
        {
            Element ele = new Element(DataGrid, byShortDescription);
            return ele.Text;
        }

        public string GetChangedText()
        {
            return GetShortDesc();
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);

            if (DataGrid.RowCount == 1)
            {
                return true;
            }

            return false;
        }

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;

        public void SetFacilityClassFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_frclass_facilityclass')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }


    }
}
