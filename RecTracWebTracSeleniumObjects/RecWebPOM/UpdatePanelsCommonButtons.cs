using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelsCommonButtons
    {
        private static readonly By bySaveButton = By.XPath("//button[@title='Save']");
        private static readonly By byCancelButton = By.XPath("//button[@title='Cancel'");
        private static readonly By byRoot = By.XPath("//div[contains(@class, 'fixed-bottom')]");

        public virtual void SaveButtonClick()
        {
            IWebElement root = BrowserWindow.GetInstance().Driver.FindElement(byRoot);

            var foundElements = root.FindElements(bySaveButton);
            foreach (var element in foundElements)
            {
                if (element.Displayed)
                {
                    Button btnSave = new Button(element);
                    btnSave.Click();
                    break;
                }
            }
        }

        public void CancelButtonClick()
        {
            Button btnCancel = new Button(byCancelButton);
            btnCancel.Click();
        }

        public void CloseButtonClick()
        {
            By by = By.XPath("//button[@title='Close']");
            Elements closeButtons = new Elements(by);
            closeButtons[1].Click();
        }

    }
}
