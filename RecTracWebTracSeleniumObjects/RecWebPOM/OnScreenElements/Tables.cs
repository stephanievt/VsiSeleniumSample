using System.Collections;
using System.Collections.Generic;
using OpenQA.Selenium;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class Tables :IEnumerable<Table>
    {
        private readonly IList<Table> _elements;
        private readonly By finder;

        public Tables(By finder) 
        {
            this.finder = finder;
            _elements = new List<Table>();
            GetAllElements();
        }

        private void GetAllElements()
        {
            IReadOnlyCollection<IWebElement> allWebElements = BrowserWindow.GetInstance().Driver.FindElements(finder);
            foreach (var webElement in allWebElements)
            {
                Table newTable = new Table(webElement);
                _elements.Add(newTable);
            }
        }

        public IEnumerator<Table> GetEnumerator()
        {
            return _elements.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
