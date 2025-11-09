using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleHousehold
    {
        private static InquiryModuleHousehold instance;

        private static readonly By byTransactionHistory =
            By.XPath("//button[starts-with(@id, 'globalsaleslookup_buttongrouptranshistory')]");
        private static readonly By byInventoryHistory =
            By.XPath("//button[@title='Inventory']");
        private static readonly By byCodeColumnValue = By.XPath("//td[@data-property = 'sadetail_filelinkcode1']/div");
        private static readonly By byDataTable =
            By.XPath("//table[starts-with(@id, 'psinventoryhhsadetailinquiry_datagrid')]");
        private static readonly By byDataTableSecond = By.XPath("//table[starts-with(@id, 'globalsaleslookup_hhdatagridbyhhlastname')]");
        private static readonly By byActivtyDetailDataTable =
            By.XPath("//table[starts-with(@id, 'arsectionhhsadetailinquiry_datagrid')]");
        private static readonly By byServiceItemButton =
            By.XPath("//button[starts-with(@id, 'globalsaleslookup_buttoninquirypss')]");
        private InquiryModuleHousehold()
        {

        }

        public static InquiryModuleHousehold Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleHousehold();
                }

                return instance;
            }
        }

        public Table DataTable
        {
            get
            {
                Table wip;
                try
                {
                    wip = new Table(byDataTable);
                    wip.GetWebElement(); // force seeking the table
                }
                catch (NoSuchElementException) // for whatever reason, the identifier on inquiry screen can be different dependingon what preceeded the rest run.
                {
                    wip = new Table(byDataTableSecond);

                }

                return wip;
            }
        }

        public void ClickLockerHistory()
        {
            By by = By.XPath("//button[@title='Lockers']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ClickCourtHistory()
        {
            By by = By.XPath("//button[@title='Courts']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ClickTicketHistory()
        {
            By by = By.XPath("//button[starts-with(@id, 'globalsaleslookup_buttoninquirypst')]");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ClickServiceItemHistory()
        {
            Button btn = new Button(byServiceItemButton);
            btn.Click();
        }

        public void ClickTransactionHistory()
        {
            Button btn = new Button(byTransactionHistory);
            btn.Click();
        }

        public void ClickRentalsHistoryMenu()
        {
            By by = By.XPath("//button[@title='Rentals']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ClickInventoryHistory()
        {
            Button btn = new Button(byInventoryHistory);
            btn.Click();
        }

        public void ClickTransactionHistoryMenu()
        {
            By by = By.XPath("//button[starts-with(@id, 'globalsaleslookup_buttoninquiryhhtransactions')]");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ClickTrainerHistoryMenu()
        {
            By by = By.XPath("//button[@title='Trainers']");
            Button btn = new Button(by);
            btn.Click();
        }
        public void ClickPassesHistoryMenu()
        {
            By by = By.XPath("//button[starts-with(@id, 'globalsaleslookup_buttoninquirypm')]");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ClickFacilityHistoryMenu()
        {
            By by = By.XPath("//button[@title='Facilities']");
            Button btn = new Button(by);
            btn.Click();
        }
        public void ClickActivitiesHistory()
        {
            By by = By.XPath("//button[@title='Activities']");
            Button btn = new Button(by);
            btn.Click();
        }

        /// <summary>  Determines existence in data grid by the Item Code without filtering first.</summary>
        /// <param name="code">The code.</param>
        /// <returns>
        ///   <c>true</c> if [is exists by all codes] [the specified code]; otherwise, <c>false</c>.</returns>
        public bool IsExistsByAllCodes(string code)
        {
            Elements columns = new Elements(DataTable, byCodeColumnValue);
            foreach (Element column in columns)
            {
                if (column.Text == code)
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsActivityHistoryExistsByAllCodes(string code)
        {
            Table actHist = new Table(byActivtyDetailDataTable);
            Elements columns = new Elements(actHist, byCodeColumnValue);
            foreach (Element column in columns)
            {
                if (column.Text == code)
                {
                    return true;
                }
            }

            return false;
        }


    }
}
