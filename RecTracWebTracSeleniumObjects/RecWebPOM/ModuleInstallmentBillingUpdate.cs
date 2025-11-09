using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using System;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleInstallmentBillingUpdate
    {
        private static ModuleInstallmentBillingUpdate instance;

        private ModuleInstallmentBillingUpdate()
        {

        }

        // this can be a singleton. This will never be used in something like crudclone...
        public static ModuleInstallmentBillingUpdate Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ModuleInstallmentBillingUpdate();
                }
                return instance;
            }

        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'installmentbillingupdate_feesdatagrid')]/tbody"));


        public string BillAmountTotal
        {
            get
            {
                By by = By.XPath("//th[@aria-label='Bill Amount']/span[2]");
                Element ele = new Element(by);
                return ele.Text;
            }
        }

        public InstallmentBillsInfo GetInstallmentBillsFromPage()
        {

            By byBillDate = By.XPath(".//td[@data-property='bills_billdate']/div");
            By byDescription = By.XPath(".//td[@data-property='bills_feedesc']/div");
            By byModule = By.XPath(".//td[@data-property='bills_module']/div");
            By byStatus = By.XPath(".//td[@data-property='bills_billstatus']/div");
            By byBillAmount = By.XPath(".//td[@data-property='bills_amt']/div");

            InstallmentBillsInfo wipBills = new InstallmentBillsInfo();


            foreach (Element row in DataTable.Rows)
            {
                InstallmentBillInfo currentBill = new InstallmentBillInfo();

                Element currentElement = new Element(row, byBillDate);
                currentBill.BillDate = DateTime.Parse(currentElement.Text);
                currentElement = new Element(row, byDescription);
                currentBill.Description = currentElement.Text;
                currentElement = new Element(row, byModule);
                currentBill.Module = currentElement.Text;
                currentElement = new Element(row, byStatus);
                currentBill.Status = currentElement.Text;
                currentElement = new Element(row, byBillAmount);
                string billAmount = currentElement.Text;
                billAmount = billAmount.Replace("$ ", "");
                currentBill.BillAmount = Convert.ToDouble(billAmount);

                wipBills.Add(currentBill);
            }

            return wipBills;
        }
        
    }
}
