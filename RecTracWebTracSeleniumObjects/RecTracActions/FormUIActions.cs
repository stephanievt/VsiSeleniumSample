using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class FormUIActions : ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("Form Management");
        }

        public void Add(string code)
        {
            ModuleFormManagement mgmt = new ModuleFormManagement();
            mgmt.AddButtonClick();
            UpdatePanelForm updt = new UpdatePanelForm();
            updt.SetRecordCode(code);
            updt.SetFormTypeByTextDefault();
            updt.SetWorkflowCodeDefault();
            updt.SaveButtonClick();
        }

        public void Delete(string code)
        {
            if (IsExists(code))
            {
                Delete();
            }
            else
            {
                throw new ApplicationException("Cannot delete item. Item does not exist.");
            }
        }

        public bool IsExists(string code)
        {
            ModuleFormManagement mgmt = new ModuleFormManagement();
            return mgmt.IsExists(code);
        }

        public bool IsClonable => false;

        public new void Delete()
        {
            new ModuleCommon().DeleteButtonClick();
            DialogInformation dlg = new DialogInformation();
            dlg.ClickButtonByButtonTitle(RectracDomStringConstants.ButtonYesTitle);
            // a delay is required here because selenium runs so fast that the next elements may not be ready to receive
            // input but also present so it does not fail to find the element
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }
    }
}
