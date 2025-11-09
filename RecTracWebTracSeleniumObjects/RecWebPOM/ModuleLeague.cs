using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleLeague : ModuleCommon, IModule
    {
        private static readonly By byCodeCOlumn = By.XPath("//td[@data-property='lsleague_leaguecode']");

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'lsleaguemain_datagrid')]"));

        public void DoPrimaryFilter(string value)
        {
            SetLeagueFilterCode(value);
        }

        public void SetLeagueFilterCode(string code)
        {
            By by = By.XPath("//input[contains(@name, 'filter_lsleague_leaguecode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(code, Textbox.KeyToPress.Enter);
            if (DataGrid.RowCount != 0)
            {
                DataGrid.SelectRow(1);
            }
        }

        public string GetChangedText()
        {
            return GetName();
        }

        public string GetName()
        {
            By by = By.XPath("//td[@data-property='lsleague_longdescription']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);
            bool exists =  DataGrid.IsItemExists(byCodeCOlumn, code);
            if (exists)
            {
                DataGrid.SelectRow(1);
            }

            return exists;
        }
    }
}
