using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdateModalProcessingPromptsByDayCalendar : ModalPanel
    {
        protected UpdateModalProcessingPromptsByDayCalendar(string dataAutoId) : base(dataAutoId)
        {
        }

        public UpdateModalProcessingPromptsByDayCalendar(string dataAutoId, string title) : base(dataAutoId, title, true)
        {
        }

        public void SelectDay(string value)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By by = By.XPath(".//button[@title = '" + value  +"']");
            Button btn = new Button(this, by);
            btn.Click();

        }

        public void ContinueClick()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath(".//button[@title='Continue']");
            Button btn = new Button(this, by);
            btn.Click();
        }
    }
}
