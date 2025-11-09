using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernCourtSearch : IWebTracCourtSearch
    {
        public FacilitiesInfo GetCourtFacilitiesFromDetailPage()
        {
            FacilitiesInfo courtFacilities = new FacilitiesInfo();

            By byContainerForEachFacility = By.XPath("//div[@class='result-content']");
            Elements containerForEachFacility = new Elements(byContainerForEachFacility);

            foreach (Element container in containerForEachFacility)
            {

                By byContainerTable = By.XPath(".//table[@id='crwebsearch_output_table']/tbody");
                // is it safe to say each table has only one row? My tests do not have whatever data might cause more than one row.
                // Second row is add to cart book now...
                Element tableContainer = new Element(container, byContainerTable);
                Elements rows = new Elements(tableContainer, By.TagName("tr"));

                Elements anchorsForBookingLinks = new Elements(rows[1], By.TagName("a"));
                foreach (Element anchor in anchorsForBookingLinks)
                {
                    FacilityInfo currentFacility = new FacilityInfo();

                    // empty non-default values
                    currentFacility.FacilityClassification = "";
                    currentFacility.FacilityLocation = "";

                    // description
                    Element desc = new Element(rows[0], By.XPath("//td[@data-title='Facility Description']"));
                    currentFacility.Description = desc.Text;
                    // date
                    Element currDate = new Element(rows[0], By.XPath("//td[@data-title='Date']/span"));
                    string currDateFromPage = currDate.GetAttribute("data-tooltip");
                    currentFacility.DateMMDDYYY = currDateFromPage.Replace("/", String.Empty);

                    //Times
                    string wholeTimesToParse = anchor.Text;
                    string[] times = wholeTimesToParse.Split('-');
                    currentFacility.StartTime = times[0].Trim();
                    currentFacility.EndTime = times[1].Trim();
                    currentFacility.ClickableOnPage = anchor;

                    courtFacilities.Add(currentFacility);
                }


            }

            return courtFacilities;

        }
    }
}
