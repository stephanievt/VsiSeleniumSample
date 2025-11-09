using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class CymsStaffUIActions :ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("CYMS Staff Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            new UpdatePanelCymsStaff().SetRecordCode(code);
            new UpdatePanelCymsStaff().SetStatus(true);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            bool exists = new ModuleCymsStaffManagement().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new Exception("Cannot perform delete. Seat to delete does not exist.");
            }
            new ModuleCommon().DeleteButtonClick();
            DialogInformation dlg = new DialogInformation();
            dlg.ClickButtonByButtonTitle(RectracDomStringConstants.ButtonYesTitle);
            // a delay is required here because selenium runs so fast that the next elements may not be ready to receive
            // input but also present so it does not fail to find the element
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public bool IsExists(string code)
        {
            return new ModuleCymsStaffManagement().IsExists(code);
        }

        public bool IsClonable => false;
    }
}
