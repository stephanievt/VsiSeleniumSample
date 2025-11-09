using System;
using static RecTracWebTracSeleniumObjects.RecWebPOM.UpdatePanelInstallmentBillingTemplate;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class InstallmentBillInfo
    {
        public string Code { get; set; }

        public BillingFrequencey BillFrequence { get; set; } = BillingFrequencey.MonthlyOnThisDay;

        public int Day { get; set; } = 1;

        public bool PaymentOptionInstallmentBill { get; set; }

        public DefaultPayOption DefaultPaymentOption { get; set; }

        public DateTime BillDate { get; set; }

        public String Description { get; set; }

        public string Status { get; set; }

        public string Module { get; set; }

        public double BillAmount { get; set; }

        public bool Equals(InstallmentBillInfo check)
        {
            if (check.BillDate != this.BillDate)
            {
                return false;
            }

            if (check.Description != this.Description)
            {
                return false;
            }

            if (check.Module != this.Module)
            {
                return false;
            }

            if (check.Status != this.Status)
            {
                return false;
            }

            // ReSharper disable once ConvertIfStatementToReturnStatement
            // ReSharper disable once CompareOfFloatsByEqualityOperator
            if (check.BillAmount != this.BillAmount)
            {
                return false;
            }

            return true;
        }
    }
}
