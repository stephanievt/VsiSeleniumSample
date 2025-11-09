using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class ManagementActor
    {

        /// <summary>Deletes <font color="#ff0000"><strong>selected</strong></font>item from the active management actor's page. This assumes that the item is already selected.</summary>
        public void Delete()
        {
            new ModuleCommon().MoreButtonClick();
            new ModuleCommon().DeleteButtonClick();
            DialogInformation dlg = new DialogInformation();
            dlg.ClickButtonByButtonTitle(RectracDomStringConstants.ButtonYesTitle);
            // a delay is required here because selenium runs so fast that the next elements may not be ready to receive
            // input but also present so it does not fail to find the element
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public static void CloseActiveTab()
        {
            new ModuleCommon().CloseActiveTabEntire();
        }

        public void Clone(string code)
        {
            string clonedValue = code + GenericConstantHelper.CloneSuffix;
            new ModuleCommon().CloneButtonClick();
            DialogFileMaintenanceClone dlg = new DialogFileMaintenanceClone();
            dlg.SetNewRecordCodeList(clonedValue);
            dlg.ContinueButtonClick();

            
            dlg.ClickButtonByButtonTitle(RectracDomStringConstants.ProcessButtonTitle);
            Dialog dlgSuccess = new Dialog(RectracDomStringConstants.SuccessDialogTitle);
            dlgSuccess.CloseDialogByCloseButton();

        }

    }
}
