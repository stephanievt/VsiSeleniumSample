using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class ActivitySectionUIActions : ManagementActor, IManagementActor
    {

        public static ActivityInfo ActivityInfo { get; set; } = new ActivityInfo();
        public static ActivitySectionInfo ActivitySectionInfo { get; set; } = new ActivitySectionInfo(ActivityInfo);

        /// <summary>Activity Section Add requires an activity code to which the section will be added in addition to the section code itself. To use this method one can
        /// set the properties for desired values (like Activity code and Season) or use the default values. </summary>
        /// <param name="code">The code.</param>
        public void Add(string code)
        {

            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            UpdatePanelActivitySection panel = new UpdatePanelActivitySection();
            panel.SetActivityCodeByText(DefaultDataValuesConstants.Instance.ActivityCode); // This CODE has no context. Uses the default value for RecTrac - this is useful for things like CrudClone
            panel.SetSection(code); // The CODE passed in
            panel.SetYear(ActivitySectionInfo.Year);
            panel.SetSeasonByText(ActivitySectionInfo.Season);
            panel.SetFacilityByText(ActivitySectionInfo.Facility);
            panel.SetBeginDate(ActivitySectionInfo.BeginDate);
            panel.SetEndDate(ActivitySectionInfo.EndDate);
            panel.SetBeginTime(ActivitySectionInfo.BeginTime);
            panel.SetEndTime(ActivitySectionInfo.EndTime);
            panel.ClickAllDays();

            Thread.Sleep(GenericConstantHelper.ShortTimeout); // Let the underlying page actions complete.

            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Add()
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            UpdatePanelActivitySection panel = new UpdatePanelActivitySection();
            panel.SetActivityCodeByText(ActivitySectionInfo.ActivityInfo.ActivityCode);
            panel.SetSection(ActivitySectionInfo.SectionCode);
            panel.SetLongDescription(ActivitySectionInfo.LongDescription);
            panel.SetShortDescription(ActivitySectionInfo.ShortDescription);
            panel.SetOverallMaxCount(ActivitySectionInfo.OverallMaxCount);
            panel.SetMinimumCount(ActivitySectionInfo.MinimumCount);
            panel.SetMaxWaitlistCount(ActivitySectionInfo.MaximumWaitlistCount);
            panel.SetContinuous(ActivitySectionInfo.Continuous);
            panel.SetYear(ActivitySectionInfo.Year);
            panel.SetSeasonByText(ActivitySectionInfo.Season);
            panel.SetFacilityByText(ActivitySectionInfo.Facility);
            panel.SetBeginDate(ActivitySectionInfo.BeginDate);
            panel.SetEndDate(ActivitySectionInfo.EndDate);
            panel.SetBeginTime(ActivitySectionInfo.BeginTime);
            panel.SetEndTime(ActivitySectionInfo.EndTime);

            if (ActivitySectionInfo.AllDays)
            {
                panel.ClickAllDays();
            }
            else
            {
                if (ActivitySectionInfo.Monday)
                {
                    panel.ClickMonday();
                }

                if (ActivitySectionInfo.Tuesday)
                {
                    panel.ClickTuesday();
                }

                if (ActivitySectionInfo.Wednesday)
                {
                    panel.ClickWednesday();
                }

                if (ActivitySectionInfo.Thursday)
                {
                    panel.ClickThursday();
                }

                if (ActivitySectionInfo.Friday)
                {
                    panel.ClickFriday();
                }

                if (ActivitySectionInfo.Saturday)
                {
                    panel.ClickSaturday();
                }

                if (ActivitySectionInfo.Sunday)
                {
                    panel.ClickSunday();
                }
            }

            if (ActivitySectionInfo.AllowEnrollmentsByDay)
            {
                panel.ClickAllowEnrollByDay();
            }


            Thread.Sleep(GenericConstantHelper.ShortTimeout); // Let the underlying page actions complete.

            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            ModuleActivitySectionManagement modActivitySection = new ModuleActivitySectionManagement();
            bool exists = modActivitySection.IsExists(code);
            if (!exists)
            {
                throw new Exception("Cannot perform deletion of desired item. Seat does not exist.");
            }
            modActivitySection.DataGrid.SelectRow(1);
            base.Delete();

        }

        public bool IsExists(string code)
        {
            return new ModuleActivitySectionManagement().IsExists(code);
        }


        public void Navigate()
        {
            PageHome.Instance.Navigate("Activity Section Management");
        }


        public bool IsClonable => true;

        public new void Clone(string code)
        {
            string clonedValue = code + GenericConstantHelper.CloneSuffix;
            new ModuleCommon().CloneButtonClick();

            DialogFileMaintenanceClone cloneDlg = new DialogFileMaintenanceClone();
            cloneDlg.SetNewRecordCodeList(clonedValue);
            cloneDlg.SetNewSeason(ActivitySectionInfo.Season);
            cloneDlg.SetNewYear(ActivitySectionInfo.Year);
            cloneDlg.ContinueButtonClick();
            DialogInformation infoDlg = new DialogInformation();
            infoDlg.ClickButtonByButtonTitle("Process");
            RecWebPOM.OnScreenElements.Dialog dialog = new RecWebPOM.OnScreenElements.Dialog(RectracDomStringConstants.SuccessDialogTitle);
            dialog.CloseDialogByCloseButton();
        }
    }
}
