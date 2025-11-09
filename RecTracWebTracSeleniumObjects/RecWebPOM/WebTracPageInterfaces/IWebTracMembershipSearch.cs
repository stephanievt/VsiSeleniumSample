using RecTracWebTracSeleniumObjects.InstanceDataModel;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebTracMembershipSearch
    {
        bool Displayed { get; }
        MembershipsInfo GetMembershipsFromList();
    }
}
