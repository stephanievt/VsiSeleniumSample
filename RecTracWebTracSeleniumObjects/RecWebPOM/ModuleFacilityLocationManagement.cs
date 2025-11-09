using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleFacilityLocationManagement : ModuleCommon, IModule
    {
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'frlocationmain_datagrid')]"));

        public void DoPrimaryFilter(string value)
        {
            SetLocationCodeFilter(value);
        }

        public void SetLocationCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_frlocation_facilitylocation')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            return GetName();
        }

        public string GetName()
        {
            By by = By.XPath(".//td[@data-property='frlocation_shortdescription']/div");
            Element ele = new Element(DataGrid, by);
            return ele.Text;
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
    }
}
