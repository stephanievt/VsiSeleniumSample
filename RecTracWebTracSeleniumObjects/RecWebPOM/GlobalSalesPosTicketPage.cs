using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class GlobalSalesPosTicketPage
    {
        public static GlobalSalesPosTicketPage instance;

        private GlobalSalesPosTicketPage()
        {
           
        }

        public static GlobalSalesPosTicketPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesPosTicketPage();
                }

                return instance;
            }
        }


        public void SetServiceItemFilter(string item)
        {
            By by = By.XPath("//input[contains(@name, 'filter_psticketmain_ticketcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(item, Textbox.KeyToPress.Enter);
        }
        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'globalsalesarea_pstdatagrid')]"));

        public void SelectItem(string item)
        {
            SetServiceItemFilter(item);
            DataTable.SelectRow(1);
        }
    }
}
