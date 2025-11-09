using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class RentalClassUIActions : ManagementActor, IManagementActor
    {

        private readonly TimeSpan DefaultTimeSpan = new TimeSpan(0, 0, 0);

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            new UpdatePanelRentalClass().SetRentalClass(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();

        }

        public void Add(RentalClassInfo rentalClass)
        {
            new ModuleCommon().AddButtonClick();
            UpdatePanelRentalClass page = new UpdatePanelRentalClass();
            page.SetRentalClass(rentalClass.Code);
            if (rentalClass.DefaultRentalDays != 0)
            {
                page.SetDefaultRentalDays(rentalClass.DefaultRentalDays);
            }

            if (rentalClass.DefaultBeginDate != DateTime.MinValue)
            {
                page.SetDefaultBeginDate(rentalClass.DefaultBeginDate);
            }

            if (rentalClass.DefaultEndDate != DateTime.MinValue)
            {
                page.SetDefaultEndDate(rentalClass.DefaultEndDate);
            }

            if (rentalClass.SundayDefaultBeginTime != DefaultTimeSpan)
            {
                page.SetSundayDefaultBeginTime(rentalClass.SundayDefaultBeginTime);
            }

            if (rentalClass.SundayDefaultEndTime != DefaultTimeSpan)
            {
                page.SetSundayDefaultEndTime(rentalClass.SundayDefaultEndTime);
            }

            if (rentalClass.MondayDefaultBeginTime != DefaultTimeSpan)
            {
                page.SetMondayDefaultBeginTime(rentalClass.MondayDefaultBeginTime);
            }

            if (rentalClass.MondayDefaultEndTime != DefaultTimeSpan)
            {
                page.SetMondayDefaultEndTime(rentalClass.MondayDefaultEndTime);
            }

            if (rentalClass.TuesdayDefaultBeginTime != DefaultTimeSpan)
            {
                page.SetTuesdayDefaultBeginTime(rentalClass.TuesdayDefaultBeginTime);
            }

            if (rentalClass.TuesdayDefaultEndTime != DefaultTimeSpan)
            {
                page.SetTuesdayDefaultEndTime(rentalClass.TuesdayDefaultEndTime);
            }

            if (rentalClass.WednesdayDefaultBeginTime != DefaultTimeSpan)
            {
                page.SetWednesdayDefaultBeginTime(rentalClass.WednesdayDefaultBeginTime);
            }

            if (rentalClass.WednesdayDefaultEndTime != DefaultTimeSpan)
            {
                page.SetWednesdayDefaultEndTime(rentalClass.WednesdayDefaultEndTime);
            }

            if (rentalClass.ThursdayDefaultBeginTime != DefaultTimeSpan)
            {
                page.SetThursdayDefaultBeginTime(rentalClass.ThursdayDefaultBeginTime);
            }

            if (rentalClass.ThursdayDefaultEndTime != DefaultTimeSpan)
            {
                page.SetThursdayDefaultEndTime(rentalClass.ThursdayDefaultEndTime);
            }

            if (rentalClass.FridayDefaultBeginTime != DefaultTimeSpan)
            {
                page.SetFridayDefaultBeginTime(rentalClass.FridayDefaultBeginTime);
            }

            if (rentalClass.FridayDefaultEndTime != DefaultTimeSpan)
            {
                page.SetFridayDefaultEndTime(rentalClass.FridayDefaultEndTime);
            }

            if (rentalClass.SaturdayDefaultBeginTime != DefaultTimeSpan)
            {
                page.SetSaturdayDefaultBeginTime(rentalClass.SaturdayDefaultBeginTime);
            }

            if (rentalClass.SaturdayDefaultEndTime != DefaultTimeSpan)
            {
                page.SetSaturdayDefaultEndTime(rentalClass.SaturdayDefaultEndTime);
            }


            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        /// <summary>This method looks for the non-default values and non-empty vaklues within the RentalClassInfo object and EDITS those values for the rentalClass CODE property provided.</summary>
        /// <param name="rentalClass">The rental class.</param>
        public void Edit(RentalClassInfo rentalClass)
        {
            if (!IsExists(rentalClass.Code)) // IsExists that passes performs a selection of the item in the grid
            {
                throw new ApplicationException("The rentcal class code was not found. Cannot edit.");

            }

            new ModuleCommon().ChangeButtonClick();
            UpdatePanelRentalClass updatePanel = new UpdatePanelRentalClass();
            //This method will be added to as tests require change to more values. There is no 
            // reason to add values which are not yet in use. This can grow.
            if (rentalClass.AllEndTimesSame)
            {
                updatePanel.SetAllDefaulEndTimes(rentalClass.SundayDefaultEndTime);
            }

            updatePanel.SaveButtonClick();
        }

        public void Delete(string code)
        {
            bool exists = new ModuleRentalClass().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new Exception("Cannot perform delete. Code to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleRentalClass().IsExists(code);
        }

        public void Navigate()
        {
            PageHome.Instance.Navigate("Rental Class Management");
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
