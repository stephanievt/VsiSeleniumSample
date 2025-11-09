using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracCourtSearch : IWebTracCourtSearch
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
                Elements cellsWithTimeBlocks = new Elements(tableContainer, By.XPath(".//tr/td"));

                Elements anchorsForBookingLinks = new Elements(cellsWithTimeBlocks[0], By.TagName("a"));
                foreach (Element anchor in anchorsForBookingLinks)
                {
                    FacilityInfo currentFacility = new FacilityInfo();

                    // empty non-default values
                    currentFacility.FacilityClassification = "";
                    currentFacility.FacilityLocation = "";

                    // description
                    Element desc = new Element(cellsWithTimeBlocks[0], By.XPath("//td[@data-title='Facility Description']"));
                    currentFacility.Description = desc.Text;
                    // date
                    Element currDate = new Element(cellsWithTimeBlocks[0], By.XPath("//td[@data-title='Date']"));
                    string currDateFromPage = currDate.Text;
                    currentFacility.DateMMDDYYY = currDateFromPage.Replace("/", String.Empty);

                    //Times
                    string wholeTimesToParse = anchor.Text;
                    string[] times = wholeTimesToParse.Split('-');
                    currentFacility.StartTime = times[0].Trim();
                    string endTimeHolder = times[1].Trim();
                    endTimeHolder = endTimeHolder.Replace("Book Now", string.Empty).Trim();
                    currentFacility.EndTime = endTimeHolder;

                    currentFacility.ClickableOnPage = anchor;

                    courtFacilities.Add(currentFacility);
                }


            }

            return courtFacilities;


        }
    }
}
