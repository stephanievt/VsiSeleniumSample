using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class FormWorkflowActions : ManagementActor, IManagementActor
    {

        private const string defaultInitialStatus = "FormStatus1";

        public void Navigate()
        {
            PageHome.Instance.Navigate("Form Workflow Management");
        }

        public void Add(string code)
        {
            ModuleFormWorkflowManagement mgt = new ModuleFormWorkflowManagement();
            mgt.AddWorkflowButtonClick();
            UpdatePanelFormWorkflow updt = new UpdatePanelFormWorkflow();
            updt.SetWorkflowCode(code);
            updt.SetInitialFormStatusByText(defaultInitialStatus);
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
            ModuleFormWorkflowManagement mgtm = new ModuleFormWorkflowManagement();
            return mgtm.IsExists(code);
        }

        public bool IsClonable => true;

        public new void Delete()
        {
            new ModuleCommon().MoreButtonClick();
            new ModuleFormWorkflowManagement().DeleteWorkFlowButtonClick();
            DialogInformation dlg = new DialogInformation();
            dlg.ClickButtonByButtonTitle(RectracDomStringConstants.ButtonYesTitle);
            // a delay is required here because selenium runs so fast that the next elements may not be ready to receive
            // input but also present so it does not fail to find the element
            Thread.Sleep(GenericConstantHelper.MediumTimeout);

        }
    }
}
