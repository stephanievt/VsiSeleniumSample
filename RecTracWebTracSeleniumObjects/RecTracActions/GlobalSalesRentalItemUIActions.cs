using RecTracWebTracSeleniumObjects.RecWebPOM;
using System;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class GlobalSalesRentalItemUIActions
    {
        public void AddItemToCart(string code, DateTime beginDate, DateTime endDate, string beginTime, string endTime)
        {
            GlobalSalesPageMain.Instance.RentalItemTabClick();
            GlobalSalesPageMain.Instance.SelectRentalItem(code);
            GlobalSalesRentalItemPage.Instance.SetBeginDate(beginDate);
            GlobalSalesRentalItemPage.Instance.SetEndDate(endDate);
            GlobalSalesRentalItemPage.Instance.SetBeginTime(beginTime);
            GlobalSalesRentalItemPage.Instance.SetEndTime(endTime);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
        }
    }
}
