using System;
using System.Collections.ObjectModel;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class PageLogin
    {
        // ReSharper disable once RedundantDefaultMemberInitializer - It seems much clearer that this is the instance for the singleton
        private static PageLogin instance = null;
        private readonly By lookupRoot = By.Id("ng-login-container");
        private readonly By byHeader = By.TagName("h1");
        private readonly By byUserName = By.Name("username");
        private readonly By byPassword = By.Name("password");
        private readonly By bySignIn = By.TagName("button"); // only button on screen. Not often a good plan, but works here.
        private readonly By byContinue = By.XPath("//button[text()='Continue']");
        private const string LoginContinue = "Login Prompts";
        private readonly IWebDriver driver;

        private PageLogin()
        {
            driver = BrowserWindow.GetInstance().Driver;
        }

        public static PageLogin Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new PageLogin();
                }
                return instance;
            }
        }

        public string Navigator => string.Empty;

        public bool IsLoginInvalidUserNamePassword
        {
            get
            {
                By by = By.XPath("//span[text()='Invalid UserName/Password.']");
                Element ele = new Element(by);
                return ele.Visible;
            }
        }
        public string GetHeader(bool withWait)
        {
            ReadOnlyCollection<IWebElement> localLookupRoot;

            // This function gets the header on the LOGIN page.
            // One if its uses is to check for the SESSION CONTINUE. 
            // What can happen is that the login page with the lookupRoot element is still present at the
            // time of seeking it but gone by the time the byHeader element is sought.
            // This results in a runtime error. So an option to wait is added.
            if (withWait) Thread.Sleep(GenericConstantHelper.MediumTimeout);
            try
            {
                localLookupRoot = driver.FindElements(this.lookupRoot);
            }
            catch (Exception)
            {
                return "";
            }

            if (localLookupRoot.Count == 0)
            {
                return "";
            }

            return driver.FindElement(byHeader).Text;
        }

        public bool IsContinueOnSession
        {
            get
            {
                try
                {
                    if (GetHeader(true) == LoginContinue)
                    {
                        return true;
                    }
                }
                catch (Exception)
                {
                    return false;
                }

                return false;
            }
        }

        public void ContinueOnSession()
        {
            if (IsContinueOnSession)
            {
                driver.FindElement(byContinue).Click();
            }
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Console.WriteLine("Continue on Session Complete");
        }

        public bool IsUserNameVisible
        {
            get
            {
                Textbox txtUserName = new Textbox(byUserName);
                return txtUserName.Visible;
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

        public void SignInClick()
        {
            Button btnSignIn = new Button(bySignIn);
            btnSignIn.Click();
        }
    }
}
