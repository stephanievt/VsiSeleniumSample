using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class HouseholdActivityInquiryUIActions
    {
        public void NavigateToSectionInquiry(string activityCode)
        {
            PageHome.Instance.Navigate("Activity Inquiry");
            InquiryModuleActivity.Instance.SelectActivity(activityCode);
            InquiryModuleActivity.Instance.SectionsButtonClick();
        }

        public void LoadDetailForSection(string sectionCode)
        {
            InquiryModuleHouseholdActivitySection.SelectSection(sectionCode);
            InquiryModuleHouseholdActivitySection.DetailButtonClick();
        }

        public string GetClassCountText()
        {
            InquiryDetailActivitySection actSection = new InquiryDetailActivitySection();
            actSection.ClassCountButtonClick();
            Dialog dlgSessionCount = new Dialog("Section Meeting Count");
            string textContent = dlgSessionCount.MessageText;
            actSection.CloseSectionMeetingCountPanel();
            return textContent;
        }

        public Enrollments GetAllEnrollments()
        {
            InquiryModuleHouseholdActivitySection.RostersButtonClick();
            return InquiryModuleActivitySectionRosters.GetAllEnrollments();
        }

        public Visits GetAllVisits()
        {
            return InquiryModuleActivityVisits.GetAllVisits();
        }

        public void LoadFeeGlFromVisits(string lastName)
        {
            InquiryModuleActivityVisits.SetLastNameFilter(lastName);
            InquiryModuleActivityVisits.DataGrid.SelectRow(1);
            InquiryModuleActivityVisits.FeeGlButtonClick();
        }

        public void LoadIncomeExpense(string sectionCode)
        {
            InquiryModuleHouseholdActivitySection.SelectSection(sectionCode);
            InquiryModuleHouseholdActivitySection.IncomeExpenseButtonClick();
        }


        public bool AllRosterButtonsEnabled()
        {
            bool wip = InquiryModuleActivitySectionRosters.IsBackButtonEnabled();
            if (wip)
            {
                wip = InquiryModuleActivitySectionRosters.IsFeesButtonEnabled();
            }

            if (wip)
            {
                wip = InquiryModuleActivitySectionRosters.IsQaButtonEnabled();
            }

            if (wip)
            {
                wip = InquiryModuleActivitySectionRosters.IsVisitsButtonEnabled();
            }

            return wip;
        }

        public void LoadVisitsFromRoster(string lastName)
        {
            InquiryModuleActivitySectionRosters.SetLastNameFilter(lastName);
            InquiryModuleActivitySectionRosters.DataGrid.SelectRow(1);
            InquiryModuleActivitySectionRosters.VisitsButtonClick();

        }

        public void LoadFeeGlFromRoster(string lastName)
        {
            InquiryModuleActivitySectionRosters.SetLastNameFilter(lastName);
            InquiryModuleActivitySectionRosters.DataGrid.SelectRow(1);
            InquiryModuleActivitySectionRosters.FeesButtonClick();

        }

        public void LoadQuestionsAndAnswersFromRoster(string lastName)
        {
            InquiryModuleActivitySectionRosters.SetLastNameFilter(lastName);
            InquiryModuleActivitySectionRosters.DataGrid.SelectRow(1);
            InquiryModuleActivitySectionRosters.QaButtonClick();
        }
    }
}
