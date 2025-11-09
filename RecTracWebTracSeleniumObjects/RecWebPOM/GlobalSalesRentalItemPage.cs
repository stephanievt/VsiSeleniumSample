using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using System;
using OpenQA.Selenium;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class GlobalSalesRentalItemPage
    {
        private static GlobalSalesRentalItemPage instance;

        private GlobalSalesRentalItemPage()
        {

        }

        public static GlobalSalesRentalItemPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesRentalItemPage();
                }
                return instance;
            }
        }

        public void SetBeginDate(DateTime beginDate)
        {
            By by = By.XPath("//input[@name='globalsalesarea_rnitembegindate']");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(beginDate);

        }

        public void SetEndDate(DateTime beginDate)
        {
            By by = By.XPath("//input[@name='globalsalesarea_rnitemenddate']");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(beginDate);

        }

        public void SetBeginTime(string beginTime)
        {
            By by = By.XPath("//input[@name='globalsalesarea_rnitembegintime']");
            Textbox txt = new Textbox(by);
            txt.SetText(beginTime);

        }

        public void SetEndTime(string endTime)
        {
            By by = By.XPath("//input[@name='globalsalesarea_rnitemendtime']");
            Textbox txt = new Textbox(by);
            txt.SetText(endTime);

        }
    }
}
