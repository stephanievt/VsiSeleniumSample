using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class GlobalSalesFacilityPage
    {
        private static GlobalSalesFacilityPage instance;

        private static readonly By bySetupMinutes = By.XPath("//input[@name='globalsalesarea_frsetuptimes']");
        private static readonly By byCleanupMinutes = By.XPath("//input[@name='globalsalesarea_frcleanuptimes']");
        private static readonly  By byStartTime = By.XPath("//input[@name='globalsalesarea_fritembegintime']");
        private static readonly By byEndTime = By.XPath("//input[@name='globalsalesarea_fritemendtime']");
        

        private GlobalSalesFacilityPage()
        {

        }

        public static GlobalSalesFacilityPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesFacilityPage();
                }

                return instance;
            }
        }

        public Table DataTable
        {
            get
            {
                By by = By.XPath("//table[starts-with(@id, 'globalsalesarea_frdatagrid')]");
                return new Table(by);
            }
        }

        public Table PurchaseGridTable
        {
            get
            {
                By by = By.XPath("//table[contains(@id,'processingprompts_frpatterngrid') and contains(@aria-describedby,'processingprompts_frpatterngrid')]");
                return new Table(by);
            }
        }

        public void FacilityTabClick()
        {
            By byFacilityTab = By.XPath("//a[text()='Facility']");
            Element tab = new Element(byFacilityTab);
            tab.Click();
        }

        public void SetFacilityCodeFilter(string facilityCode)
        {
            By byFilter = By.XPath("//input[contains(@name,'filter_frfacility_facilitycode')]");
            Textbox txt = new Textbox(byFilter);
            txt.SetText(facilityCode, Textbox.KeyToPress.Enter);
        }

        public void SetBeginDate(DateTime beginDate)
        {
            By datepicker = By.XPath("//span[text()='Begin Date']//..//..//button[1]");
            DatePicker dp = new DatePicker(datepicker);
            dp.SetDate(beginDate);
        }

        public void SetEndDate(DateTime endDate)
        {
            By datepicker = By.XPath("//span[text()='End Date']//..//..//button[1]");
            DatePicker dp = new DatePicker(datepicker);
            dp.SetDate(endDate);
        }

        public void SetPattern(string pattern)
        {
            By byInput = By.XPath("//span[text()='Pattern Option']//..//..//input[1]");
            Textbox txt = new Textbox(byInput);
            txt.SetText(pattern, Textbox.KeyToPress.Enter);
        }

        public void SetWeekday(string weekday)
        {
            By byBtn = By.XPath("//span[text()='Weekdays']//..//..//button[1]");
            Button btn = new Button(byBtn);
            btn.Click();
            By byWeekdayBtn = By.XPath("//span[text()='"+weekday+"']");
            Button btnWeekday = new Button(byWeekdayBtn);
            btnWeekday.Click();
            btn.Click();
        }

        public void PurchasePanelFeesClick()
        {
            By by = By.XPath("//button[@title='Fees']");
            Element tab = new Element(by);
            tab.Click();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }
        
        public void PurchasePanelCheckFee()
        {
            By by = By.XPath("//div[@class='table-wrap']//button[1]");
            Element tab = new Element(by);
            tab.Click();
        }
        public void PurchasePanelFeesContinueButtonClick()
        {
            By by = By.XPath("//button[@title='Continue']");
            Element tab = new Element(by);
            tab.Click();
        }

        public void SetSetupMinutes(int setupMinutes)
        {
            string minutes = setupMinutes.ToString();
            Textbox txt = new Textbox(bySetupMinutes);
            txt.SetText(minutes);
        }

        public int GetSetupMinutes()
        {
            Textbox txt = new Textbox(bySetupMinutes);
            return Convert.ToInt32(txt.Value);
        }

        public void SetCleanupMinutes(int cleanupMinutes)
        {
            string minutes = cleanupMinutes.ToString();
            Textbox txt = new Textbox(byCleanupMinutes);
            txt.SetText(minutes);
        }

        public int GetCleanupMinutes()
        {
            Textbox txt = new Textbox(byCleanupMinutes);
            return Convert.ToInt32(txt.Value);
        }

        public void SetStartTime(string startTime)
        {
            Textbox txt = new Textbox(byStartTime);
            txt.SetText(startTime);
        }

        public void SetEndTime(string endTime)
        {
            Textbox txt = new Textbox(byEndTime);
            txt.SetText(endTime);
        }

        public void SetHeadCount(int headCount)
        {
            By by = By.XPath("//input[starts-with(@id, 'globalsalesarea_frheadcount')]");
            Textbox txt = new Textbox(by);
            txt.SetText(headCount.ToString(), Textbox.MaskType.Numeric);

        }
    }
}
