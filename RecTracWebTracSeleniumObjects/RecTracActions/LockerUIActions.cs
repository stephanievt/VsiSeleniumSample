using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class LockerUIActions : ManagementActor, IManagementActor
    {
        private string lockerRoomCode;


        public LockerUIActions(string lockerRoomCode)
        {
            this.lockerRoomCode = lockerRoomCode;
        }

        public LockerUIActions()
        {
            this.lockerRoomCode = DefaultDataValuesConstants.Instance.LockerRoomCode;
        }

        public string LockerRoomCode
        {
            get => lockerRoomCode;
            set => lockerRoomCode = value;
        }

        public void Navigate()
        {
            if (String.IsNullOrEmpty(lockerRoomCode))
            {
                throw new ApplicationException("Cannot navigate to locker without a locker room to select. Error in test.");
            }

            LockerRoomUIActions actions = new LockerRoomUIActions();
            actions.Navigate();
            bool exists = actions.IsExists(lockerRoomCode);
            if (!exists)
            {
                throw new ApplicationException("Cannot navigate to Locker for desired Locker Room. Locker room does not exist.");
            }
            Console.WriteLine("Before locker management button click.");
            new ModuleLockerRoom().LockerManagementButtonClick();
            Console.WriteLine("After locker management button click.");
            // Close locker room management tab.
            new ModuleCommon().CloseTabByTitle(RectracDomStringConstants.LockerRoomManagementTabTitle);
            Console.WriteLine("Locker Room Management tab closed.");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            if (dlg.Displayed)
            {
                dlg.ContinueButtonClick();
            }

            new UpdatePanelLocker().SetLockerCode(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            ModuleLocker mod = new ModuleLocker();
            bool exists = mod.IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new Exception("Cannot perform delete. Seat to delete does not exist.");
            }
            mod.DataGrid.SelectRow(1);
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleLocker().IsExists(code);
        }

        public bool IsClonable => true;
    }
}
