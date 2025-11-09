using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernFacilitySearch : IWebTracFacilitySearch
    {
        public FacilitiesInfo GetFacilitiesFromList()
        {
            FacilitiesInfo facilities = new FacilitiesInfo();


            By byContainerForEachFacility = By.XPath("//div[@class='result-content']");
            Elements containerForEachFacility = new Elements(byContainerForEachFacility);

            foreach (Element container in containerForEachFacility)
            {

                By byContainerTable = By.XPath(".//table[@id='frwebsearch_output_table']/tbody");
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
                    currentFacility.FacilityCode = "";
                    
                    // description
                    Element desc = new Element(rows[0], By.XPath(".//td[@data-title='Facility Description']"));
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

                    facilities.Add(currentFacility);
                }


            }



            return facilities;
        }

        public void SetSearchDate(DateTime dateToSet)
        {
            By by = By.XPath("//button[@id='date_vm_8_button']");
            WebtracModernDatePicker dtPick = new WebtracModernDatePicker(by);
            dtPick.SetDate(dateToSet.Date);
        }

        public void SelectFacility(string facility)
        {
            // Expand facility tab
            By byLabelToExand = By.XPath("//label[@id='primarycode_vm_5_label']");
            Element label = new Element(byLabelToExand);
            Element divParent = label.GetParentElement("div");
            string classCollapse = divParent.GetAttribute("class");
            if (classCollapse.Contains("search-criteria--state-collapsed"))
            {
                label.Click();
            }
            By by = By.XPath("//button[@id='primarycode_vm_5_button']");
            WebtracModernSelect sele = new WebtracModernSelect(by);
            sele.SelectItemByText(facility);
        }
    }
}
