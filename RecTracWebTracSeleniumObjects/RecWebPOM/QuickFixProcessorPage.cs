using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;


namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class QuickFixProcessorPage
    {
        private static QuickFixProcessorPage instance;

        private QuickFixProcessorPage()
        { }

        public static QuickFixProcessorPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new QuickFixProcessorPage();

                }

                return instance;
            }
        }

        public void Navigate()
        {
            PageHome.Instance.Navigate("Quick Fix Processor");
        }

        // File open dialog handled with AutoIT which is described here https://www.guru99.com/use-autoit-selenium.html
        public void SelectTicketClearFile()
        {
            By byButton = By.XPath("//button[@title='Click to Select File']");
            Button btn = new Button(byButton);
            btn.Click();

            System.Diagnostics.Process.Start("C:\\Dev\\SeleniumTests\\RecTracWebTracUITests\\SupportingFiles\\UploadTicketClear.exe");

        }

        public void SelectCourseClearFile()
        {
            By byButton = By.XPath("//button[@title='Click to Select File']");
            Button btn = new Button(byButton);
            btn.Click();

            System.Diagnostics.Process.Start("C:\\Dev\\SeleniumTests\\RecTracWebTracUITests\\SupportingFiles\\UploadCourseClear.exe");

        }

        public void ProcessButtonClick()
        {
            By by = By.XPath("//button[@title='Process']");
            Button btn = new Button(by);
            btn.Click();
        }


    }
}
