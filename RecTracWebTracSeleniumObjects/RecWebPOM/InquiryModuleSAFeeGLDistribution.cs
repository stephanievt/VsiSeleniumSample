using System;
using System.Globalization;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleSAFeeGLDistribution
    {

        private static InquiryModuleSAFeeGLDistribution instance;

        private  By byBackButton =
            By.XPath("//button[starts-with(@id, 'safeegldistinquiry_buttonback')]");

        public Table FeeDataTable => new Table(By.XPath("//table[starts-with(@id, 'safeegldistinquiry_datagridsafee')]"));

        public Table GlDistributionRecordsDataTable = new Table(By.XPath("//table[starts-with(@id, 'safeegldistinquiry_datagridgl')]"));

        private InquiryModuleSAFeeGLDistribution()
        {

        }

        public static InquiryModuleSAFeeGLDistribution Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleSAFeeGLDistribution();
                }


                instance.FeeDataTable.Refresh();
                instance.GlDistributionRecordsDataTable.Refresh();

                return instance;
            }

        }

        public bool BackButtonEnabled
        {
            get
            {
                Button btn = new Button(byBackButton);
                return btn.Enabled;
            }
        }

        public void BackButtonClick()
        {
            Button btn = new Button(byBackButton);
            btn.Click();
        }

        public FeesInfo GetListedFees()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            FeesInfo fees = new FeesInfo();

            By byDesc = By.XPath(".//td[@data-property='safee_description']/div");
            By byStatus = By.XPath(".//td[@data-property='safee_recordstatus']/div");
            By byFeeAmount = By.XPath(".//td[@data-property='safee_totalamount2']/div");
            By byFeePaid = By.XPath(".//td[@data-property='safee_totalpaid2']/div");

            foreach (var row in FeeDataTable.Rows)
            {
                row.Highlight();
                FeeInfo fee = new FeeInfo();
                fee.Description = new Element(row, byDesc).Text;
                fee.Status = new Element(row, byStatus).Text;
                fee.FeeAmount = Decimal.Parse(new Element(row, byFeeAmount).Text, NumberStyles.AllowCurrencySymbol | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite);
                fee.FeePaid = Decimal.Parse(new Element(row, byFeePaid).Text, NumberStyles.AllowCurrencySymbol | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite);
                fees.Add(fee);
                row.Lowlight();
            }

            return fees;
        }

        public GLDistributionRecords GetGlDistributionRecords()
        {

            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GLDistributionRecords records = new GLDistributionRecords();

            By byGlCode = By.XPath(".//td[@data-property='sagldistribution_glcode']/div/span");
            By byDebitCredit = By.XPath(".//td[@data-property='sagldistribution_debitcredit']/div");
            By byAmount = By.XPath(".//td[@data-property='sagldistribution_amount']/div");
            By byPayCode = By.XPath(".//td[@data-property='sagldistribution_paycode']/div");
            
            foreach (var row in GlDistributionRecordsDataTable.Rows)
            {
                row.Highlight();
                GLDistributionRecord recordWip = new GLDistributionRecord();
                Element wip = new Element(row, byGlCode);
                recordWip.GlCode = Convert.ToInt64(wip.Text);
                wip = new Element(row, byDebitCredit);
                switch (wip.Text)
                {
                    case "Credit":
                        recordWip.DebitCredit = GLDistributionRecord.GlDebitCredit.Credit;
                        break;
                    case "Debit":
                        recordWip.DebitCredit = GLDistributionRecord.GlDebitCredit.Debit;
                        break;
                    default:
                        throw new ApplicationException(
                            "Unhandled credit / debit value retrieved from page. Error in test code.");
                }

                wip = new Element(row, byAmount);
                recordWip.Amount = Convert.ToDecimal(wip.Text.Replace('$', ' ').Trim());
                wip = new Element(row, byPayCode);
                PayCodes allPayCodes = PayCodes.DefaultPayCodes;
                recordWip.PayCode = allPayCodes.GetByCode(wip.Text);
                records.Add(recordWip);


                row.Lowlight();
            }

            return records;
        }
    }
}

