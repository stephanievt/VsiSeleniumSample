using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public partial class GlobalSalesPageMain
    {
        public struct Cart
        {
            public string Description { get; set; }
            public string FirstName { get; set; }
            public string TotalAmount { get; set; }

            public string TotalDue { get; set; }
        
        }
    }

    public class GlobalSalesCart
    {
        private static GlobalSalesCart instance;

        private GlobalSalesCart()
        {
        }

        public Table CartTable
        {
            get
            {
                By byContainingDiv = By.XPath("//h4[text()='Shopping Cart']/following-sibling::div");
                Element eleContainingDiv = new Element(byContainingDiv);
                By byTable = By.XPath(".//table[@class='datagrid hasDatagrid']/tbody");
                Table table = new Table(eleContainingDiv, byTable);
                return table;
            }
        }

        public void CartOptionsClick()
        {
            By by = By.XPath("//button[contains(@id, 'buttongroupcartoptions')]");
            Button btn = new Button(by);
            btn.Click();
        }

        public void SetContractClick()
        {
            By by = By.XPath("//button[@title='Set Contract']");
            Button btn = new Button(by);
            btn.Refresh();
            btn.Click();
        }

        public void ChangeFromCartClick()
        {
            By by = By.XPath("//button[@title='Change From Cart']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void UpdateFeesFromCartClick()
        {
            By by = By.XPath("//button[contains(@id, 'buttonupdatefeesfromcart')]");
            Button btn = new Button(by);
            btn.Click();
        }


        public static GlobalSalesCart Instance

        {
            get
            {
                Thread.Sleep(GenericConstantHelper.LongTimeout); // It can take the page time to paint even when selenium thinks it is loaded.
                if (instance == null)
                {
                    instance = new GlobalSalesCart();
                    
                }

                return instance;
            }
        }

        // Total amount from bottom (total) of all items in cart
        public string TotalAmount
        {
            get
            {
                By by = By.XPath("//th[@aria-label='Total Amount']/span[2]");
                Element ele = new Element(by);
                return ele.Text;
            }
        }

        // Total due from bottom (total) of all items in cart
        public string TotalDue
        {
            get
            {
                By by = By.XPath("//th[@aria-label='Total Due']/span[2]");
                Element ele = new Element(by);
                return ele.Text;
            }
        }

        public RecTracCartItems AllCartItemsWithBeginDateFromOptions
        {
            get

            {
                By byTotalDue = By.XPath(".//td[@data-property='sadetail_totaldue2']/div/span");
                By byTotalAmount = By.XPath(".//td[@data-property='sadetail_totalamount']/div/span");
                By byDescription = By.XPath(".//td[@data-property='sadetail_description']/div");
                By byFirstName = By.XPath(".//td[@data-property='sadetail_firstname']/div");
                By byPreviousPaid = By.XPath(".//td[@data-property='sadetail_previouspaid']/div/span");
                By bySelectable = By.XPath(".//input");
                RecTracCartItems items = new RecTracCartItems();
                foreach (var row in CartTable.Rows)
                {
                    RecTracCartItem item = new RecTracCartItem();
                    item.Description = new Element(row, byDescription).Text;
                    item.FirstName = new Element(row, byFirstName).Text;
                    item.TotalDue = new Element(row, byTotalDue).Text;
                    item.TotalAmount = new Element(row, byTotalAmount).Text;
                    item.PreviousPaid = new Element(row, byPreviousPaid).Text;
                    item.ClickableSelect = new Element(row, bySelectable);
                    item.ClickableSelect.Click();
                    CartOptionsClick();
                    ChangeFromCartClick();
                    GlobalSalesCartChangeDialog chgDlg = new GlobalSalesCartChangeDialog();
                    item.BeginDate = chgDlg.BeginDate;
                    chgDlg.CancelClick();
                    item.ClickableSelect.Refresh();
                    item.ClickableSelect.Click();

                    items.Add(item);
                }

                return items;
            }
        }

        public RecTracCartItems AllCartItems
        {
            get

            {
                By byTotalDue = By.XPath(".//td[@data-property='sadetail_totaldue2']/div/span");
                By byTotalAmount = By.XPath(".//td[@data-property='sadetail_totalamount']/div/span");
                By byDescription = By.XPath(".//td[@data-property='sadetail_description']/div");
                By byFirstName = By.XPath(".//td[@data-property='sadetail_firstname']/div");
                By byPreviousPaid = By.XPath(".//td[@data-property='sadetail_previouspaid']/div/span");
                By bySelectable = By.XPath(".//input");
                RecTracCartItems items = new RecTracCartItems();
                foreach (var row in CartTable.Rows)
                {
                    RecTracCartItem item = new RecTracCartItem();
                    item.Description = new Element(row, byDescription).Text;
                    item.FirstName = new Element(row, byFirstName).Text;
                    item.TotalDue = new Element(row, byTotalDue).Text;
                    item.TotalAmount = new Element(row, byTotalAmount).Text;
                    item.PreviousPaid = new Element(row, byPreviousPaid).Text;
                    item.ClickableSelect = new Element(row, bySelectable);
                    item.ClickableSelect.Click();

                    items.Add(item);
                }

                return items;
            }
        }
    }
}