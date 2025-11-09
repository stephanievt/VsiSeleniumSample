using RecTracWebTracSeleniumObjects.InstanceDataModel;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebTracInventorySearch
    {
        bool Displayed { get; }
        InventoryItemsInfo GetInventoryItemsFromList();
    }
}
