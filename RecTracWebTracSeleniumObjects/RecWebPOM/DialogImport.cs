using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogImport
    {
        private static DialogImport instance;

        private static readonly By byImportFileName = By.XPath("//input[@type='file']");
        private static readonly By byImportButton = By.XPath("//button[starts-with(@id, 'filemaintenanceimport_buttoncontinue')]");
        private static readonly By byOverWriteCheck = By.XPath("//input[contains(@id, 'overwriteexisting')]/.."); // parent of the input

        private DialogImport()
        {

        }

        public static DialogImport Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new DialogImport();
                }

                return instance;
            }
        }


        public void DoImport(string importFileName)
        {
            IWebElement element = BrowserWindow.GetInstance().Driver.FindElement(byImportFileName);
            element.SendKeys(importFileName);

            // over write
            Checkbox chkOverWrite = new Checkbox(byOverWriteCheck);
            if (chkOverWrite.Exists)
            {
                chkOverWrite.Click();
            }

            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Button btn = new Button(byImportButton);
            btn.Click();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Dialog dlgSuccess = new Dialog("Success");
            dlgSuccess.CloseDialogByCloseButton();
        }

    }
}
