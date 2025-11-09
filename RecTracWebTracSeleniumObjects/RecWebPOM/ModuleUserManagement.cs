using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleUserManagement
    {

        private readonly By byDataTable = By.XPath("//table[starts-with(@id, 'sasecurityfilemain_datagrid')]");
        private readonly By byUserNameFilter = By.XPath("//input[contains(@name,'filter_sasecurityfile_username')]");
        private readonly By byUserNameFilterSelect = By.XPath("//select[contains(@name, 'filterby_sasecurityfile_username')]");
        private readonly By byUserNameCell = By.XPath("//td[@data-property='sasecurityfile_username']/div"); // get the div within the cell for the text

        public bool IsExists(string code)
        {
            SetUserNameFilter(code);
            Table table = new Table(byDataTable);
            bool exists = table.IsItemExists(byUserNameCell, code);
            if (exists)
            {
                // select the wro
                table.SelectRow(1);
            }
            return exists;
        }

        public void SetUserNameFilter(string value)
        {
            FilterType filter = new FilterType(byUserNameFilterSelect);
            filter.SelectOption("Equals");
            Textbox txt = new Textbox(byUserNameFilter);
            txt.SetText(value, Textbox.KeyToPress.Tab);
        }
    }
}
