using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class PageHome
    {
        private static PageHome instance;
        // ReSharper disable once NotAccessedField.Local
        private IWebDriver driver;
        private static readonly By byLogoutEndSession = By.XPath("//button[@aria-label='Logout and End Session']");
        private static readonly By byMenu = By.XPath("//button[@aria-label='Menu']");
        private static readonly By byFilterMenu = By.CssSelector("#applications-popout > div.sidebar-popout-body > input");
        private static readonly By byIcon = By.XPath("//button[@aria-label='Notifications']");
        private int retryCount;

        //private PageHome()
        public PageHome()
        {
            driver = BrowserWindow.GetInstance().Driver;
        }

        public static PageHome Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new PageHome();
                }
                return instance;
            }
        }

        public void UserDetailsClick()
        {
            By by = By.XPath("//button[@aria-label='User Details']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ClickBtnLogoutEndSession()
        {

            Button btnLogoutEndSession = new Button();

            btnLogoutEndSession.Finder = byLogoutEndSession;
            btnLogoutEndSession.Click();
        }

        public void Navigate(string navigateText)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Button btnMenu = new Button(byMenu);

            try
            {
                btnMenu.Click();
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("No such element exception caught with retryCount = " + retryCount.ToString());
                if (retryCount < 5)
                {
                    retryCount++;
                    Navigate(navigateText);

                }
                else
                {
                    Console.WriteLine("retry count exceeded. No such element exception rethrown.");
                    throw;
                }

                
            }

            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            //Console.WriteLine("Intermittent problem finding the text box for navigation. Added sleep. If persists, find better solution. ");
            Textbox txtFilterMenu = new Textbox(byFilterMenu);
            txtFilterMenu.SetText(navigateText);

            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            // specifically built xPath
            By by = By.XPath("//button[@title='" + navigateText + "']");
            Button btn = new Button(by);
            btn.Click();

        }

        public void ClickMenuButton()
        {
            Button btnMenu = new Button(byMenu);
            btnMenu.Click();
        }

        public void SetTextFilterMenu(string text)
        {
            Textbox txtFilterMenu = new Textbox(byFilterMenu);
            txtFilterMenu.SetText(text);
        }

        public void ClickItemButton(string item)
        {
            By by = By.XPath("//button[@title='" + item + "']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ClickNotificationIconAndWaitForNotificationCount(int entryCount = 1)
        {
            int maxRetry = 10;

            Button btn = new Button(byIcon);
            btn.Click();
            // assumption is that ANY notifications present is what is being waited for...
            // ReSharper disable once LocalVariableHidesMember
            int retryCount = 0;
            do
            {
                if (retryCount == maxRetry)
                {
                    throw new ApplicationException("Retry count exceeded. No notifications present");
                }
                NotificationPanel notPan = new NotificationPanel();
                NotificationsInfo allNotifications = notPan.NotificationsOnPanel;
                if (allNotifications.Count >= entryCount)
                {
                 
                    break;
                }

                retryCount++;
                TimeSpan span = new TimeSpan(0, 0, 0, 30);
                Thread.Sleep(span);
            } while (true);


        }

        public void ClickNotificationIcon()
        {
            Button btn = new Button(byIcon);
            btn.Click();
        }

    }
}
