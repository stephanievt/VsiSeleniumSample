using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class FacilityUIActions : ManagementActor, IManagementActor
    {

        private static readonly string NAVIGATOR = "Facility Management";

        private readonly UpdatePanelFacility panel = new UpdatePanelFacility();
        private readonly ModuleFacilityManagement module = new ModuleFacilityManagement();


        public void Navigate()
        {
            PageHome.Instance.Navigate(NAVIGATOR);
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            if (dlg.Displayed)
            {
                dlg.ContinueButtonClick();
            }

            panel.SetFacilityClassByText(DefaultDataValuesConstants.Instance.FacilityClass);
            panel.SetFacilityLocationByText(DefaultDataValuesConstants.Instance.FacilityLocation);
            panel.SetFacilityCode(code);

            panel.SaveButtonClick();
        }

        public void Delete(string code)
        {
            SelectFacilityInGrid(code);
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return module.IsExists(code);
        }

        public bool IsClonable => true;

        public void SelectFacilityInGrid(string code)
        {
            bool exists = module.IsExists(code);
            if (!exists)
            {
                throw new System.Exception("Cannot select desired item. Seat does not exist.");
            }
            module.DataGrid.SelectRow(1);
        }

        public void Change(string code)
        {
            module.DoPrimaryFilter(code);
            new ModuleCommon().ChangeButtonClick();
            panel.SetChangeValue(code);
            panel.SaveButtonClick();

        }
    }
}
