using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class Select : Element
    {
        private enum SelectBy
        {
            value,
            text
        }
        public Select(By finder) : base(finder)
        {
        }

        public Select(IWebElement currentWebElement)
        {
            this.webElement = currentWebElement;
        }

        public void SelectByValue(string selectValue)
        {
            SelectGeneral(selectValue, SelectBy.value);

        }

        // for a Yes/No select box
        public void SelectByValue(bool selectValue)
        {
            string value;
            if (selectValue)
            {
                // ReSharper disable once RedundantAssignment
                value = "Yes";
            }

            value = "No";
            SelectByValue(value);
        }

        public void SelectByText(string selectValue)
        {
            SelectGeneral(selectValue, SelectBy.text);
        }

        private void SelectGeneral(string selectValue, SelectBy selectBy)
        {
            int retryCount = 0;

            do
            {
                retryCount++;
                try
                {
                    IWebElement actualSeleniumElement = GetWebElement();
                    SelectElement displayOption = new SelectElement(actualSeleniumElement);
                    if (displayOption.IsMultiple)
                    {
                        displayOption.DeselectAll();
                    }

                    if (selectBy == SelectBy.text)
                    {
                        displayOption.SelectByText(selectValue);
                    }

                    if (selectBy == SelectBy.value)
                    {
                        displayOption.SelectByValue(selectValue);
                    }

                    break;

                }
                // for whatever reason, particularly in Edge, this SELECT interaction sometimes errors
                // where a retry will either FIND the no longer stale element or will find the interactable element.
                catch (StaleElementReferenceException e)
                {
                    Console.WriteLine(e.Message);
                }

                catch (ElementNotInteractableException e)

                {
                    Console.WriteLine(e.Message);
                }

                // avoid infinite loop by retrying up to 10
                if (retryCount > 9)
                {
                    throw new ApplicationException("Select box did not become accessible in specified retries.");
                }
            } while (true);
        }

    }
}
