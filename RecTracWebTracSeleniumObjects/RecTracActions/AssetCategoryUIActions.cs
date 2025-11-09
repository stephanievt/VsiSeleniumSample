using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class AssetCategoryUIActions : ManagementActor, IManagementActor
    {
        //defaults 
        private readonly UpdatePanelAssetCategory.AssetType assetType;

        public AssetCategoryUIActions()
        {
            assetType = UpdatePanelAssetCategory.AssetType.Facility;
        }

        public void Navigate()
        {
            PageHome.Instance.Navigate("Asset Category Management");
        }

        public UpdatePanelAssetCategory.AssetType AssetType => assetType;

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            UpdatePanelAssetCategory panel = new UpdatePanelAssetCategory();
            panel.SetAssetType(assetType);
            panel.SetCode(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            ModuleAssetCategory mod = new ModuleAssetCategory();
            mod.IsExists(code);
            mod.DataGrid.SelectRow(1);
            new ModuleCommon().DoDeleteEntire();
        }

        public bool IsExists(string code)
        {
            return new ModuleAssetCategory().IsExists(code);
        }

        public bool IsClonable => true;
    }
}
