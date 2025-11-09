using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class RecipeInventoryUIActions : ManagementActor, IManagementActor
    {
        private readonly ModuleInventory modInventory = new ModuleInventory();
        private readonly UpdatePanelPosInventory panelInventory = new UpdatePanelPosInventory();

        public void Navigate()
        {
            PageHome.Instance.Navigate("Inventory Management");
        }

        public void Add(string code)
        {
            modInventory.ClickAddRecipeItemButton();


            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            panelInventory.SetInventoryCode(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            modInventory.DoPrimaryFilter(code);
            base.Delete();
        }

        public bool IsExists(string code)
        {
            throw new System.NotImplementedException();
        }

        public bool IsClonable => true;
    }
}
