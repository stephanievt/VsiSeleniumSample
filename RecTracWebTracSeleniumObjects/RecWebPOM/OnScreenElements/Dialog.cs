using System.Collections.Generic;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    // a dialog instance is found not by a BY object as with many elements but by the text within the title
    public class Dialog 
    {
        private bool displayed;
        private Element dialogElement; // points to entire dialog div.
        private string title;

        // A dialog is identifable by the class of the div it lives in. It is uniquely identifiable by this class and the elements
        // of the title span
        public Dialog(string title)
        {
            this.title = title;
            FindElement();
            
        }

        public Dialog()
        {

        }

        private void FindElement()
        {
            displayed = false;
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By byDialog = By.XPath("//div[contains(@class, 'ui-dialog')]");

            IReadOnlyCollection<IWebElement> allDivs = BrowserWindow.GetInstance().Driver.FindElements(byDialog);
            foreach (var div in allDivs)
            {
                if (div.Displayed)
                {
                    Element ele = new Element(div);
                    Element parent = ele.GetParentElement();
                    if (parent.Text.StartsWith(title))
                    {
                        dialogElement = parent;
                        displayed = true;
                        break;
                    }

                }

            }

        }

        public Element DialogElement
        {
            get
            {
                return dialogElement;
            }
        }
        public bool Displayed => displayed;

       public void ContinueButtonClick()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By finder = By.XPath("//button[@title='Continue']");
            Button btnContinue = new Button(finder);
            btnContinue.Click();

        }

        /// <summary>
        /// This method seeks the button from the root of the DOM not the dialog. Some larger dialogs are not formed in the exact same way and the button can best be accessed from the root of the DOM.
        /// </summary>
        /// <param name="buttonTitle">The button title.</param>
        public void ClickByButtonTitle(string buttonTitle)
       {

           Thread.Sleep(GenericConstantHelper.LongTimeout);
           By finder = By.XPath(".//button[@title='" +  buttonTitle + "']");
           displayed = false;
           FindElement();
           Button btn = new Button(dialogElement, finder);
           btn.Click();
        }

        public void NoButtonClick()
        {
            By finder = By.XPath(".//button[@title='No']");
            Button btn = new Button(dialogElement, finder);
            btn.Click();
        }
       public void YesButtonClick()
       {
            By finder = By.XPath(".//button[@title='Yes']");
            Button btn = new Button(dialogElement, finder);
            btn.Click();
       }

        public void ClickButtonByButtonTitle(string title)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By finder = By.XPath(".//button[@title='" + title + "']");
            Elements btns = new Elements(dialogElement, finder);
            foreach (Element btn in btns)
            {
                if (btn.Visible)
                {
                    btn.Click();
                }
            }
        }

        public void CancelButtonClick()
        {
            ClickButtonByButtonTitle("Cancel");
        }


        public void CloseDialogByCloseButton()
        {
            // find the span with the desired text within the dialog and get the button parent.
            By finder = By.XPath(".//span[@class='ui-button-text' and text()='Close']//parent::button");
            // There are multiple CLOSE buttons on the dialog, the first of which is hidden
            // find the first (either X in upper right corner or CLOSE labled button) to click
            Elements elements = new Elements(dialogElement, finder);
            foreach (Element element in elements)
            {
                element.Highlight();
                if (element.Visible)
                {
                    element.Click();

                }
                FindElement();
                if (!displayed)
                {
                    break;
                }
            }
        }

        public string MessageText
        {
            get
            {
                By by = By.XPath("//div[@class='dialog-message-content']");
                Element ele = new Element(by);
                return ele.Text;
            }
        }

        public Textbox InputByName(string name)
        {
            By by = By.Name(name);
            return new Textbox(by);
        }

        public void ClickElementByFinder(By by)
        {
            Element ele = new Element(by);
            ele.Click();
        }
    }
}
