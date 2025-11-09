using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class ServiceItemUIActions : ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            new PageHome().Navigate("Service Item Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            new UpdatePanelServiceItem().SetServiceItemCode(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();

        }

        public void Delete(string code)
        {
            bool exists = new ModuleServiceItemManagement().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new System.Exception("Cannot perform delete. Seat to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleServiceItemManagement().IsExists(code);
        }

        public bool IsClonable => true;
    }
}
