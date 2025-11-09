using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    /// <summary>
    /// A modal panel is similar to a simple dialog in that it is a DIV within the page. The dialog class is useful for very simple dialogs like the Information dialog with a simple message and Continue or Close button. The modal panel is useful for things like a modal detail "page".
    /// </summary>
    public class ModalPanel : Element
    {
        private readonly string dataAutoId;
        private IWebElement internalIWebElement;

        public ModalPanel(string dataAutoId)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            this.dataAutoId = dataAutoId;
            BuildFinderByDataAutoId();

            
        }


        public ModalPanel(string dataAutoId, string title, bool idBySpan = false, bool titleStartsWith = false)
        {
            try
            {
                // This is modal is determined by looking for variable items.
                // Standard IWebElement wait procedures will not be adequate
                Thread.Sleep(GenericConstantHelper.LongTimeout * 2);
                this.dataAutoId = dataAutoId;
                if (idBySpan)
                {
                    FindModalDivByTitleSpan(title);
                }
                else
                {
                    FindModalDivByTitle(title, titleStartsWith);
                }
            }
            catch (Exception)
            {
                internalIWebElement = null;
            }

        }
        private void BuildFinderByDataAutoId()
        {
            string finderString = "//div[@dataautoid='" +  this.dataAutoId + "']";
            finder = By.XPath(finderString);
            internalIWebElement = BrowserWindow.GetInstance().Driver.FindElement(finder);
            // ReSharper disable once RedundantBaseQualifier
            base.webElement = internalIWebElement;

        }


        private void FindModalDivByTitleSpan(string title)
        {
            string finderString = "//div[@dataautoid='" + this.dataAutoId + "']";
            finder = By.XPath(finderString);

            By finderHeader = By.XPath(".//span[@class='ui-dialog-title']");
            Element candidate = new Element(finder);
            Element wip = new Element(candidate, finderHeader);
            if (wip.Exists && wip.Text.StartsWith(title))
            {
                internalIWebElement = candidate.GetWebElement();
                // ReSharper disable once RedundantBaseQualifier
                base.webElement = internalIWebElement;
            }

            else
            {
                this.ExistsOverride = false;
            }

        }

        private void FindModalDivByTitle(string title, bool titleStartsWith = false)
        {
            string finderString = "//div[@dataautoid='" + this.dataAutoId + "']";
            finder = By.XPath(finderString);
            
            By finderHeader = By.XPath(".//h4");
            Element candidate = new Element(finder);
            Element wip = new Element(candidate, finderHeader);
            if (titleStartsWith)
            {
                if (wip.Exists && wip.Text.StartsWith(title))
                {
                    internalIWebElement = candidate.GetWebElement();

                }

                else
                {
                    this.ExistsOverride = false;
                }
            }
            else
            {
                if (wip.Exists && wip.Text == title)
                {
                    internalIWebElement = candidate.GetWebElement();

                }

                else
                {
                    this.ExistsOverride = false;
                }
            }
        }

        public override IWebElement GetWebElement()
        {
            return internalIWebElement;
        }

        public void CloseButtonClick()
        {
            By by = By.XPath(".//button[@title='Close']");
            Elements eles = new Elements(internalIWebElement, by);
            foreach (Element ele in eles)
            {
                if (ele.Enabled)
                {
                    ele.Click();
                    break;
                }
            }

        }

        public void ContinueButtonClick()
        {
            By by = By.XPath("//button[@title='Continue']");
            Elements eles = new Elements(by);
            foreach (Element ele in eles)
            {
                if (ele.Enabled)
                {
                    ele.Click();
                    break;
                }
            }
        }
    }
}
