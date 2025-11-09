using System;
using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class InstallmentBillsInfo : IEnumerable<InstallmentBillInfo>
    {

        private readonly List<InstallmentBillInfo> _bills = new List<InstallmentBillInfo>();

        public IEnumerator<InstallmentBillInfo> GetEnumerator()
        {
            return _bills.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(InstallmentBillInfo info)
        {
            _bills.Add(info);
        }

        public int Count => _bills.Count;

        public InstallmentBillInfo this[int i] => _bills[i];

        public bool Equals (InstallmentBillsInfo checkInfo)
        {
            // every item in THIS exists in check
            // count check ensure no others also exist
            if (this.Count != checkInfo.Count)
            {
                return false;
            }

            for (int i = 0; i < this.Count; i++)
            {
                if (!this[i].Equals(checkInfo[i]))
                {
                    return false;
                }
            }
            return true;
            
        }

        /// <summary>
        /// This method is used to create a set of expected results to compare to actual on screen that matches the standard monthly pattern
        /// </summary>
        /// <param name="day">The day that the installment billing template is set to bill on.</param>
        /// <returns>InstallmentBillsInfo.</returns>
        public static InstallmentBillsInfo CreateStandardMonthlyBillSet(int day, string description, string status, string module, double billAmount, int count)
        {

            InstallmentBillsInfo wipBills = new InstallmentBillsInfo();

            // first bill date
            int currentDay = DateTime.Today.Day;
            int expectedMonth;
            if (currentDay < day)
            {
                expectedMonth = DateTime.Today.Month;
            }

            else
            {
                expectedMonth = DateTime.Today.AddMonths(1).Month;
            }

            //TODO: This whole method needs to use date math not string manip... Overlapping a year does not work
            //int currentYear = DateTime.Today.Year; // figure this for period over lapping december/new year
            int currentYear = 2022;
            DateTime billDate = new DateTime(currentYear, expectedMonth, day);

            InstallmentBillInfo firstBill = new InstallmentBillInfo();
            firstBill.Description = description;
            firstBill.BillDate = billDate;
            firstBill.Status = status;
            firstBill.Module = module;
            firstBill.BillAmount = billAmount;
            wipBills.Add(firstBill);

            // standard 12 month pattern
            for (int i = 1; i < count; i++)
            {
                InstallmentBillInfo currentBill = new InstallmentBillInfo();
                currentBill.Description = description;
                currentBill.BillDate = billDate.AddMonths(i);
                currentBill.Status = status;
                currentBill.Module = module;
                currentBill.BillAmount = billAmount;
                wipBills.Add(currentBill);
            }

            return wipBills;
        }
    }
}
