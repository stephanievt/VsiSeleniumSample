using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DetailWebUsernameUpdate
    {
        private static readonly By byUserName = By.XPath("//input[starts-with(@id, 'webusername_username')]");
        private static readonly By byPassword = By.XPath("//input[starts-with(@id, 'webusername_password')]");
        private static readonly By byConfirmPassword = By.XPath("//input[starts-with(@id, 'webusernameupdate_confirmpassword')]");
        private static readonly By bySaveButton = By.XPath("//button[starts-with(@id, 'webusernameupdate_buttonsave')]");

        private static DetailWebUsernameUpdate instance;

        private DetailWebUsernameUpdate()
        {

        }

        public static DetailWebUsernameUpdate Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new DetailWebUsernameUpdate();
                }
                return instance;
            }
        }

        public void SetUserName(string userName)
        {
            Textbox txtUserName = new Textbox(byUserName);
            txtUserName.SetText(userName);
        }

        public void SetPassword(string password)
        {
            Textbox txtPassword = new Textbox(byPassword);
            txtPassword.SetText(password);
        }

        public void SetConfirmPassword(string confirmPassword)
        {
            Textbox txtConfirmPassword = new Textbox(byConfirmPassword);
            txtConfirmPassword.SetText(confirmPassword);
        }

        public void Save()
        {
            Button btnSave = new Button(bySaveButton);
            btnSave.Click();
        }
    }
}
