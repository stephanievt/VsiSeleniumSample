using System;
using System.Collections.ObjectModel;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebtracTripSearchPage : IWebtracTripSearchPage
    {

        public TripsInfo GetResultsTripDetailView()
        {


            By bySearchResultsTable = By.Id("tpwebsearch_output_table");
            By byTripCodeColumn = By.XPath(".//td[@data-title='Description']");
            By byDepartDateColumn = By.XPath(".//td[@data-title='Departure Date']");
            By byReturnDateColumn = By.XPath(".//td[@data-title='Return Date']");
            By byStatusColumn = By.XPath(".//td[@data-title='Status']");
            By byClickable = By.XPath(".//a[@data-tooltip='Add To Cart']");


            TripsInfo returnTripsInfo = new TripsInfo();

            // The tables are stale pretty quickly intermittently. I am thinking that the table is getting painted before the
            // all bits of the DOM are done painting.
            Thread.Sleep(GenericConstantHelper.LongTimeout *2);
            ReadOnlyCollection<IWebElement> tblResults =
                BrowserWindow.GetInstance().Driver.FindElements(bySearchResultsTable);
            foreach (var table in tblResults)
            {
                Element tableElement = new Element(table);
                tableElement.ScrollIntoView();
                new Element(table).Highlight();
                Element wipElement = new Element(table, byTripCodeColumn);
                TripInfo wipTrip = new TripInfo();
                wipElement.Highlight();

                wipTrip.ShortDescription = wipElement.Text;
                wipElement = new Element(table, byDepartDateColumn);
                wipTrip.DepartureDate = Convert.ToDateTime(wipElement.Text);
                wipElement = new Element(table, byReturnDateColumn);
                wipTrip.ReturnDate = Convert.ToDateTime(wipElement.Text);
                wipElement = new Element(table, byStatusColumn);
                if (wipElement.Text == TripInfo.TripStatus.Full.ToString())
                {
                    wipTrip.Status = TripInfo.TripStatus.Full;
                }
                wipTrip.ClickableOnPage = new Element(byClickable);
                wipElement.Lowlight();
                returnTripsInfo.Add(wipTrip);
                wipElement.Lowlight();
                new Element(table).Lowlight();
            }

            return returnTripsInfo;
        }

        public void SetDepartureBeginDate(DateTime dateToSet)
        {
            By by = By.XPath("//input[@name='begindate']");
            WebtracLegacyDatePicker dtPick = new WebtracLegacyDatePicker(by);
            dtPick.SetDate(dateToSet);
        }

        public void SetDepartureEndDate(DateTime dateToSet)
        {
            By by = By.XPath("//input[@name='enddate']");
            WebtracLegacyDatePicker dtPick = new WebtracLegacyDatePicker(by);
            dtPick.SetDate(dateToSet);
        }
    }
}
