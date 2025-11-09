using System.Collections;
using System.Collections.Generic;
using OpenQA.Selenium;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class DatePickers : Element, IEnumerable
    {
        private readonly IList<DatePicker> _elements;
        private new readonly By finder;

        public DatePickers(By finder)
        {
            this.finder = finder;
            _elements = new List<DatePicker>();
            GetAllElements();
        }

        public IEnumerator GetEnumerator()
        {

            return _elements.GetEnumerator();
        }

        public DatePicker this[int i] => _elements[i];

        public DatePicker Last
        {
            get
            {
                return _elements[_elements.Count - 1];
            }
        }

        private void GetAllElements()
        {
            IReadOnlyCollection<IWebElement> allWebElements = BrowserWindow.GetInstance().Driver.FindElements(finder);
            foreach (var element in allWebElements)
            {
                DatePicker newDatePicker = new DatePicker(element);
                newDatePicker.Finder = finder;
                _elements.Add(newDatePicker);
            }

        }
    }
}
