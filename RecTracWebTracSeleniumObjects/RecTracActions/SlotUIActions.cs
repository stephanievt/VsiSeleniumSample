using System;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class SlotUIActions : ManagementActor
    {
        private readonly string defaultHoursToAddStartTome = "8";
        private readonly string defaultHoursToAddEndTime = "9";
        private readonly string defaultMintoAdd = "0";
        private readonly int defaultSlots = 1;

        private readonly UpdatePanelSlotManagement.AmPm defaultAmPm = UpdatePanelSlotManagement.AmPm.AM;

        public void Navigate()
        {
            PageHome.Instance.Navigate("Slot Management");
        }
        /// <summary>
        /// This shoudl only be used for CrudClone. 
        /// </summary>

        public void AddDefaults()
        {
            UpdatePanelSlotManagement updt = new UpdatePanelSlotManagement();
            new ModuleCommon().AddButtonClick();
            updt.SetDate(DateTime.Today);
            updt.SetBeginTime(defaultHoursToAddStartTome, defaultMintoAdd, defaultAmPm);
            updt.SetEndTime(defaultHoursToAddEndTime, defaultMintoAdd, defaultAmPm);
            updt.SetTotalSlots(defaultSlots);
            updt.SetLocation(DefaultDataValuesConstants.Instance.FacilityWhole);
            updt.SaveButtonClick();


        }



        
    }
}
