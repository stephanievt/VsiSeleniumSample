using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class GlobalSalesContractsActions
    {

        public void SelectContract(string contractCode)
        {
            GlobalSalesPageMain.Instance.ContractsTabClick();
            GlobalSalesContractsPage.Instance.SelectContractFromDropDown(contractCode);
            DialogInformation dlg = new DialogInformation();
            if (dlg.Displayed)
            {
                dlg.YesButtonClick();
            }
            Thread.Sleep(GenericConstantHelper.MediumTimeout); // give page time to refresh

        }

        public void CancelSelected()
        {
            GlobalSalesContractsPage.Instance.CancelButtonClick();
            GlobalSalesContractsPage.Instance.CancelMenuClick();
            
        }

    }
}
