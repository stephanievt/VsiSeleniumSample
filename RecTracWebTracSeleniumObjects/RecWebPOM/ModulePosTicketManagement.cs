using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModulePosTicketManagement : ModuleCommon, IModule
    {
        private static readonly By byTicketCodeFilter = By.XPath("//input[contains(@name,'filter_psticketmain_ticketcode')]");
        private static readonly By byTicketDataTable = By.XPath("//table[starts-with(@id, 'psticketmainmain_datagrid')]");
        private static readonly By byCellTicketCode = By.XPath("//td[@data-property='psticketmain_ticketcode']");
        private static readonly By byShortDescription = By.XPath("//td[@data-property='psticketmain_shortdescription']/div"); // get the div within the cell for the text
        private static readonly By byTicketCodeFilterType = By.XPath("//select[contains(@name,'filterby_psticketmain_ticketcode')]");

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public static void SetTicketCodeFilter(string ticketCode)
        {
            FilterType filterType = new FilterType(byTicketCodeFilterType);
            filterType.SelectOption(RectracDomStringConstants.FilterEquals);

            Textbox txtFilterCode = new Textbox(byTicketCodeFilter);
            txtFilterCode.SetText(ticketCode, Textbox.KeyToPress.Enter);

        }

        public static string GetShortDescription
        {
            get
            {
                Element lbl = new Element(byShortDescription);
                return lbl.Text;
            }
        }

        public static int TicketCount
        {
            get
            {
                Table table = new Table(byTicketDataTable);
                return table.RowCount;
            }
        }


        public Table DataGrid
        {
            get
            {
                return new Table(byTicketDataTable);
            }
        }

        public bool IsExists(string code)
        {

            SetTicketCodeFilter(code);
            Table table = new Table(byTicketDataTable);
            return table.IsItemExists(byCellTicketCode, code);

        }

        public void DoPrimaryFilter(string value)
        {
            SetTicketCodeFilter(value);
        }

        public string GetChangedText()
        {
            return GetShortDescription;
        }

    }
}
