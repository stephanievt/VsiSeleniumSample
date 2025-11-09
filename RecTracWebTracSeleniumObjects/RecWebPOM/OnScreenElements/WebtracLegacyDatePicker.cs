using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class WebtracLegacyDatePicker : Element
    {
        /// <summary>
        /// The finder for the date picker refers to the element that is CLICKED in order to expose the date picker containing 
        /// the drop downs for month and year as well as the table of day hyperlinks. The picker is always identified in 
        /// the same way.
        /// </summary>
        /// <param name="finder">The finder.</param>
        public WebtracLegacyDatePicker(By finder)  : base(finder)
        { 
            this.finder = finder;

        }


        public void SetDate(DateTime value)
        {


            string month = value.ToString("MMMM");
            string day = value.Day.ToString();
            string year = value.Year.ToString();

            // click the element from the finder
            Button clickable = new Button(finder);
            clickable.Click();

            // Select the desired month
            By byMonthSelect = By.XPath("//select[@title='Select a month']");

            // find the VISIBLE select
            Elements targetsToCheck = new Elements(byMonthSelect);
            foreach (Element target in targetsToCheck)
            {
                if (target.Visible)
                {
                    Select seleMonth = new Select(target.GetWebElement());
                    seleMonth.SelectByText(month);
                    break;
                }
                
            }
            
            
            // year select
            By byYearSelect = By.XPath("//select[@title='Select a year']");
            targetsToCheck = new Elements(byYearSelect);
            foreach (Element target in targetsToCheck)
            {
                if (target.Visible)
                {
                    Select seleYear = new Select(target.GetWebElement());
                    seleYear.SelectByText(year);
                    break;
                }
            }
            
            

            // Day
            By dayAnchor = By.XPath("//div[text()='" + day +"']");
            
            Elements elements = new Elements(dayAnchor);
            Element eleDesired = null;
            foreach (Element element in elements)
            {
                if (element.Enabled)
                {
                    // get attributes
                    string color = element.GetWebElement().GetCssValue("color");
                    if (color != "rgba(221, 221, 221, 1)" && color != "rgb(255, 255, 255)")
                    {
                        eleDesired = element;
                        break;
                    }

                    

                }
            }

            // For whatever reason, the CLICK event is not always firing to select the day the first time.
            // This will be retried a couple of times to make sure the click fires and the correct date is selected.
            int counter = 0;
            do
            {
                // ReSharper disable once PossibleNullReferenceException
                if (eleDesired.Visible)
                {
                    eleDesired.Click();
                    counter++;
                    Thread.Sleep(GenericConstantHelper.MediumTimeout);
                }
                else
                {
                    break;
                }
                // eliminate the possibility of an infinite loop
                if (counter > 5)
                {
                    throw new ApplicationException("Click never fired after retries.");
                }
            } while (true);

        }
    }
}
