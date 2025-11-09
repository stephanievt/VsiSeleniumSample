using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;

namespace RecTracWebTracSeleniumObjects.WebTracActions
{
    public class WebTracAuthActions
    {
        private IWebTracPageCommon webTracPageCommon;
        private IWebTracAccountSettings webTracAccountSettings;
        private IWebTracLogin webTracLoginPage;

        public WebTracAuthActions(Session currentSession)
        {
            if (currentSession.CurrentUI == Session.UI.Modern)
            {
                webTracPageCommon = new WebTracModernPageCommon();
                webTracAccountSettings = new WebTracModernAccountSettings();
                webTracLoginPage = new WebTracModernLogin();
            }
            else
            {
                webTracPageCommon = new WebTracPageCommon();
                webTracAccountSettings = new WebTracAccountSettings(); 
                webTracLoginPage = new WebTracLogin();
            }

        }


        public void Login(string userName, string password, bool doPageCheck = true)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            if (doPageCheck)
            {
                if (!webTracLoginPage.Visible)
                {
                    webTracPageCommon.LoginClick();
                }
            }
            else
            {
                webTracPageCommon.LoginClick();
            }

            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            webTracLoginPage.SetUserName(userName);
            webTracLoginPage.SetPassword(password);
            webTracLoginPage.LoginClick();
        }

        public void SetAccountSettingsOnLogin(string currentPassword, string  newEmail)
        {
            if (webTracAccountSettings.IsVisible())
            {
                webTracAccountSettings.SetCurrentPassword(currentPassword);
                webTracAccountSettings.SetNewEmail(newEmail);
                webTracAccountSettings.SetConfirmEmail(newEmail);
                webTracAccountSettings.Submit();
            }
        }
        public void SetAccountSettingsOnLogin(string currentPassword, string newPassword, string newEmail)
        {
            
            if (webTracAccountSettings.IsVisible())
            {
                webTracAccountSettings.SetCurrentPassword(currentPassword);
                webTracAccountSettings.SetNewPassword(newPassword);
                webTracAccountSettings.SetConfirmRetypePassword(newPassword);
                webTracAccountSettings.SetNewEmail(newEmail);
                webTracAccountSettings.SetConfirmEmail(newEmail);
                webTracAccountSettings.Submit();
            }
        }

        public bool InvalidLoginMessageDisplayed()
        {
            return webTracLoginPage.InvalidLoginDisplayed();
        }
    }
}
