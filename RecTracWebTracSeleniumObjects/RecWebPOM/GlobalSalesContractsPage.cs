using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class GlobalSalesContractsPage
    {
        private static GlobalSalesContractsPage instance;

        private GlobalSalesContractsPage()
        {

        }

        public static  GlobalSalesContractsPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesContractsPage();
                }

                return instance;
            }
        }

        public void SelectItem(int rowIndex)
        {
            By by = By.TagName("input");
            Element row = DataTable.Row(rowIndex);
            Element checkbox = new Element(row, by);
            checkbox.Click();
        }

        public Table DataTable =>
            new Table(By.XPath("//table[starts-with(@id, 'globalsalesarea_contractdetaildatagrid')]"));

        public Table DataTableBody = new Table(By.XPath("//table[starts-with(@id, 'globalsalesarea_contractdetaildatagrid')]/tbody"));

        public void SelectContractFromDropDown(string contractCode)
        {
            SelectAggregate sele = new SelectAggregate("globalsalesarea_contractcode");
            sele.SelectItem(contractCode);
        }

        public string[] ModuleCodes
        {
            get
            {
                int i = 0;
                By byColumns = By.XPath(".//td[@data-property='sadetail_module']");
                Elements elements = new Elements(byColumns);
                string[] wip = new string[elements.Count];
                foreach (Element element in elements)
                {
                    
                    wip[i] = element.Text;
                    i++;

                }

                return wip;
            }
        }

        public void CancelButtonClick()
        {
            By by = By.XPath("//button[@title='Cancel']");
            Elements elements = new Elements(by);
            foreach (Element element in elements)
            {
                if (element.Enabled)
                {
                    element.Click();
                }
            }
        }

        public void CancelMenuClick()
        {
            By by = By.XPath("//button[@title='Cancel Selected Items']");
            Elements elements = new Elements(by);
            foreach (Element element in elements)
            {
                if (element.Enabled)
                {
                    element.Click();
                }
            }

        }


        public string BillingTemplateText
        {
            get
            {
                By by = By.XPath("//input[@name='globalsalesarea_contractbillingtype']");
                Textbox txt = new Textbox(by);
                return txt.Value;
            }
        }
    }
}
