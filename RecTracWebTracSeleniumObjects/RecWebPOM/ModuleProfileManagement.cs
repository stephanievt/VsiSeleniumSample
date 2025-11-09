using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    class ModuleProfileManagement : ModuleCommon, IModule
    {

        private readonly By byDataTable = By.XPath("//table[starts-with(@id, 'saprofilemain_datagrid')]");
        private readonly By byFilter = By.XPath("//input[contains(@name,'filter_saprofile_recordcode')]");
        private readonly By byProfileDescription = By.XPath("//td[@data-property='saprofile_description']");
        private readonly By byFilterSelect = By.XPath("//select[contains(@name, 'filterby_saprofile_recordcode')]");
        private readonly By byProfileCode = By.XPath("//td[@data-property='saprofile_recordcode']");


        public Table DataGrid => new Table(byDataTable);


        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;

        public void DoPrimaryFilter(string value)
        {
            SetProfileCodeFilter(value);
        }

        public string GetChangedText()
        {
            return GetDescription();
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);
            Table table = new Table(byDataTable);
            bool exists = table.IsItemExists(byProfileCode, code);
            if (exists)
            {
                // select the row
                table.SelectRow(1);
            }
            return exists;
        }

        public void SetProfileCodeFilter(string value)
        {
            FilterType filter = new FilterType(byFilterSelect);
            filter.SelectOption("Equals");
            Textbox txt = new Textbox(byFilter);
            txt.SetText(value, Textbox.KeyToPress.Tab);
        }

        public string GetDescription()
        {
            Element ele = new Element(byProfileDescription);
            return ele.Text;
        }
    }
}
