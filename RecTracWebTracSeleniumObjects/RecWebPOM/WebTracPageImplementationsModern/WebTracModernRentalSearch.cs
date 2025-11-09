using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernRentalSearch : IWebTracRentalSearch
    {
        public bool Displayed
        {
            get
            {
                By by = By.XPath("//h1[@id='rnwebsearch_nextgenheader']");
                Element ele = new Element(by);
                return ele.Visible;
            }
        }

        public RentalItemsInfo GetRentalItemsDetailView()
        {
            string availText = "Add To Cart";


            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By byResultContainingDiv = By.XPath("//div[@class='result-content']");
            By bySpanForLong = By.XPath(".//h2/span");
            
            By byForShort = By.XPath(".//td[@data-title='Description']");
            By byForClickable = By.XPath(".//a[text()='Add To Cart']");

            RentalItemsInfo allItems = new RentalItemsInfo();
            Elements containgDiv = new Elements(byResultContainingDiv);
            foreach (Element eleItem in containgDiv)
            {
                Element eleShortDesc = new Element(eleItem, byForShort);
                eleShortDesc.Highlight();
                RentalItemInfo currentItem = new RentalItemInfo();
                currentItem.ShortDesc = eleShortDesc.Text;
                Element eleLong = new Element(eleItem, bySpanForLong);
                currentItem.LongDesc = eleLong.Text;
                eleShortDesc.Lowlight();
                Element clickableDeterminant = new Element(eleItem, byForClickable);
                currentItem.ClickableOnPage = clickableDeterminant;
                // availability status
                if (clickableDeterminant.GetAttribute("data-tooltip").Equals(availText))
                {
                    currentItem.AvailabilityStatus = RentalItemInfo.Availability.Available;
                }
                else
                {
                    currentItem.AvailabilityStatus = RentalItemInfo.Availability.Unavailable; // there will be more status when more tests expose it...
                }
                allItems.Add(currentItem);
            }

            return allItems;
        }

        public void SetBeginDate(DateTime value)
        {
            By by = By.XPath("//button[@id='begindate_vm_9_button']");
            WebtracModernDatePicker datePicker = new WebtracModernDatePicker(by);
            datePicker.SetDate(value);
        }
    }
}
