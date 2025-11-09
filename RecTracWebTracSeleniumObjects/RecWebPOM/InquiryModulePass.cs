using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModulePass
    {
        public static InquiryModulePass instance;
        
        private readonly By byDetailButton = By.XPath("//button[@title='Detail']");
        private readonly By byHistoryButton = By.XPath("//button[@title='History']");
        private readonly By byAllHistoryButton = By.XPath("//button[@title='All History']");
        private readonly By byIncomeExpenseButton = By.XPath("//button[@title='Income/Expense']");
        private readonly By byAllVisitsButton = By.XPath("//button[@title='All Visits']");



        private InquiryModulePass()
        {

        }

        public static InquiryModulePass Instance
        {
            get
            {
                if(instance == null)
                {
                    instance = new InquiryModulePass();
                }

                return instance;
            }
        }

        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'pmpassinquiry_datagrid')]/tbody"));

        public void SetCodeFilter(string code)
        {
            By by = By.XPath("//input[contains(@name, 'filter_pmpass_passcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(code, Textbox.KeyToPress.Enter);
        }

        public bool IsExists(string code)
        {
            SetCodeFilter(code);
            if (DataGrid.RowCount == 1)
            {
                DataGrid.SelectRow(0);
                return true;
            }
            return false;
        }

        public void DetailButtonClick()
        {
            Button btn = new Button(byDetailButton);
            btn.Click();
        }

        public void HistoryButtonClick()
        {
            Button btn = new Button(byHistoryButton);
            btn.Click();
        }

        public void AllVisitsButtonClick()
        {
            Button btn = new Button(byAllVisitsButton);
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

        public bool AllHistoryButtonEnabled
        {
            get
            {
                Button btn = new Button(byAllHistoryButton);
                return btn.Enabled;

            }
        }

        public bool IncomeExpenseButtonEnabled
        {
            get
            {
                Button btn = new Button(byIncomeExpenseButton);
                return btn.Enabled;
            }
        }

        public bool AllVisitsButtonEnabled
        {
            get
            {
                Button btn = new Button(byAllVisitsButton);
                return btn.Enabled;
            }
        }

        public bool AllButtonsEnabled
        {
            get
            {
                if (DetailButtonEnabled && HistoryButtonEnabled && AllHistoryButtonEnabled &&
                    AllVisitsButtonEnabled & IncomeExpenseButtonEnabled)
                {
                    return true;
                }

                return false;
            }
        }
    }
}
