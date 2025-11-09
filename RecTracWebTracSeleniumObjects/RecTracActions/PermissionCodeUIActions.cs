using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class PermissionCodeUIActions : ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("Permission Code Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            UpdatePanelPermissionCode panel = new UpdatePanelPermissionCode();
            panel.SetRecordCode(code);
            panel.SaveButtonClick();
            
        }

        public void Delete(string code)
        {
            ModulePermissionCodeManagement mod = new ModulePermissionCodeManagement();
            bool exists = mod.IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new System.Exception("Cannot perform delete. Item to delete does not exist.");
            }
            mod.DataGrid.SelectRow(1);
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModulePermissionCodeManagement().IsExists(code);
        }

        public bool IsClonable => true;
    }
}
