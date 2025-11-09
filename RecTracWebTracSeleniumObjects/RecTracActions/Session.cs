using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class Session
    {
        private string url;
        private string userName;
        private string password;
        private Browsers forceBrowser = Browsers.Unspecified;
        private string webtracUrl;
        private UI currentUI;
        private readonly TestConfig testConfig;
        private readonly string outputFileAndPath;

        // It is desirable to attempt to CLOSE rectrac in an error handler even if it has been previously
        // been closed. If rectrac is loaded, the perform the close. Else do nothing.
        private bool IsRecTracLoaded; 
                                    

        public enum UI
        {
            Legacy,
            Modern
        }

        public Session(TestConfig testConfig)
        {
            currentUI = UI.Modern; // default to modern as with RecTrac and first created WebTrac tests
            this.testConfig = testConfig;
        }

        public Session(TestConfig testConfig, string outputSubFolder) : this(testConfig)
        {
            this.outputFileAndPath = outputSubFolder;
            
        }

        public int RunIdForReleaseRun
        {
            get
            {
                string workingDirectory = Environment.CurrentDirectory;
                string text = System.IO.File.ReadAllText(workingDirectory + "\\RunIdForTestRail.txt");
                return Convert.ToInt32(text);
            }
        }

        public UI CurrentUI
        {
            get
            {
                return currentUI;
            }
            set
            {
                currentUI = value;
            }
        }

        /// <summary>
        /// If you desire to force a specific browser for a test, either for the purpose of debugging or for some aberation in 
        /// application behavior for a specific browser, set the browser here. The standard open method that is used for tests will use the 
        /// ForceBrowser setting if set.
        /// </summary>
        /// <value>The force browser.</value>
        public Browsers ForceBrowser
        {
            set => forceBrowser = value;
            
        }


        /// <summary>Standard opening sequence.:
        /// - Loads the RecTrac app in desired browser.
        /// - Logins in.
        /// - Checks for session and accepts session. If session existed, log out and log back in.</summary>
        private void RecTracOpenStandard(Browsers browser, string url, string userName, string password)
        {
            // all open methods call this method
            IsRecTracLoaded = true;

            // instance save of user name and password for future recovery if needed.
            this.userName = userName;
            this.password = password;
            this.url = url;
            BrowserWindow browserInstance = BrowserWindow.GetInstance(outputFileAndPath);
            browserInstance.TestConfig = testConfig;

            if (forceBrowser != Browsers.Unspecified)
            {
                browserInstance.BrowserForcedByTest = true;
            }

            browserInstance.Browser = browser;
            browserInstance.Url = url;
            browserInstance.Load();

            AuthentActions.Instance.Login(userName, password);

            Thread.Sleep(GenericConstantHelper.LongTimeout * 4);
            Console.WriteLine("Is continue on session" + PageLogin.Instance.IsContinueOnSession.ToString());
            if (PageLogin.Instance.IsContinueOnSession)
            {
                PageLogin.Instance.ContinueOnSession();
                AuthentActions.Instance.LogoutEndSession();
                AuthentActions.Instance.Login(userName, password);
            }

        }

        public void WebtracOpenStandard()
        {
            
            if (this.CurrentUI == UI.Legacy)
            {
                webtracUrl = testConfig.WebTracUrl;
            }
            else
            {
                webtracUrl = testConfig.WebTracUrlModern;
            }

            BrowserWindow.GetInstance().TestConfig = testConfig;
            LoadBrowser(webtracUrl);
        }

        public void WebTracOpenCardConnect()
        {
            
            if (this.CurrentUI == UI.Legacy)
            {
                webtracUrl = testConfig.WebTracLegacyCardConnect;
            }
            else
            {
                webtracUrl = testConfig.WebTracModernCardConnect;

            }

            LoadBrowser(webtracUrl);
        }

        // This is the first time to go directly to config rather than passing this kind of value in.
        // I think this is the right way to go but I want you fearless reviewer to look and see if there is
        // a good reason not to.
        public void RecTracOpenStandard()
        {
            string recTracUrl = testConfig.Url;
            string recTracUser = testConfig.User;
            string recTracPassword = testConfig.Password;

            RecTracOpenStandardAnyBrowser(recTracUrl, recTracUser, recTracPassword);

        }
        public void LoadBrowser(string url)
        {
            Browsers browser;
            if (forceBrowser == Browsers.Unspecified)
            {
                Random random = new Random(Guid.NewGuid().GetHashCode());
                int randomNumber = random.Next(0, 3);

                browser = (Browsers)randomNumber;
            }
            else
            {
                browser = forceBrowser;
            }
            BrowserWindow browserInstance = BrowserWindow.GetInstance();
            browserInstance.TestConfig = testConfig;
            browserInstance.Browser = browser;
            browserInstance.Url = url;
            browserInstance.Load();
        }
        /// <summary>
        /// This loads the specified URL from a randomly selected browser in the browser enum. It is very important to not only run tests for the different browsers we support, but confirm the tests themselves remain stably cross browser compliant.
        /// This method is called by other open methods.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="userName">User for the login screen.</param>
        /// <param name="password">Password for the login screen .</param>
        public void RecTracOpenStandardAnyBrowser(string url, string userName, string password)
        {
            Browsers browser;
            if (forceBrowser == Browsers.Unspecified)
            {
                Random random = new Random(Guid.NewGuid().GetHashCode());
                int randomNumber = random.Next(0, 3);

                browser = (Browsers)randomNumber;
            }
            else
            {
                browser = forceBrowser;
            }
            RecTracOpenStandard(browser, url, userName, password);
            
        }

        public void RecTracOpenStandardAnyBrowser()
        {
            url = testConfig.Url;
            userName = testConfig.User;
            password = testConfig.Password;
            RecTracOpenStandardAnyBrowser(url, userName, password);
        }

        public void RecTracCloseStandard()
        {
            if (IsRecTracLoaded)
            {
                AuthentActions.Instance.LogoutEndSession();
                BrowserWindow.GetInstance().Close();
                IsRecTracLoaded = false;
            }
        }

        public void RecoverSessiononError()
        {
            this.RecTracCloseStandard();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            this.RecTracOpenStandardAnyBrowser(this.url, this.userName, this.password);
        }


        // returns path and file name of screen shot.
        public void CloseBrowser()
        {
            BrowserWindow.GetInstance().Close();
            
        }

        public void DoDelayForTimerPoll()
        {
            Thread.Sleep(DefaultDataValuesConstants.Instance.TimerPollingWait);
        }

    }
}
