using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracFacilitySearch : IWebTracFacilitySearch
    {
       
        public FacilitiesInfo GetFacilitiesFromList()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            FacilitiesInfo allToReturn = new FacilitiesInfo();

            //container table
            Tables containerTable = new Tables(By.XPath("//table[@id='frwebsearch_output_table']"));
            foreach (var table in containerTable)
            {

                Elements rows = new Elements(table, By.TagName("tr"));
                int x = 0;
                foreach (Element row in rows)
                {
                    if (x == 0)  // skip header row
                    {
                        x++;
                        continue;
                    }

                    row.ScrollIntoView();
                    row.Highlight();


                    // within the current row, there may be more than one hyperlink for time ranges.
                    // first represents current, and new one added to allToReturn from there.
                    // this occurs in the first cell of the row
                    Element firstCell = new Element(row, By.XPath(".//td"));

                    Elements linksWithTimes = new Elements(firstCell, By.XPath(".//a"));
                    foreach (var timeLink in linksWithTimes)
                    {
                        FacilityInfo currentFacilityRow = new FacilityInfo();

                        // empty non-default values
                        currentFacilityRow.FacilityClassification = "";
                        currentFacilityRow.FacilityLocation = "";


                        // description
                        Element desc = new Element(row, By.XPath(".//td[@data-title='Facility Description']"));
                        desc.Highlight();
                        currentFacilityRow.Description = desc.Text;
                        // date
                        Element currDate = new Element(row, By.XPath("//td[@data-title='Date']"));
                        string currDateFromPage = currDate.Text;
                        currentFacilityRow.DateMMDDYYY = currDateFromPage.Replace("/", String.Empty);


                        string[] stringSeparators = new string[] { "\r\n" };
                        string[] lines = timeLink.Text.Split(stringSeparators, StringSplitOptions.None);
                        string[] times = lines[0].Split('-');

                        currentFacilityRow.StartTime = times[0].Trim();
                        currentFacilityRow.EndTime = times[1].Trim();

                        currentFacilityRow.ClickableOnPage = timeLink;

                        allToReturn.Add(currentFacilityRow);
                    }

                    x++;
                    row.Lowlight();
                }
            }

            return allToReturn;
        }

        public void SetSearchDate(DateTime dateToSet)
        {
            By by = By.XPath("//input[@name='date']");
            WebtracLegacyDatePicker dtPick = new WebtracLegacyDatePicker(by);
            dtPick.SetDate(dateToSet);

        }

        public void SelectFacility(string facility)
        {
            By by = By.XPath("//select[@id='primarycode']");
            Select sele = new Select(by);
            sele.SelectByText(facility);


        }
    }
}
