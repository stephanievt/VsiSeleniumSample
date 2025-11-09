using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    class FacilityClassificationUIActions : ManagementActor, IManagementActor
    {

        private static readonly string NAVIGATOR = "Facility Class Management";

        private readonly UpdatePanelFacilityClass panel = new UpdatePanelFacilityClass();
        private readonly ModuleFacilityClassManagement module = new ModuleFacilityClassManagement();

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

            panel.SetCode(code);
            panel.SaveButtonClick();
        }

        public void Delete(string code)
        {
            SelectClassInGrid(code);
            base.Delete();

        }

        public void SelectClassInGrid(string code)
        {
            bool exists = module.IsExists(code);
            if (!exists)
            {
                throw new System.Exception("Cannot select desired item. Seat does not exist.");
            }
            module.DataGrid.SelectRow(1);
        }

        public bool IsExists(string code)
        {
            return module.IsExists(code);
        }

        public bool IsClonable => true;
    }
}
