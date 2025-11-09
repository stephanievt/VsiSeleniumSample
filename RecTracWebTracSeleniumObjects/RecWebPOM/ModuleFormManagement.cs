using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleFormManagement : ModuleCommon, IModule
    {
        private readonly By byDataGrid = By.XPath("//table[starts-with(@id, 'saformmain_datagri')]");

        public Table DataGrid => new Table(byDataGrid);

        public void DoPrimaryFilter(string value)
        {
            SetRecordCodeFilter(value);
        }

        public void SetRecordCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_saform_recordcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            return GetShortDescription();
        }

        public string GetShortDescription()
        {
            By by = By.XPath("//td[@data-property='saform_shortdescription']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public bool IsExists(string code)
        {
            SetRecordCodeFilter(code);
            int rowCount = DataGrid.RowCount;
            if (rowCount == 1)
            {
                DataGrid.SelectRow(1);
                return true;
            }
            return false;
        }

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
    }
}
