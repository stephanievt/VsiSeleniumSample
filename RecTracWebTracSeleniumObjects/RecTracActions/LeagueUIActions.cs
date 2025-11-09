using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class LeagueUIActions : ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("League Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            UpdatePanelLeague updatePanel = new UpdatePanelLeague();
            updatePanel.SetCode(code);
            updatePanel.SetTieBreakAll();
            UpdatePanelsCommonButtons buttons = new UpdatePanelsCommonButtons();
            buttons.SaveButtonClick();
        }

        public void Delete(string code)
        {
            bool exists = new ModuleLeague().IsExists(code);

            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new System.Exception("Cannot perform delete. Seat to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleLeague().IsExists(code);
        }

        public bool IsClonable => true;

        public new void Clone(string code)
        {
            string clonedValue = code + GenericConstantHelper.CloneSuffix;
            new ModuleCommon().CloneButtonClick();

            DialogFileMaintenanceClone cloneDlg = new DialogFileMaintenanceClone();
            cloneDlg.SetNewRecordCodeList(clonedValue);
            cloneDlg.SetNewSeason(DefaultDataValuesConstants.Instance.Season);
            cloneDlg.SetNewYear(DefaultDataValuesConstants.Instance.Year);
            cloneDlg.ContinueButtonClick();
            DialogInformation infoDlg = new DialogInformation();
            infoDlg.ClickButtonByButtonTitle("Process");
            RecWebPOM.OnScreenElements.Dialog dialog = new RecWebPOM.OnScreenElements.Dialog(RectracDomStringConstants.SuccessDialogTitle);
            dialog.CloseDialogByCloseButton();
        }
    }
}
