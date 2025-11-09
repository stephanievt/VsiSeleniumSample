using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{

    public class DatePicker : Element
    {

        private readonly By byMonthSelect = By.XPath("//div[@id='ui-datepicker-div']/div/div/select[@data-handler='selectMonth']");
        private readonly By byYearSelect = By.XPath("//div[@id='ui-datepicker-div']/div/div/select[@data-handler='selectYear']");
        private readonly By ByCalendar = By.XPath("//table[@class='ui-datepicker-calendar']");


        /// <summary>
        /// The finder for the date picker refers to the element that is CLICKED in order to expose the date picker containing 
        /// the drop downs for month and year as well as the table of day hyperlinks. The picker div itself is always identified in 
        /// the same way.
        /// </summary>
        /// <param name="finder">The finder.</param>
        public DatePicker(By finder) : base(finder)
        {
            this.finder = finder;
        }

        public DatePicker(IWebElement webElement) : base(webElement)
        {

        }

        public void SetDate(DateTime value)
        {
            string month = value.ToString("MMMM").Substring(0, 3);
            string day = value.Day.ToString();
            string year = value.Year.ToString();

            // click the element from the finder
            Element clickable;
            if (this.webElement != null)
            {
                clickable = new Element(this.webElement);
            }
            else
            {
                clickable = new Element(finder);
            }
            
            clickable.Click();

            // Select the desired month
            IWebElement selMonth = new Element(byMonthSelect).GetWebElement();
            SelectElement options = new SelectElement(selMonth);
            options.SelectByText(month);

            // select the desired year
            IWebElement selYear = new Element(byYearSelect).GetWebElement();
            options = new SelectElement(selYear);
            options.SelectByText(year);

            // get calendar table and then us
            Table calendar = new Table(ByCalendar);
            calendar.Highlight();
            By dayAnchor = By.XPath("//a[text() = '" + day + "']");

            Elements elements = new Elements(dayAnchor);
            foreach (Element element in elements)
            {
                if (element.Enabled)
                {
                    element.Click();
                    break;

                }
            }
            

        }



    }
}
