using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    /// <summary>  This class contains ACTIONS around authentication and de-authentication like loggging in to RecTrac and logging out of RecTrac.</summary>
    public class AuthentActions
    {
        private static AuthentActions instance;

        private AuthentActions()
        {

        }

        public static AuthentActions Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new AuthentActions();
                }

                return instance;
            }
        }
        public void Login(string userName, string password)
        {
            PageLogin.Instance.SetUserName(userName);
            PageLogin.Instance.SetPassword(password);
            PageLogin.Instance.SignInClick();
        }

        public void LogoutEndSession()
        {
            PageHome.Instance.ClickBtnLogoutEndSession();
            // if item in cart dialog displayed, click yes to abandon cart items
            // can imagine we may need to add handling of other dialogs for logging 
            // out and cleaning a session. We can handle these as they arise.
            DialogInformation dlgInfo = new DialogInformation();
            if (dlgInfo.Displayed)
            {
                dlgInfo.YesButtonClick();
            }
        }
    }
}
