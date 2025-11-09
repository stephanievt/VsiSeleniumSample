using System;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    class FormWorkflowTransitionActions : ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("Form Workflow Management");
        }

        public void Add(string code)
        {
            // need a workflow item first
            FormWorkflowActions frmAct = new FormWorkflowActions();
            frmAct.Add(code);
            // code is not necessary/approriate for this item type but is part of the crudclone interface structure. Just ignore.
            Add();
        }

        public void Add()
        {
            ModuleFormWorkflowTransitionManagement mgmt = new ModuleFormWorkflowTransitionManagement();
            mgmt.AddButtonClick();
            UpdatePanelFormWorkflowTransition updt = new UpdatePanelFormWorkflowTransition();
            updt.SaveButtonClick();
        }

        public void Delete(string code)
        {
            // delete for default step. Ignore code.
            ModuleFormWorkflowTransitionManagement mgmt = new ModuleFormWorkflowTransitionManagement();
            if (IsExists(mgmt.defaultStep))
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
            ModuleFormWorkflowTransitionManagement mgmt = new ModuleFormWorkflowTransitionManagement();
            return mgmt.IsExists(mgmt.defaultStep);
        }

        public bool IsClonable => false;
    }
}
