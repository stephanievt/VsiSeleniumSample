using System;
using System.ComponentModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class ChargePendingFeesActions
    {
        public enum ProcessingDateOption
        {
            [Description("Actual Date")]
            ActualDate,
            Today,
            BeginOfMonth,
            EndOfMonth,
            BeginOfYear,
            EndOfYear
        }


        public void Navigate()
        {
            PageHome.Instance.Navigate("Charge Pending Fees");
        }

        public void DoChargePendingFees(ProcessingDateOption processingDateOption, DateTime dateToEnter)
        {
            ChangePendingFeesPage page = new ChangePendingFeesPage();
            page.SetProcessingDate(processingDateOption);
           
            
            page.SetActualDate(dateToEnter);
            page.ProcessClick();

            DialogInformation dlg = new DialogInformation();
            dlg.ClickButtonByButtonTitle("Charge Pending Fees");

            Dialog dialogSuccess = new Dialog("Success");
            dialogSuccess.CloseDialogByCloseButton();
        }

    }
}
