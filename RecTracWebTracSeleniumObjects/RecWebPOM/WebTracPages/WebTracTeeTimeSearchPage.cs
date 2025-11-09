using System;
using System.ComponentModel;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracTeeTimeSearchPage : IWebTracTeeTimeSearchPage
    {
        public TeeTimesInfo GetTeeTimesOnDetailPage()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            TeeTimesInfo teeTimes = new TeeTimesInfo();

            By byTable = By.XPath(".//table[@id='grwebsearch_output_table']/tbody");
            Elements tables = new Elements(byTable);
            foreach (Element table in tables)
            {

                By byRow = By.XPath(".//tr");
                Elements rows = new Elements(table, byRow);
                foreach (Element row in rows)
                {
                    TeeTimeInfo currentTeeTime = new TeeTimeInfo();
                    By byClickable = By.XPath(".//td/a"); // first cell
                    currentTeeTime.ClickableOnPage = new Element(row, byClickable);
                    By byTime = By.XPath(".//td[@data-title='Time']");
                    currentTeeTime.Time = new Element(row, byTime).Text;
                    By byDate = By.XPath(".//td[@data-title='Date']");
                    currentTeeTime.Date = new Element(row, byDate).Text;
                    By byHOles = By.XPath(".//td[@data-title='Holes']");
                    currentTeeTime.Holes = new Element(row, byHOles).Text;
                    By bySlots = By.XPath(".//td[@data-title='Open Slots']");
                    currentTeeTime.Slots = Convert.ToInt32(new Element(row, bySlots).Text);
                    teeTimes.Add(currentTeeTime);
                }


            }

            return teeTimes;
        }

        public void SetDisplayOption(DisplayOptions displayOptions)
        {
            if (displayOptions == DisplayOptions.Map || displayOptions == DisplayOptions.Unspecified)
            {
                throw new InvalidEnumArgumentException("Invalid display option for tee time search");
            }

            By by;
            Button btn;
            switch (displayOptions)
            {
                case DisplayOptions.Calendar:
                    by = By.Id("arwebsearch_buttondisplaycalendar");
                    btn = new Button(by);
                    btn.Click();
                    break;
                case DisplayOptions.Detail:
                    by = By.Id("arwebsearch_buttondisplaydetail");
                    btn = new Button(by);
                    btn.Click();
                    break;
                case DisplayOptions.Listing:
                    by = By.Id("arwebsearch_buttondisplaylisting");
                    btn = new Button(by);
                    btn.Click();
                    break;
            }
        }
    }
}
