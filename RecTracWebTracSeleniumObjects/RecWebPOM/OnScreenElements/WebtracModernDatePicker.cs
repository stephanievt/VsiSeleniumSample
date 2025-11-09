using System;
using OpenQA.Selenium;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class WebtracModernDatePicker : Element
    {
        /// <summary>
        /// The finder for the date picker refers to the element that is CLICKED in order to expose the date picker containing 
        /// the drop downs for month and year as well as the table of day hyperlinks. The picker is always identified in 
        /// the same way.
        /// </summary>
        /// <param name="finder">The finder.</param>
        public WebtracModernDatePicker(By finder) : base(finder)
        {
            this.finder = finder;
        }

        public void SetDate(DateTime value)
        {
            

            string month = value.ToString("MMMM");
            string day = value.Day.ToString();
            string year = value.Year.ToString();

            // click the element from the finder
            Button txt = new Button(finder);
            txt.Click();

            // Select the desired month
            By byMonthSelect = By.XPath("//button[contains(@id, 'month_selection_button')]");
            WebtracModernSelect seleMonth = new WebtracModernSelect(byMonthSelect);
            seleMonth.SelectItemByText(month);

            // day select
            By byDaySelect = By.XPath("//button[contains(@id, 'day_selection_button')]");
            WebtracModernSelect seleDay = new WebtracModernSelect(byDaySelect);
            seleDay.SelectItemByText(day);

            // year select
            By byYearSelect = By.XPath("//button[contains(@id, 'year_selection_button')]");
            WebtracModernSelect seleYear = new WebtracModernSelect(byYearSelect);
            seleYear.SelectItemByText(year);

            // Done button
            By byDoneButton = By.XPath("//button[text()=' Done ']");
            Button btn = new Button(byDoneButton);
            btn.Click();


        }
    }
}
