using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using System;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class GlobalSalesStandardPassPage
    {
        private static GlobalSalesStandardPassPage instance;

        private GlobalSalesStandardPassPage()
        {

        }

        public static GlobalSalesStandardPassPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesStandardPassPage();
                }

                return instance;
            }
        }

        public Table DataTable
        {
            get
            {
                By by = By.XPath("//table[starts-with(@id, 'globalsalesarea_pmdatagrid')]");
                return new Table(by);
            }
        }

        public void ClickStandardPassTab()
        {
            By byActivityTab = By.XPath("//a[text()='Standard Pass']");
            Element tab = new Element(byActivityTab);
            tab.Click();
        }

        public void SetPassCodeFilter(string passCode)
        {
            By byFilter = By.XPath("//input[contains(@name, 'filter_pmpass_passcode')]");
            Textbox txt = new Textbox(byFilter);
            txt.SetText(passCode, Textbox.KeyToPress.Enter);
        }

        public void SetMemberBeginDate(DateTime beginDate)
        {
            By by = By.Name("globalsalesarea_pmitembegindate");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(beginDate);

        }

        public void SetExpirationDate(DateTime endDate)
        {
            By by = By.Name("globalsalesarea_pmitemenddate");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(endDate);

        }
    }
}
