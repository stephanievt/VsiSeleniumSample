using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleGolfCourse : ModuleCommon, IModule
    {
        private readonly By byDatagrid = By.CssSelector("table[id^=grcoursemain_datagrid_]");
        private readonly By byNameCell = By.CssSelector("td[data-property='grcourse_name'] div");
        private readonly By byNameFilter = By.CssSelector("input[name*=_filter_grcourse_name]");
        private readonly By byTeeDesc1Cell = By.CssSelector("td[data-property='grcourse_teedescription1'] div");

        public Table DataGrid => new Table(byDatagrid);

        public bool DefaultCheckChangeBehavior => false;

        public string DefaultChangedText => "This is a tee description name";

        public void DoPrimaryFilter(string value)
        {
            SetNameFilter(value);
        }

        public string GetChangedText()
        {
            return new Element(byTeeDesc1Cell).Text;
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);
            bool exists = DataGrid.IsItemExists(byNameCell, code);
            if (exists)
            {
                DataGrid.SelectRow(1);
            }
            return exists;
        }

        public void SetNameFilter(string value)
        {
            new Textbox(byNameFilter).SetText(value);
        }

    }
}
