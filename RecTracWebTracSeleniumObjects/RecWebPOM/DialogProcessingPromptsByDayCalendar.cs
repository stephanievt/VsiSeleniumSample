using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogProcessingPromptsByDayCalendar : Dialog
    {
        private static readonly string title = "Processing Prompts By Day Calendar";


        public DialogProcessingPromptsByDayCalendar() : base(title)
        {

        }

        public Element CellForToday
        {
            get
            {
                By byCellToday = By.XPath("//td[starts-with(@class, 'day today')]");
                Element element = new Element(byCellToday);
                return element;
            }
        }

        public bool IsItemExistsByDisplayed(Element rootCell, string displayedText)
        {
            // In the UI, there is a button which is the parent of the displayed span
            By by = By.XPath("//span[@text() = '" + displayedText + "']");
            Element element = new Element(rootCell, by);
            return element.Exists;

        }

        public void ClickItemByDisplayed(Element rootCell, string displayedText)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By by = By.XPath(".//button[contains(@title, '" + displayedText + "')]");
            Element item = new Element(rootCell, by);
            item.Highlight();
            item.Click();
        }

    }
}