using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class GlobalSalesPosServicePage
    {
        private static GlobalSalesPosServicePage instance;

        private GlobalSalesPosServicePage()
        {

        }

        public static GlobalSalesPosServicePage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesPosServicePage();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'globalsalesarea_pssdatagrid')]"));

        public void SetItemFilter(string item)
        {
            By by = By.XPath("//input[contains(@name, 'filter_psserviceitem_serviceitem')]");
            Textbox txt = new Textbox(by);
            txt.SetText(item, Textbox.KeyToPress.Enter);
        }

        public void SelectItem(string item)
        {
            SetItemFilter(item);
            DataTable.SelectRow(1);
        }
    }
}
