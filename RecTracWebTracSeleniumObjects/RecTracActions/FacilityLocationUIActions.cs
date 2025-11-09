using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class FacilityLocationUIActions : ManagementActor, IManagementActor
    {
        private static readonly string NAVIGATOR = "Location Management";
        private static readonly string NAVIGATOR_ALT = "Facility Location Management";
        private readonly UpdatePanelFacilityLocation panel = new UpdatePanelFacilityLocation();
        private readonly ModuleFacilityLocationManagement module = new ModuleFacilityLocationManagement();
        
        public void Navigate()
        {
            // For whatever reason, the text keeps bouncing between these 2.
            try
            {
                PageHome.Instance.Navigate(NAVIGATOR);
                
            }
            catch (NoSuchElementException)
            {
                PageHome.Instance.ClickMenuButton();
                PageHome.Instance.Navigate(NAVIGATOR_ALT);
            }
        }

        public void NavigateInquiry()
        {
            string nav = "Location Inquiry";
            string nav2 = "Facility Location Inquiry";
            try
            {
                PageHome.Instance.Navigate(nav);
            }
            catch (NoSuchElementException)
            {
                PageHome.Instance.ClickMenuButton();
                PageHome.Instance.Navigate(nav2);
            }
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
            SelectLocationInGrid(code);
            base.Delete();
        }

        public void SelectLocationInGrid(string code)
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
