using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class GlobalSalesStandardPassUIActions
    {
        public void AddItemToCart(string passCode)
        {
            GlobalSalesStandardPassPage.Instance.ClickStandardPassTab();
            GlobalSalesStandardPassPage.Instance.SetPassCodeFilter(passCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesStandardPassPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
        }

    }
}
