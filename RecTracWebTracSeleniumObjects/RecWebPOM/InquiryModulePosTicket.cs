using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModulePosTicket
    {
        private static InquiryModulePosTicket instance;

        private readonly By byDetailButton = By.XPath("//button[@title='Detail']");
        private readonly By byHistoryButton = By.XPath("//button[@title='History']");
        private readonly By byTicketBlockButton = By.XPath("//button[@title='Ticket Block']");
        private readonly By byIncomeExpense = By.XPath("//button[@title='Income/Expense']");
        private readonly By byTicketBlockTab = By.XPath("//a[text()='Ticket Blocks']");

        private InquiryModulePosTicket()
        {

        }

        public static InquiryModulePosTicket Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModulePosTicket();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'psticketmaininquiry_datagrid')]"));

        public void DoTicketCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_psticketmain_ticketcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Tab);
        }

        public bool IsExists(string code)
        {
            DoTicketCodeFilter(code);
            if (DataTable.RowCount >= 1)
            {
                DataTable.SelectRow(1);
                return true;
            }

            return false;
        }

        public void DetailButtonClick()
        {
            Button btn = new Button(byDetailButton);
            btn.Click();
        }

        public bool DetailButtonEnabled
        {
            get
            {
                Button btn = new Button(byDetailButton);
                return btn.Enabled;
            }
        }

        public bool HistoryButtonEnabled
        {
            get
            {
                Button btn = new Button(byHistoryButton);
                return btn.Enabled;
            }

        }

        public bool TicketBlockButtonEnabled 
        {
            get
            {
                Button btn = new Button(byTicketBlockButton);
                return btn.Enabled;
            }
        }

        public bool IncomeExpenseButtonEnabled
        {
            get
            {
                Button btn = new Button(byIncomeExpense);
                return btn.Enabled;
            }
        }

        public bool AllButtonsEnabled
        {
            get
            {
                if (DetailButtonEnabled && HistoryButtonEnabled && TicketBlockButtonEnabled &&
                    IncomeExpenseButtonEnabled)
                {
                    return true;
                }

                return false;
            }
        }

        public void TicketBlockTabClick()
        {
            Element ele = new Element(byTicketBlockTab);
            ele.Click();
        }
    }
}
