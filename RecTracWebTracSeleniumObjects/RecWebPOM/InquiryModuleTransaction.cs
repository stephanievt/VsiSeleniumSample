using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleTransaction
    {
        private static InquiryModuleTransaction instance;

        private InquiryModuleTransaction()
        {

        }

        public static InquiryModuleTransaction Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleTransaction();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'sahouseholdtransactioninquiry_datagrid')]"));

        public void SetDescriptionFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_hhdescription')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);

        }

        public TransactHistoriesInfo GetTransactHistoryFromPage()
        {
            TransactHistoriesInfo wip = new TransactHistoriesInfo();
            By byStatus = By.XPath(".//td[@data-property='hhrecordstatus']/div");
            By byTransactDate = By.XPath(".//td[@data-property='hhtransactiondate']/div");
            By byTransactDesc = By.XPath(".//td[@data-property='hhdescription']/div");
            By byTransactName = By.XPath(".//td[@data-property='hhname']/div");
            By byFee = By.XPath(".//td[@data-property='hhfee']/div");
            By byTransaction = By.XPath(".//td[@data-property='hhtransactiontype']/div");
            foreach (Element row in DataTable.Rows)
            {
                TransactHistoryInfo histItem = new TransactHistoryInfo();
                Element eleTransactDate = new Element(row, byTransactDate);
                histItem.TransactDate = eleTransactDate.Text;
                Element eleTransactDesc = new Element(row, byTransactDesc);
                histItem.Description = eleTransactDesc.Text;
                Element eleTransactName = new Element(row, byTransactName);
                histItem.Name = eleTransactName.Text;
                Element eleFee = new Element(row, byFee);
                histItem.Fee = eleFee.Text;
                Element eleTransactType = new Element(row, byTransaction);
                histItem.Transaction = eleTransactType.Text;
                Element eleStatus = new Element(row, byStatus);
                histItem.Status = eleStatus.Text;
                wip.Add(histItem);
            }

            return wip;
        }
    }
}
