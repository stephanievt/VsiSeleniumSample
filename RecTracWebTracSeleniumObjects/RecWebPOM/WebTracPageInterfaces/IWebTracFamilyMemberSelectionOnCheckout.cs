using RecTracWebTracSeleniumObjects.InstanceDataModel;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebTracFamilyMemberSelectionOnCheckout
    {
        bool Displayed { get; }

        HouseholdMembersInfo Members { get; }

        void ContinueClick();
    }
}