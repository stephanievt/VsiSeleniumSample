using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracInventorySearchPage : IWebTracInventorySearch
    {
        public bool Displayed
        {
            get
            {
                By by = By.XPath("//h4[text()='Merchandise Search Criteria']");
                Element ele = new Element(by);
                return ele.Visible;
            }
        }

        public InventoryItemsInfo GetInventoryItemsFromList()
        {
            By byContainingDiv = By.XPath("//div[@class='result-content']");
            By byResultsTables = By.XPath(".//table[@id='psiwebsearch_output_table']/tbody");
            By byClickable = By.XPath(".//a[@title='Add To Cart']");
            By byShortDesc = By.XPath(".//td[@data-title='Description']");
            By byLongDesc = By.XPath(".//div/h2");

            InventoryItemsInfo InventoryItems = new InventoryItemsInfo();

            Elements eleContainers = new Elements(byContainingDiv);
            foreach (Element currentItemsElements in eleContainers)
            {
                Element currentTable = new Element(currentItemsElements, byResultsTables);
                InventoryInfo currentItem = new InventoryInfo();
                Element eleShort = new Element(currentTable, byShortDesc);
                currentItem.ShortDesc = eleShort.Text;
                Element eleClickable = new Element(byClickable);
                currentItem.ClickableOnPage = eleClickable;
                Element eleLongDesc = new Element(currentItemsElements, byLongDesc);
                currentItem.LongDesc = eleLongDesc.Text;


                InventoryItems.Add(currentItem);
            }

            return InventoryItems;
        }
    }
}
