using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernInventorySearch : IWebTracInventorySearch
    {
        public bool Displayed
        {
            get
            {
                By by = By.XPath("//h1[@id='psiwebsearch_nextgenheader']");
                Element ele = new Element(by);
                return ele.Visible;
            }
        }

        public InventoryItemsInfo GetInventoryItemsFromList()
        {
            
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By byResultContainingDiv = By.XPath("//div[@class='result-content']");
            By bySpanForLong = By.XPath(".//h2/span");
            By.XPath(".//table/tbody/tr");
            By byForShort = By.XPath(".//td[@data-title='Description']");
            By byForClickable = By.XPath(".//a[text()='Add To Cart']");

            InventoryItemsInfo InventoryItems = new InventoryItemsInfo();
            Elements containgDiv = new Elements(byResultContainingDiv);
            foreach (Element eleItem in containgDiv)
            {

                Element eleShortDesc = new Element(eleItem, byForShort);
                eleShortDesc.Highlight();
                InventoryInfo currentItem = new InventoryInfo();
                currentItem.ShortDesc = eleShortDesc.Text;
                Element eleLong = new Element(eleItem, bySpanForLong);
                currentItem.LongDesc = eleLong.Text;
                eleShortDesc.Lowlight();
                currentItem.ClickableOnPage = new Element(eleItem, byForClickable);
                InventoryItems.Add(currentItem);
            }


            return InventoryItems;
        }
    }
}
