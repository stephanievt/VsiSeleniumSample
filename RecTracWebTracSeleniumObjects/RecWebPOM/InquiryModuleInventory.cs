using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleInventory
    {
        private static InquiryModuleInventory instance;

        private InquiryModuleInventory()
        {

        }

        public static InquiryModuleInventory Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleInventory();
                }

                return instance;
            }
        }

        public void SetInventoryCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_psinventory_inventorycode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'psinventoryinquiry_datagrid')]/tbody"));

        public string QtyOnHand(int rowIndex)
        {
            // get row for given index
            Element row = DataTable.Row(rowIndex);
            By byQtyOnHand = By.XPath(".//td[@data-property='psinventory_quantityonhand']/div/span");
            Element ele = new Element(row, byQtyOnHand);
            return ele.Text;
        }
        

        public void DetailButtonClick()
        {
            By by = By.XPath("//button[@title='Detail']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void HistoryButtonClick()
        {
            By by = By.XPath("//button[@title='History']");
            Button btn = new Button(by);
            btn.Click();
        }


    }
}
