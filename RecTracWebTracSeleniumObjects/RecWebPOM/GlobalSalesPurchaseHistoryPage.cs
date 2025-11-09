using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class GlobalSalesPurchaseHistoryPage
    {
        private static GlobalSalesPurchaseHistoryPage instance;

        private GlobalSalesPurchaseHistoryPage()
        {

        }

        public static GlobalSalesPurchaseHistoryPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesPurchaseHistoryPage();
                }

                return instance;
            }
        }

        public Table DataTable
        {
            get
            {
                // I am no longer convinced there is any value in declaring the BY objects in the class level 
                // for most elements. Trying it out.
                By by = By.XPath("//table[starts-with(@id, 'globalsalesarea_sadetailchangedatagrid')]");
                return new Table(by);
            }
        }

        public void SetStatusFilter(string status)
        {
            
            By byStatusFilter = By.XPath("//select[contains(@name, 'filter_sadetail_recordstatus')]");
            FilterMultiSelect filter = new FilterMultiSelect(byStatusFilter);
            
            filter.SelectSingleItem(status);
          


        }


        public void SetDescriptionFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_description')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }


        public void UpdateFeesButtonClick()
        {
            By by = By.XPath("//button[@title='Update Fees']");
            Button btn = new Button(by);
            btn.Click();

        }

        public void DepositRefundMenuClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'globalsalesarea_buttondepositrefund')]");
            Button btn = new Button(by);
            btn.Click();
        }
        public void UpdateFeesMenuClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'globalsalesarea_feechangebutton')]");
            Button btn = new Button(by);
            btn.Click();
        }
        public void ChangeButtonClick()
        {
            By by = By.XPath("//button[@title='Change']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void CancelButtonClick()
        {
            By by = By.XPath("//button[@title='Cancel']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void CancelMenuClick()
        {
            By by = By.XPath("//button[@title='Cancel Selected Items']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void EnrollFromWaitlistMenuClick()
        {
            Element ele = null;
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath("//button[@title='Enroll from Waitlist']");
            Elements elements = new Elements(by);
            foreach (Element currentElement in elements)
            {
                if (currentElement.Visible)
                {
                    ele = currentElement;
                }
            }

            // ReSharper disable once PossibleNullReferenceException
            ele.Click();
        }

        public void ProcessButtonClick()
        {
            By by = By.XPath("//button[@title='Process']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ChangeTransferMenuClick()
        {
            //Change/Transfer Item
            By by = By.XPath("//button[@title='Change/Transfer Item']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void SetActitivityChangeToInDialog(string value)
        {
            
            By by = By.XPath("//input[@name='globalsaleschange_arcombokey']");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);

        }

        public void SelectiItemToChangeInGrid(string descriptionStart)
        {
            By byDesc = By.XPath("//td[@data-property='sadetail_description']");
            if (!DataTable.IsItemExists(byDesc, descriptionStart, true)) // the is exists does selection
            {
                throw new ApplicationException("Item does not exist to select.");
            }


        }

        public void ContinueClickInDialog()
        {
            By by = By.XPath("//button[@title='Continue']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void SetFileLink1Filter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode1')]");
            Textbox txt = new Textbox(by);
            txt.ScrollIntoView();
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }
        public void SetBeginDateFilterBy(string filter)
        {            
            By by = By.XPath("//input[contains(@name,'sadetail_begindate')]//..//..//../");
            FilterType f = new FilterType(by);
            f.SelectOption(filter);
        }

        public void SetBeginDateValue(DateTime date)
        {
            By datepicker = By.XPath("//input[contains(@name,'sadetail_begindate')]");
            DatePicker dp = new DatePicker(datepicker);
            dp.SetDate(date);
        }

        public void RenewalMenuCLick()
        {
            By by = By.XPath("//button[@title='Renewal']/span");
            Elements elements = new Elements(by);
            foreach (var element in elements)
            {
                if (element.Visible)
                {
                    element.Click();
                }
            }
        }
    }
}
