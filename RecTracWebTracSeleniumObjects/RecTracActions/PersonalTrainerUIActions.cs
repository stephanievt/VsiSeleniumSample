using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class PersonalTrainerUIActions : ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("Staff Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            UpdatePanelStaff pan = new UpdatePanelStaff();
            pan.SetCode(code);
            pan.CheckPersonalTrainerFlag();
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            bool exists = new ModuleStaffManagement().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new System.Exception("Cannot perform delete. Seat to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleStaffManagement().IsExists(code);
        }

        public bool IsClonable => true;
    }
}
