using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class FeeManagementUIActions : ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("Fee Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            if (dlg.Displayed)
            {
                dlg.ContinueButtonClick();
            }
            UpdatePanelFee updateFee = new UpdatePanelFee();
            updateFee.SetFeeDescription(code);
            updateFee.SetRevenueGlCodeDefault();
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            ModuleFeeManagement modFee = new ModuleFeeManagement();

            bool exists = modFee.IsExists(code);
            modFee.DataGrid.SelectRow(1);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new Exception("Cannot perform delete. Seat to delete does not exist.");
            }
            new ModuleCommon().MoreButtonClick();
            new ModuleCommon().DeleteButtonClick();
            DialogInformation dlg = new DialogInformation();
            dlg.ClickButtonByButtonTitle(RectracDomStringConstants.ButtonYesTitle);
            // a delay is required here because selenium runs so fast that the next elements may not be ready to receive
            // input but also present so it does not fail to find the element
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public bool IsExists(string code)
        {
            ModuleFeeManagement modFee = new ModuleFeeManagement();
            return modFee.IsExists(code);

        }

        public bool IsClonable => false;
    }
}
