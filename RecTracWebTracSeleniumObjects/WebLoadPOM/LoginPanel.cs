using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.WebLoadPOM
{
    public class LoginPanel
    {
        private static LoginPanel instance;

        private LoginPanel()
        {

        }

        public static LoginPanel Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new LoginPanel();
                }

                return instance;
            }
        }

        public void LoginNameSet(string value)
        {
            By by = By.XPath("//input[@name='username']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void PasswordSet(string value)
        {
            By by = By.XPath("//input[@id='inputPassword']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SignInButtonClick()
        {
            By by = By.XPath("//button[text()='Sign in']");
            Button btn = new Button(by);
            btn.Click();

        }
    }
}
