using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracRentalSearchPage :IWebTracRentalSearch
    {
        public bool Displayed
        {
            get
            {
                By by = By.XPath("//h4[text()='Rental Search Criteria']");
                Element ele = new Element(by);
                return ele.Visible;
            }
        }


        public RentalItemsInfo GetRentalItemsDetailView()
        {
            string avail = "Add To Cart";
            By byContainingDiv = By.XPath("//div[@class='result-content']");
            By byResultsTables = By.XPath(".//table[@id='rnwebsearch_output_table']/tbody");
            By byClickable = By.XPath(".//a[@title='Add To Cart']");
            By byShortDesc = By.XPath(".//td[@data-title='Description']");
            By byLongDesc = By.XPath(".//div/h2");
            By byAvailability = By.XPath(".//tr/td/a"); //first row and first cell
            
            RentalItemsInfo rentalItems = new RentalItemsInfo();

            Elements eleContainers = new Elements(byContainingDiv);
            foreach (Element currentItemsElements in eleContainers)
            {
                Element currentTable = new Element(currentItemsElements, byResultsTables);
                RentalItemInfo currentItem = new RentalItemInfo();
                Element eleShort = new Element(currentTable, byShortDesc);
                currentItem.ShortDesc = eleShort.Text;
                Element eleClickable = new Element(byClickable);
                currentItem.ClickableOnPage = eleClickable;
                Element eleLongDesc = new Element(currentItemsElements, byLongDesc);
                currentItem.LongDesc = eleLongDesc.Text;

                // Availability status
                Element eleAvail = new Element(byAvailability);
                if (eleAvail.GetAttribute("title").Equals(avail))
                {
                    currentItem.AvailabilityStatus = RentalItemInfo.Availability.Available;
                }
                else
                {
                    currentItem.AvailabilityStatus = RentalItemInfo.Availability.Unavailable;
                }

                rentalItems.Add(currentItem);
            }

            return rentalItems;
        }

        public void SetBeginDate(DateTime value)
        {
            By by = By.XPath("//input[@id='begindate']");
            WebtracLegacyDatePicker dtPick = new WebtracLegacyDatePicker(by);
            dtPick.SetDate(value);
        }
    }
}
