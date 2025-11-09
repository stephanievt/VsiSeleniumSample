using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleWebtracGraphicalManagement  // not a standard Module, does not implement interface
    {
        private static ModuleWebtracGraphicalManagement instance;

        private static readonly string navigatorText = "WebTrac Graphical Management";
        private static readonly By byImportButton = By.XPath("//button[@title='Import']");

        private ModuleWebtracGraphicalManagement()
        {

        }

        public static ModuleWebtracGraphicalManagement Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ModuleWebtracGraphicalManagement();
                }

                return instance;
            }
        }

        public void Navigate()
        {
            PageHome.Instance.Navigate(navigatorText);
        }

        public void ImportClick()
        {
            Button btn = new Button(byImportButton);
            btn.Click();
        }

        public void RefreshClick()
        {
            By byRefreshButton = By.XPath("//button[@title = 'Refresh']");
            Button btn = new Button(byRefreshButton);
            btn.Click();
        }

        public void DoneClick()
        {
            By by = By.XPath("//button[@title='Done']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void SelectItem(string item)
        {
            By btItem = By.XPath("//a[text() = '" + item + "']");
            Element ele = new Element(btItem);
            ele.Click();

        }
    }
}
