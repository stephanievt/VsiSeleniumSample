using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class ContractUIActions : ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("Contract Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            if (dlg.Displayed)
            {
                dlg.ContinueButtonClick();
            }
            UpdatePanelContract update = new UpdatePanelContract();
            update.SetContractCode(code);
            update.SetHouseholdNumByTextbox();
            update.SetInstallmentBillingTemplate(UpdatePanelContract.InstallmentBillingTemplate.AlwaysCharge);
            update.SaveButtonClick();

        }

        public void Delete(string code)
        {
            ModuleContractManagement mod = new ModuleContractManagement();
            mod.DoContractCodeFilter(code);
            mod.DataGrid.SelectRow(1);
            base.Delete();
        }

        public bool IsExists(string code)
        {
            ModuleContractManagement mod = new ModuleContractManagement();
            return mod.IsExists(code);
        }

        public bool IsClonable => true;
    }
}
