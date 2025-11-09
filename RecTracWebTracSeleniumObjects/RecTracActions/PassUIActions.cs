using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class PassUIActions : ManagementActor, IManagementActor
    {

        private readonly ModulePassManagement modPassMgmt = new ModulePassManagement();
        private readonly UpdatePanelPass panelPass = new UpdatePanelPass();

        public bool AskCrossRefDuringPurchase { get; set; }

        public int DefaultPeriod { get; set; } = 0;

        public void Navigate()
        {
            string passManagementNaviator = "Pass Management";
            PageHome.Instance.Navigate(passManagementNaviator);
        }

        public void Add(string code)
        {
            modPassMgmt.AddDailyPassButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            panelPass.SetPassCode(code);
            panelPass.SaveButtonClick();

        }

        public void AddMembershipPass(string code)
        {
            modPassMgmt.AddMembershipPassButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            panelPass.SetPassCode(code);
            panelPass.SetShortDescription(code);
            if (AskCrossRefDuringPurchase)
            {
                panelPass.AskCrossReferenceCheckClick();
            }

            if (DefaultPeriod != 0)
            {
                panelPass.SetDefaultPeriod(DefaultPeriod);
            }

            panelPass.SaveButtonClick();

        }



        public void Delete(string code)
        {
            SelectPassInGrid(code);
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return modPassMgmt.IsExists(code);
        }

        public void SelectPassInGrid(string value)
        {
            bool exists = modPassMgmt.IsExists(value);
            if (!exists)
            {
                throw new System.Exception("Cannot select desired item. Seat does not exist.");
            }
            modPassMgmt.DataGrid.SelectRow(1);
        }

        public bool IsClonable => true;


    }
}
