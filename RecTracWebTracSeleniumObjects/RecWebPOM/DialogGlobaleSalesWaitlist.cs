using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogGlobaleSalesWaitlist : DialogInformation
    {
        public new string MessageText
        {
            get
            {
                By by = By.XPath("//div[starts-with(@id, 'globalsalesissuescreen_message')]");
                Element ele = new Element(by);
                return ele.Text;
            }
        }
    }
}
