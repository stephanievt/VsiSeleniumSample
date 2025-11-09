using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class UserUIActions
    {
        private static UserUIActions instance;

        private UserUIActions()
        {

        }

        public static UserUIActions Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new UserUIActions();
                }

                return instance;
            }
        }

        public void Navigate()
        {
            string navigator = "User Management";
            PageHome.Instance.Navigate(navigator);
        }

        public void CloneUser(string userToClone, string newUserName)
        {
            if (new ModuleUserManagement().IsExists(userToClone))
            {
                new ModuleCommon().CloneButtonClick();
                DialogFileMaintenanceClone dlg = new DialogFileMaintenanceClone();
                dlg.SetNewRecordCodeList(newUserName);
                dlg.ContinueButtonClick();

                dlg.ClickButtonByButtonTitle(RectracDomStringConstants.ProcessButtonTitle);
                Dialog dlgSuccess = new Dialog(RectracDomStringConstants.SuccessDialogTitle);
                dlgSuccess.CloseDialogByCloseButton();
            }

        }
    }
}
