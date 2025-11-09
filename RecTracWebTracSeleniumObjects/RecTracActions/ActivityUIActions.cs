using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class ActivityUIActions : ManagementActor, IManagementActor
    {

        private ActivityInfo activityInfo;
        private ActivitySectionInfo activitySectionInfo;

        private static readonly string NAVIGATOR = "Activity Management";
        private static readonly string SUCCESSDIALOGTITLE = RectracDomStringConstants.SuccessDialogTitle;

        public ActivityUIActions()
        {
            // defaults
            activityInfo = new ActivityInfo();
            activitySectionInfo = new ActivitySectionInfo(activityInfo);
        }

        public void ReserveFacilityForSelectedActivity(DialogSystemReservations.ProcessOption processOption)
        {
            ModuleActivityManagement actMgmt = new ModuleActivityManagement();
            new ModuleCommon().MoreButtonClick();
            actMgmt.ReserveFacilityMenuClick();
            DialogSystemReservations dlgSysRes = new DialogSystemReservations();
            dlgSysRes.SetProcessOption(processOption);
            dlgSysRes.SetStatusesToIncludeAll();
            dlgSysRes.ProcessButtonClick();
            DialogInformation dlg = new DialogInformation();
            By byForReportCheckbox = By.XPath("//input[@name='processing_previewreport']//parent::button");
            dlg.ClickElementByFinder(byForReportCheckbox);
            dlg.ClickByButtonTitle("Process");
            
            Dialog dlgSuccess = new Dialog("Success");
            dlgSuccess.CloseDialogByCloseButton();
            dlgSysRes.CloseDialogByCloseButton();

        }
        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            UpdatePanelActivity panel = new UpdatePanelActivity();
            panel.SetActivityCode(code);
            panel.SetLongDescription(code);
            Thread.Sleep(GenericConstantHelper.LongTimeout); // There is a bug in RecTrac Activity Add that this setting of short description and waiting is meant to work around.

            new UpdatePanelsCommonButtons().SaveButtonClick();
        }


        public void AddActivityandSection(ActivitySectionInfo activitySectionInfo)
        {
            Navigate();
            ActivityInfo = activitySectionInfo.ActivityInfo;
            ActivitySectionInfo = activitySectionInfo;
            Add(activitySectionInfo.ActivityInfo.ActivityCode);
            ManagementActor.CloseActiveTab();
            ActivitySectionUIActions sectionActions = new ActivitySectionUIActions();
            sectionActions.Navigate();
            ActivitySectionUIActions.ActivityInfo = activitySectionInfo.ActivityInfo;
            ActivitySectionUIActions.ActivitySectionInfo = activitySectionInfo;
            sectionActions.Add();

        }

        public bool IsExists(string code)
        {
            return new ModuleActivityManagement().IsExists(code);
        }

        public void Navigate()
        {
            PageHome.Instance.Navigate(NAVIGATOR);
        }

        public void Delete(string code)
        {

            SelectActivityInGrid(code);
            base.Delete();
        }

        public bool IsClonable => true;

        public ActivityInfo ActivityInfo
        {
            get => activityInfo;
            set => activityInfo = value;
        }

        public ActivitySectionInfo ActivitySectionInfo
        {
            get => activitySectionInfo;
            set => activitySectionInfo = value;
        }

        public new void Clone(string code)
        {
            string clonedValue = code + GenericConstantHelper.CloneSuffix;
            new ModuleCommon().CloneButtonClick();

            DialogFileMaintenanceClone cloneDlg = new DialogFileMaintenanceClone();
            cloneDlg.SetNewRecordCodeList(clonedValue);
            cloneDlg.SetNewSeason(activitySectionInfo.Season);
            cloneDlg.SetNewYear(activitySectionInfo.Year);
            cloneDlg.ContinueButtonClick();
            DialogInformation infoDlg = new DialogInformation();
            infoDlg.ClickButtonByButtonTitle("Process");
            Dialog dialog = new Dialog(SUCCESSDIALOGTITLE);
            dialog.CloseDialogByCloseButton();
        }

        /// <summary>Selects the activity in grid.
        /// Throws an error if the activity code does not exist.</summary>
        /// <param name="code">The code.</param>
        /// <exception cref="System.Exception">Cannot select desired item. Seat does not exist.</exception>
        public void SelectActivityInGrid(string code)
        {
            ModuleActivityManagement mod = new ModuleActivityManagement();
            bool exists = mod.IsExists(code);
            if (!exists)
            {
                throw new System.Exception("Cannot select desired item. Seat does not exist.");
            }
            mod.DataGrid.SelectRow(1);
        }
    }
}
