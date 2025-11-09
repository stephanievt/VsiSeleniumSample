using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModulePermissionCodeManagement : ModuleCommon, IModule
    {

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'sapermissioncodemain_datagrid')]"));

        public void DoPrimaryFilter(string value)
        {
            SetRecordCodeFilter(value);
        }

        public void SetRecordCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sapermissioncode_recordcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            return GetDescription();
        }

        public string GetDescription()
        {
            By by = By.XPath(".//td[@data-property='sapermissioncode_description']/div");
            Element ele = new Element(DataGrid, by);
            return ele.Text;
        }

        public bool IsExists(string code)
        {

            DoPrimaryFilter(code);
            By byColumnsForSection = By.XPath("//td[@data-property='sapermissioncode_recordcode']/div");
            return DataGrid.IsItemExists(byColumnsForSection, code);
        }

            }
}
