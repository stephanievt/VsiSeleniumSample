using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class LockerRoomUIActions : ManagementActor, IManagementActor
    {

        public void Navigate()
        {
            string lockerRoomManagementNavigator = "Locker Room Management";
            PageHome.Instance.Navigate(lockerRoomManagementNavigator);
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();

            UpdatePanelLockerRoom panel = new UpdatePanelLockerRoom();
            panel.SetLockerRoomCode(code);
            panel.SaveButtonClick();
        }

        public void Delete(string code)
        {
            ModuleLockerRoom mod = new ModuleLockerRoom();
            bool exists = mod.IsExists(code);
            mod.SelectFirstRow();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new System.Exception("Cannot perform delete. Seat to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleLockerRoom().IsExists(code);
        }

        public bool IsClonable => true;
    }
}
