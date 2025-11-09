using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class GlobalSalesActivityPage
    {
        private static GlobalSalesActivityPage instance;



        public Table DataTable
        {
            get
            {
                By by = By.XPath("//table[starts-with(@id, 'globalsalesarea_ardatagrid')]");
                return new Table(by);
            }
        }

        private GlobalSalesActivityPage()
        {

        }

        public static GlobalSalesActivityPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesActivityPage();
                }

                return instance;
            }
        }

        public void ClickActivityTab()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By byActivityTab = By.XPath("//a[text()='Activity']");
            Element tab = new Element(byActivityTab);
            tab.Click();
        }

        public void SetActivityCodeFilter(string activityCode)
        {
            
            By byFilter = By.XPath("//input[contains(@name, 'filter_arsection_activitycode')]");
            Textbox txt = new Textbox(byFilter);
            txt.SetText(activityCode, Textbox.KeyToPress.Tab);

        }

        public void SetSectionCodeFilter(string sectionCode)
        {
            By byFilter = By.XPath("//input[contains(@name, 'filter_arsection_section')]");
            Textbox txt = new Textbox(byFilter);
            txt.SetText(sectionCode, Textbox.KeyToPress.Tab);

        }

        public void SetStatusFilterAll()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            string selectName = "filter_arsection_recordstatus";
            SelectMulti sele = new SelectMulti(selectName);
            sele.CheckAll();
        }
    }
}
