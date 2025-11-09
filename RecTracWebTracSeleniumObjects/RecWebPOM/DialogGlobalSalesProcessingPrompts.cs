using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogGlobalSalesProcessingPrompts : Dialog
    {
        public DialogGlobalSalesProcessingPrompts(string title) : base(title)
        {
        }

        public new string MessageText
        {
            get
            {
                By by = By.XPath("//div[starts-with(@id, 'processingprompts')]");
                Element ele = new Element(by);
                return ele.Text;
            }
        }
    }
}
