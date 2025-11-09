using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class TripUIActions : ManagementActor, IManagementActor
    {
        private static readonly string NAVIGATOR = "Trip Management";


        public bool IsClonable => false;

        public void Navigate()
        {
            PageHome.Instance.Navigate(NAVIGATOR);
        }

        public void Add(string code)
        {
            UpdatePanelTrip panel = new UpdatePanelTrip();

            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            panel.SetTripCode(code);
            TripInfo tripInfo = new TripInfo();
            panel.SetDepartureDate(tripInfo.DepartureDate);
            panel.SetReturnDate(tripInfo.ReturnDate);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            bool exists = new ModuleTripManagement().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new System.Exception("Cannot perform delete. Seat to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleTripManagement().IsExists(code);
        }

    }
}
