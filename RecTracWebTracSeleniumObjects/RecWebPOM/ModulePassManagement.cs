using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModulePassManagement : ModuleCommon, IModule
    {

        private static readonly By byPassDataTable = By.XPath("//table[starts-with(@id, 'pmpassmain_datagrid')]");
        private static readonly By byPassCodeFilterType = By.XPath("//select[contains(@name, 'filterby_pmpass_passcode')]");
        private static readonly By byPassCodeFilter = By.XPath("//input[contains(@name,'filter_pmpass_passcode')]");
        private static readonly By byShortDescription = By.XPath("//td[@data-property='pmpass_shortdescription']/div"); // get the div within the cell for the text
        private static readonly By byButtonDailyPassAdd = By.XPath("//button[@title='Add Daily Pass Code']");
        private static readonly By byButtonMemberPassAdd = By.XPath("//button[@title='Add Membership Pass Code']");

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public Table DataGrid => new Table(byPassDataTable);
        public void DoPrimaryFilter(string value)
        {
            SetPassCodeFilter(value);
        }

        public static void SetPassCodeFilter(string value)
        {
            FilterType filterType = new FilterType(byPassCodeFilterType);
            filterType.SelectOption("Equals");
            Textbox txtActivityCodeFilter = new Textbox(byPassCodeFilter);
            txtActivityCodeFilter.SetText(value, Textbox.KeyToPress.Enter);

        }
        public string GetChangedText()
        {
            return GetShortDescription();
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);

            Table table = new Table(byPassDataTable);
            By byColumnsForSection = By.XPath("//td[@data-property='pmpass_passcode']/div");
            return table.IsItemExists(byColumnsForSection, code);
        }

        public string GetShortDescription()
        {
            Element ele = new Element(byShortDescription);
            return ele.Text;
        }

        public void AddDailyPassButtonClick()
        {
            Button btn = new Button(byButtonDailyPassAdd);
            btn.Click();
        }

        public void AddMembershipPassButtonClick()
        {
            Button btn = new Button(byButtonMemberPassAdd);
            btn.Click();
        }
    }
}
