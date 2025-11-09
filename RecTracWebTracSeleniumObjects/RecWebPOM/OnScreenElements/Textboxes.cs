using System.Collections;
using System.Collections.Generic;
using OpenQA.Selenium;

#pragma warning disable 649

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class Textboxes : IEnumerable
    {
        private readonly IList<Textbox> _elements;
        private readonly By finder;

        public Textboxes(By finder)
        {
            this.finder = finder;
            _elements = new List<Textbox>();
            GetAllElements();
        }

        public IEnumerator<Textbox> GetEnumerator()
        {

            return _elements.GetEnumerator();
        }

        public Element this[int i] => _elements[i];

        public Textbox GetLast()
        {
            int index = _elements.Count - 1;
            return _elements[index];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private void GetAllElements()
        {
            IReadOnlyCollection<IWebElement> allWebElements = BrowserWindow.GetInstance().Driver.FindElements(finder);
            foreach (var webElement in allWebElements)
            {
                Textbox newTextBox = new Textbox(webElement);
                _elements.Add(newTextBox);
            }

        }

    }
}
