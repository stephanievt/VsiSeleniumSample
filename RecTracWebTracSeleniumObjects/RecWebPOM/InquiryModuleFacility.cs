using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleFacility
    {
        private static InquiryModuleFacility instance;

        private readonly By byHistoryButton = By.XPath("//button[@title='History']");
        private readonly By byAllHistoryButton = By.XPath("//button[@title='All History']");
        private readonly By byIncomeExpenseButton = By.XPath("//button[@title='Income/Expense']");
        
        private InquiryModuleFacility()
        {

        }

        public static InquiryModuleFacility Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleFacility();
                }

                return instance;
            }
        }

        public Table DataTable
        {
            get
            {   By by = By.XPath("//table[starts-with(@id, 'frfacilityinquiry_datagrid')]");
                return new Table(by);
            }
        }

        public void SelectFacility(string code)
        {
            if (Exists(code))
            {
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
                DataTable.SelectRow(1);
            }
            else
            {
                throw new ApplicationException("Facility with this Code does not exist");
            }
        }

        public string GetFirstFee()
        {
            By by = By.XPath("//td[@data-property='sadetail_totalamount']/div/span");
            Element ele = new Element(by);
            return ele.Text;
        }

        public bool Exists(string code)
        {
            ModuleFacilityManagement mod = new ModuleFacilityManagement();
            mod.SetFacilityCodeFilter(code);
            if (DataTable.RowCount > 0)
            {
                return true;

            }

            return false;
        }

        public bool IncomeExpenseButtonEnabled
        {
            get
            {
                Element ele = new Element(byIncomeExpenseButton);
                return ele.Enabled;
            }
        }

        public void HistoryButtonClick()
        {
            Button btn = new Button(byHistoryButton);
            btn.Click();
        }
        public void AllHistoryButtonClick()
        {
            Button btn = new Button(byAllHistoryButton);
            btn.Click();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }
    }
}
