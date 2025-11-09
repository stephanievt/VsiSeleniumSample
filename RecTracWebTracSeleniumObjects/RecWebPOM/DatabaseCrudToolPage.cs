using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DatabaseCrudToolPage
    {
        private static DatabaseCrudToolPage instance;

        private DatabaseCrudToolPage()
        {

        }

        public static DatabaseCrudToolPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new DatabaseCrudToolPage();
                }

                return instance;
            }
        }

        public void SetPauseDurationByText(int value)
        {
            string entryValue = value.ToString();
            By by = By.XPath("//select[@name='databasecrudtool_pauseduration']//following-sibling::input");
            Textbox txt = new Textbox(by);
            txt.SetText(entryValue, Textbox.KeyToPress.Tab);

        }

        public void SetRuntimeMinutesByText(int value)
        {
            string entryValue = value.ToString();
            By by = By.XPath("//select[@name='databasecrudtool_runtime']//following-sibling::input");
            Textbox txt = new Textbox(by);
            txt.SetText(entryValue, Textbox.KeyToPress.Tab);

        }

        public void SetAllFilesToOutout()
        {
            SelectMulti sele = new SelectMulti("databasecrudtool_filestooutput");
            sele.CheckAll();

        }

        public void ProcessButtonClick()
        {
            By by = By.XPath("//button[@title='Process']");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
