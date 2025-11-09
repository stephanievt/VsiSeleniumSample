using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class GlobalSalesCartUIActions
    {
        public void UpdateFeesFromCart(RecTracCartItem item)
        {
            item.ClickableSelect.Click();
            GlobalSalesCart.Instance.CartOptionsClick();
            GlobalSalesCart.Instance.UpdateFeesFromCartClick();
        }

        public void SetContract(string contractCode)
        {
            GlobalSalesCart.Instance.CartOptionsClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesCart.Instance.SetContractClick();
            DialogSetContract dlgSetContract = new DialogSetContract();
            dlgSetContract.SetContractCode(contractCode);
            dlgSetContract.DataTable.SelectRow(1);
            dlgSetContract.SelectButtonClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }
    }
}
