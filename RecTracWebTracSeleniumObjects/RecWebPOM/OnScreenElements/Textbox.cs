using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class Textbox : Element
    {
        public enum KeyToPress
        {
            Enter,
            Tab
        }

        public enum MaskType
        {
            Numeric,
            None
        }
        public Textbox(By finder) : base(finder)
        {
        }

        public Textbox(IWebElement webElement) : base(webElement)
        {

        }

        public Textbox(Element element, By finder) : base(element, finder)
        {

        }


        public void SetText(string text)
        {
            IWebElement element = GetWebElement();
            this.ScrollIntoView();
            Highlight();
            // Clear the text box prior to entry 
            element.Clear();
            element.SendKeys(text);
            Lowlight();
        }

        /// <summary>
        /// Sets the text for textboxes with different input masks which do not respond consistently to the general clear and set text procedure of the SetText method of only the text to input as parameter.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="maskType">Type of the mask.</param>
        public void SetText(string text, MaskType maskType)
        {
            switch (maskType)
            {
                case MaskType.None:
                    SetText(text);
                    break;
                case MaskType.Numeric:
                    IWebDriver driver = BrowserWindow.GetInstance().Driver;
                    IWebElement element = GetWebElement();
                    new Element(element).Highlight();
                    string js = "arguments[0].value='" + text + "';";
                    ((IJavaScriptExecutor)driver).ExecuteScript(js, element);
                    Lowlight();

                    break;
                default:
                    SetText(text);
                    break;
            }
        }

        // Used to follow entry 
        public void SetText(string text, KeyToPress key)
        {
            // Firefox is pesky wrt text boxes. Gotta wait an extra sec
            if (BrowserWindow.GetInstance().Browser == Browsers.Firefox)
            {
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
            }
            SetText(text);
            switch (key)
            {
                case KeyToPress.Enter:
                    GetWebElement().SendKeys(Keys.Enter);
                    break;
                case KeyToPress.Tab:
                    GetWebElement().SendKeys(Keys.Tab);
                    break;
            }

        }

        public string Value => GetWebElement().GetAttribute("value");
    }
}
