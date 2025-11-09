using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class RentalItemUIActions : ManagementActor, IManagementActor
    {

        public void Add(string code) 
        {
            Add(code, DefaultDataValuesConstants.Instance.RentalClass);
        }

        public void Add(string itemCode, string rentalClassCode)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            new UpdatePanelRentalItem().SetRentalItem(itemCode);
            new UpdatePanelRentalItem().SetRentalClassByText(rentalClassCode);
            new UpdatePanelsCommonButtons().SaveButtonClick();

        }

        public void Add(RentalItemInfo rentalItem)
        {
            
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            UpdatePanelRentalItem updatePanel = new UpdatePanelRentalItem();
            updatePanel.SetRentalItem(rentalItem.Code);
            updatePanel.SetRentalClassByText(rentalItem.RentalClass.Code);
            if (!String.IsNullOrEmpty(rentalItem.LongDesc))
            {
                updatePanel.SetLongDescription(rentalItem.LongDesc);
            }

            if (!String.IsNullOrEmpty(rentalItem.ShortDesc))
            {
                updatePanel.SetShortDescription(rentalItem.ShortDesc);

            }
            if (rentalItem.Quantity != 0)
            {
                updatePanel.SetQuantity(rentalItem.Quantity);
            }
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            bool exists = new ModuleRentalItem().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new Exception("Cannot perform delete. Code to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleRentalItem().IsExists(code);
        }

        public void Navigate()
        {
            PageHome.Instance.Navigate("Rental Item Management");
        }

        public bool IsClonable
        {
            get
            {
                return true;
            }
        }
    }
}
