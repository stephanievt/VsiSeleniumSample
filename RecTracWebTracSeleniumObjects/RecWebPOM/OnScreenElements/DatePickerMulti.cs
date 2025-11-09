using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class DatePickerMulti : Element
    {
        
        private readonly By byMonthSelect = By.XPath(".//select[@data-handler='selectMonth']");
        private readonly By byYearSelect = By.XPath(".//select[@data-handler='selectYear']");
        private readonly By ByCalendar = By.XPath("//table[@class='ui-datepicker-calendar']");

        public DatePickerMulti(By finder) : base(finder)
        {
            
        }

        public void SetDates(List<DateTime> datesToSelect)
        {
            foreach (DateTime dateToSelect in datesToSelect)
            {
                SetDate(dateToSelect);
            }
        }

        public void SetDate(DateTime value)
        {
            string month = value.ToString("MMMM").Substring(0, 3);
            string day = value.Day.ToString();
            string year = value.Year.ToString();

            // click the button sibling to the finder
            By byButton = By.XPath("following-sibling::button");
            Textbox txt = new Textbox(finder);
            Button dropButton = new Button(txt, byButton);
            dropButton.Click();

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

            Elements elements = new Elements(calendar, dayAnchor);
            foreach (var element in elements)
            {
                if (element.Visible)
                {
                    element.Click();
                    break;
                }
            }

            txt.Click(); // close the picker

        }

    }
}
