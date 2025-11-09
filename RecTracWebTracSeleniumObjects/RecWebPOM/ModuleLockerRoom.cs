using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleLockerRoom : ModuleCommon, IModule
    {

        private static readonly By byLockerRoomDataTable = By.XPath("//table[starts-with(@id, 'lklockerroommain_datagrid')]");
        private static readonly By byLockerRoomCodeFilterType = By.XPath("//select[contains(@name, 'lklockerroommain_datagrid')]");
        private static readonly By byLockerRoomCodeFilter = By.XPath("//input[contains(@name,'lklockerroommain_datagrid')]");
        private static readonly By byShortDescription = By.XPath("//td[@data-property='lklockerroom_shortdescription']/div"); // get the div within the cell for the text

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public Table DataGrid => new Table(byLockerRoomDataTable);
        public void DoPrimaryFilter(string value)
        {
            SetLockerRoomFilter(value);
        }

        public string GetChangedText()
        {
            return GetShortDescription();
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);


            Table table = new Table(byLockerRoomDataTable);
            By byColumnsForSection = By.XPath("//td[@data-property='lklockerroom_lockerroom']/div");
            return table.IsItemExists(byColumnsForSection, code);
        }

        public void SetLockerRoomFilter(string value)
        {
            FilterType filterType = new FilterType(byLockerRoomCodeFilterType);
            filterType.SelectOption("Equals");
            Textbox txtActivityCodeFilter = new Textbox(byLockerRoomCodeFilter);
            txtActivityCodeFilter.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetShortDescription()
        {
            Element ele = new Element(byShortDescription);
            return ele.Text;
        }

        public void SelectFirstRow()
        {
            Table tbl = new Table(byLockerRoomDataTable);
            tbl.SelectRow(1);
        }

        public void LockerManagementButtonClick()
        {
            By by = By.XPath("//button[@title='Locker Management']");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
