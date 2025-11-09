using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class GlobalSalesFacilityUIActions
    {


        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }


        public bool FacilityExists(FacilityInfo facility)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            GlobalSalesFacilityPage.Instance.FacilityTabClick();
            new ModuleCommon().SelectDataGridOptions(ModuleCommon.DataGridOptions.ClearFilters);
            GlobalSalesFacilityPage.Instance.SetFacilityCodeFilter(facility.FacilityCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (GlobalSalesFacilityPage.Instance.DataTable.RowCount == 1)
            {
                return true;
            }

            return false;
        }

        public void AddFacilityToCart(string facilityCode, DateTime beginDate, DateTime endDate, string beginTime, string endTime, int headCount)
        {
            GlobalSalesPageMain.Instance.FacilityTabClick();
            SelectItem(facilityCode);
            GlobalSalesFacilityPage.Instance.SetBeginDate(beginDate);
            GlobalSalesFacilityPage.Instance.SetEndDate(endDate);
            GlobalSalesFacilityPage.Instance.SetStartTime(beginTime);
            GlobalSalesFacilityPage.Instance.SetEndTime(endTime);
            GlobalSalesFacilityPage.Instance.SetHeadCount(headCount);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
            GlobalSalesPageMain.Instance.ContinueButtonClick();

        }
        
        public void AddFacilityToCart(FacilityInfo facility)
        {
            SelectItem(facility.FacilityCode);

            AddSelectedItemToCart();
            
        }

        public void SelectItem(string facilityCode)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            GlobalSalesFacilityPage.Instance.FacilityTabClick();
            GlobalSalesFacilityPage.Instance.SetFacilityCodeFilter(facilityCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesFacilityPage.Instance.DataTable.SelectRow(1);
        }
        public void AddWeeklyPatternItemToCart(string weekday, DateTime beginDate, DateTime endDate)
        {
            GlobalSalesFacilityPage.Instance.SetBeginDate(beginDate);
            GlobalSalesFacilityPage.Instance.SetEndDate(endDate);
            GlobalSalesFacilityPage.Instance.SetPattern("Weekly");
            GlobalSalesFacilityPage.Instance.SetWeekday(weekday);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
            GlobalSalesPageMain.Instance.ContinueButtonClick();
        }

        public void AddSelectedItemToCart()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            // As more values are needed in a test, we can add properties to this class for setting those values.
            if (BeginDate != default)
            {
                GlobalSalesFacilityPage.Instance.SetBeginDate(BeginDate);
            }

            if (EndDate != default)
            {
                GlobalSalesFacilityPage.Instance.SetEndDate(EndDate);
            }

            GlobalSalesPageMain.Instance.AddToCartButtonClick();
            GlobalSalesPageMain.Instance.ContinueButtonClick();
        }

        public void SetFeesForFirstItemInPurchaseGrid()
        {
            GlobalSalesFacilityPage.Instance.PurchaseGridTable.SelectRow(1);
            GlobalSalesFacilityPage.Instance.PurchasePanelFeesClick();

        }

    }
}
