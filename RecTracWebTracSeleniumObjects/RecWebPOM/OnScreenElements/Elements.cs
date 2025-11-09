using System.Collections;
using System.Collections.Generic;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;

#pragma warning disable 649

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    /// <summary>  Enumerable collection of Element objects. The most common use is when a collection of Elements is desired from finding ALL elements by Finder (Driver.FindElements).</summary>
    /// <seealso cref="System.Collections.Generic.IEnumerable{Element}" />
    public class Elements : IEnumerable<Element>
    {

        private readonly By finder;
        protected readonly IList<Element> _elements;
        private readonly Element root;

        public Elements(By finder)
        {
            this.finder = finder;
            _elements = new List<Element>();
            GetAllElements();
        }

        public Elements(Element root, By finder)
        {
            this.finder = finder;
            this.root = root;
            _elements = new List<Element>();
            GetAllElements();

        }

        public Elements(IWebElement root, By finder)
        {
            Element rootElement = new Element(root);
            this.finder = finder;
            this.root = rootElement;
            _elements = new List<Element>();
            GetAllElements();


        }
        
        public Element this[int i] => _elements[i];

        public int Count
        {
            get { return _elements.Count; }
        }

        public IEnumerator<Element> GetEnumerator()
        {

            return _elements.GetEnumerator();
        }

        public Element GetLast()
        {
            int index = _elements.Count - 1;
            return _elements[index];
        }

        public Element GetByIndex(int index)
        {
            return _elements[index];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private void GetAllElements()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            IReadOnlyCollection<IWebElement> allWebElements;
            if (root != null)
            {
                IWebElement rootWebElement = root.GetWebElement();
                allWebElements = rootWebElement.FindElements(finder);
            }
            else
            {
                allWebElements = BrowserWindow.GetInstance().Driver.FindElements(finder);
            }

            foreach (var webElement in allWebElements)
            {
                Element wip = new Element(webElement);
                wip.Highlight();
                _elements.Add(wip);
                wip.Lowlight();
            }

        }

        public IList<Element> ElementsAll()
        {
            return _elements;
        }

    }
}
