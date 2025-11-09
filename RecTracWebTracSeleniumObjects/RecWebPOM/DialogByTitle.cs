using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogByTitle : ModalPanel
    {
        public DialogByTitle(string title) : base(RectracDomStringConstants.NamelessDialogDataAutoId, title)
        {

        }

        public void CancelClick()
        {
            By by = By.XPath(".//button[@title='Cancel']");
            Button btn = new Button(this, by);
            btn.Click();
        }

    }
}
