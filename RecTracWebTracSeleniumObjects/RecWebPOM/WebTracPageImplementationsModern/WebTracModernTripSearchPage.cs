using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernTripSearchPage : IWebtracTripSearchPage
    {
        public TripsInfo GetResultsTripDetailView()
        {
            TripsInfo returnTripsInfo = new TripsInfo();

            By byContainingDiv = By.XPath("//div[@class='result-content']");
            Elements container = new Elements(byContainingDiv);
            foreach (Element element in container)
            {
                TripInfo  currentTrip = new TripInfo();
                
                By byTripRow = By.XPath(".//table[@id='tpwebsearch_output_table']/tbody/tr"); // first row, my guess is when we get to available trips we will see a second row for actions
                Element tripInfoRow = new Element(element, byTripRow);

                Element wip = new Element(tripInfoRow, By.XPath(".//td[@data-title='Description']"));
                currentTrip.ShortDescription = wip.Text;

                wip = new Element(tripInfoRow, By.XPath(".//td[@data-title='Departure Date']"));
                currentTrip.DepartureDate = Convert.ToDateTime(wip.Text);

                wip = new Element(tripInfoRow, By.XPath(".//td[@data-title='Return Date']"));
                currentTrip.ReturnDate = Convert.ToDateTime(wip.Text);

                wip = new Element(tripInfoRow, By.XPath(".//td[@data-title='Status']"));
                if (wip.Text == TripInfo.TripStatus.Full.ToString())
                {
                    currentTrip.Status = TripInfo.TripStatus.Full;
                }

                wip = new Element(tripInfoRow, By.XPath(".//a[@data-tooltip='Add To Cart']"));
                currentTrip.ClickableOnPage = wip;
                returnTripsInfo.Add(currentTrip);

            }

            return returnTripsInfo;
        }

        public void SetDepartureBeginDate(DateTime dateToSet)
        {
            By by = By.XPath("//button[@id='begindate_vm_5_button']");
            WebtracModernDatePicker dtPick = new WebtracModernDatePicker(by);
            dtPick.SetDate(dateToSet);
        }

        public void SetDepartureEndDate(DateTime dateToSet)
        {
            By by = By.XPath("//button[@id='enddate_vm_6_button']");
            WebtracModernDatePicker dtPick = new WebtracModernDatePicker(by);
            dtPick.SetDate(dateToSet);
        }
    }
}
