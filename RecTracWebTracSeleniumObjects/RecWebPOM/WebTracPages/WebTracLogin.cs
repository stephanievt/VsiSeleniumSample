using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracLogin : IWebTracLogin
    {

        private static readonly By byUserName = By.Name("weblogin_username");
        private static readonly By byPassword = By.Name("weblogin_password");
        private static readonly By byLoginButton = By.Name("weblogin_buttonlogin");

        private static readonly By byInvalidLoginMessage =
            By.XPath("//p[text()='You Have Entered the Wrong Login or Password. Please retry.']");

        public bool Visible
        {
            get
            {
                                                                                  
                By by = By.XPath("//h4[starts-with(@class, 'header') and text()='WebTrac Login']");
                Element ele = new Element(by);
                return ele.Visible;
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

        public void SetPassword(string password, Textbox.KeyToPress keyToPress)
        {
            Textbox txtPassword = new Textbox(byPassword);
            txtPassword.SetText(password, keyToPress);
        }

        public void LoginClick()
        {
            Button btnLogin = new Button(byLoginButton);
            btnLogin.Click();
        }

        public bool InvalidLoginDisplayed()
        {
            Element ele = new Element(byInvalidLoginMessage);
            return ele.Visible;
        }

    }
}
