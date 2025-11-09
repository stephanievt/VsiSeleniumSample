using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class HouseholdUIActions : ManagementActor, IManagementActor
    {
        
        private readonly string navString = "Household Management";
        private readonly string navInquiry = "Household Inquiry";

        private readonly UpdatePanelHousehold panel = new UpdatePanelHousehold();
        private readonly ModuleHouseholdManagement module = new ModuleHouseholdManagement();

        public void NavigateInquiry()
        {
            PageHome.Instance.Navigate(navInquiry);
        }
        public void Add(HouseholdInfo household)
        {
            new ModuleCommon().AddButtonClick();
            panel.SetFirstName(household.PrimaryFirstName);
            panel.SetLastName(household.PrimaryLastName);


            foreach (var member in household.HouseholdMembers)
            {
                if (member.HouseholdLevel != HouseholdLevel.Primary)
                {
                    if (member.IsSecondaryGuardian)
                    {
                        panel.ClickAddSecondaryGuardianButton();
                        panel.SetSecondaryGuardianFirstName(member.FirstName);
                        panel.SetSecondaryGuardianLastName(member.LastName);
                    }
                    else
                    {
                        panel.ClickNewMemberButton();
                        Thread.Sleep(GenericConstantHelper
                            .LongTimeout); // give the page time to update for addition of second member.
                        panel.SetLatestNewMemberFirstName(member.FirstName);
                        panel.SetLatestNewMemberLastName(member.LastName);
                    }
                }
            }


            // if webtrac user name is present, add that data to the household.
            if (!string.IsNullOrEmpty(household.WebTracUserName))
            {
                panel.OpenWebDetails();
                DetailWebUsernameUpdate.Instance.SetUserName(household.WebTracUserName);
                DetailWebUsernameUpdate.Instance.SetPassword(household.WebTracPassword);
                DetailWebUsernameUpdate.Instance.SetConfirmPassword(household.WebTracConfirmPassword);
                DetailWebUsernameUpdate.Instance.Save();

            }
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }


        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            panel.SetFirstName(code);
            panel.SetLastName(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            Select(code);
            module.DeleteClick();
        }

        public bool IsExists(string lastName)
        {
            return module.IsExists(lastName);
        }


        public void Select(string code)
        {
            IsExists(code);
            module.DataGrid.SelectRow(1);

        }

        public void Navigate()
        {
            PageHome.Instance.Navigate(navString);
        }

        public bool IsClonable => false;

        public int GetHouseholdId(string lastName, string firstName)
        {
            return module.GetHouseholdNum(lastName, firstName);
        }

        public void SelectHousehold(string lastName)
        {
            module.DoFilter(lastName, ModuleHouseholdManagement.LookupBy.HouseholdLastName);
        }
    }
}
