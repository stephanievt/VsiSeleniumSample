using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{

    public class ProfileUIActions : ManagementActor , IManagementActor
    {

        public int SessionTimeoutSeconds { get; set; } = 0;

        public bool KioskSelectAllFeatures { get; set; } = false;

        public bool KioskSelectAllowManualIDEntry { get; set; } = false;

        public string KioskValidPass { get; set; }

        public bool KioskUseHouseholdCheckinOptions { get; set; } = false;

        public string Code { get; set; }
        public string AllowPayCode { get; set; }

        public void NavigateProfileManagement()
        {
            string profileManagementNavigator = "Profile Management";
            new PageHome().Navigate(profileManagementNavigator);
        }

        public void Navigate()
        {
            NavigateProfileManagement();
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            if (dlg.Displayed)
            {
                dlg.ContinueButtonClick();

            }

            UpdatePanelProfile panel = new UpdatePanelProfile();
            panel.SetCode(code);
            panel.SelectProfileType("ACH");
            panel.CreateButtonClick();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            new UpdatePanelsCommonButtons().SaveButtonClick();

        }

        /// <summary>  This method only performs the basic Add which enters the CODe and the Profile Type and clicks Create. The specific profile type takes over actions from that point.</summary>
        /// <param name="code">The code.</param>
        /// <param name="profileType">The type.</param>
        public void AddKioskProfile(string code, string profileType)
        {
            new ModuleCommon().AddButtonClick();
            UpdatePanelProfile panel = new UpdatePanelProfile();
            panel.SetCode(code);
            panel.SelectProfileType(profileType);
            panel.CreateButtonClick();

            UpdateProfileKiosk updatePanelKioskProfile = new UpdateProfileKiosk();
            if (KioskSelectAllFeatures)
            {
                updatePanelKioskProfile.SetKioskAllFeatures();
            }

            if (SessionTimeoutSeconds != 0)
            {
                updatePanelKioskProfile.SetSessionTimeoutSeconds(SessionTimeoutSeconds);
            }

            if (KioskSelectAllowManualIDEntry)
            {
                updatePanelKioskProfile.SetEnableManualEntry(true);
            }

            if (!String.IsNullOrEmpty(KioskValidPass))
            {
                updatePanelKioskProfile.SetValidPassByTextbox(KioskValidPass);
            }

            if (KioskUseHouseholdCheckinOptions)
            {
                updatePanelKioskProfile.ClickUseHouseholdCheckInOption();
            }


            new UpdatePanelProfileIdSwipe().SaveButtonClick();
        }

        public void Add(string code, string profileType)
        {
            new ModuleCommon().AddButtonClick();
            UpdatePanelProfile panel = new UpdatePanelProfile();
            panel.SetCode(code);
            panel.SelectProfileType(profileType);
            panel.CreateButtonClick();

        }


        public void Delete(string code)
        {
            bool exists = new ModuleProfileManagement().IsExists(code);

            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new Exception("Cannot perform delete. Seat to delete does not exist.");
            }
            base.Delete();
        }


        public bool IsExists(string code)
        {
            return new ModuleProfileManagement().IsExists(code);
        }

        public bool IsClonable => true;

        public void EditProfile()
        {
            if (String.IsNullOrEmpty(Code))
            {
                throw new ApplicationException("CODE property not set for profile to edit");
            }

            new ModuleProfileManagement().IsExists(Code);
            new ModuleCommon().ChangeButtonClick();
            // edit pay code allow
            if (!String.IsNullOrEmpty(AllowPayCode))
            {
                new UpdatePanelProfilePayment().SetPayCodeByText(AllowPayCode);
            }

            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

    }
}
