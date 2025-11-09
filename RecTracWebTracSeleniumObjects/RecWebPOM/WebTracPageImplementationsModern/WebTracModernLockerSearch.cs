using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernLockerSearch : IWebTracLockerSearch
    {

        public LockersInfo GetLockersOnDetailPage()
        {
            LockersInfo lockers = new LockersInfo();

            By byResultContainer = By.XPath("//div[@class='result-content']");
            Elements containerElements = new Elements(byResultContainer);

            // by objects used on page
            By byLongDesc = By.TagName("h2");
            By byTableForResults = By.XPath(".//table[@id='lkwebsearch_output_table']/tbody");
            By byClickable = By.XPath(".//td/a"); // first call, has no identifier
            By byCode = By.XPath(".//td[@data-title='Locker']");
            By byShortDesc = By.XPath(".//td[@data-title='Description']");


            foreach (Element container in containerElements)
            {
                container.Highlight();
                
                
                Element eleLongDesc = new Element(container, byLongDesc);
                string currentLongDescFromHeader = eleLongDesc.Text;

                // within table in the container, loop through rows
                Element table = new Element(container, byTableForResults);
                Elements rows = new Elements(table, By.TagName("tr"));
                container.Lowlight();
                foreach (Element row in rows)
                {
                    row.Highlight();
                    LockerInfo currentLocker = new LockerInfo();
                    currentLocker.LongDescription = currentLongDescFromHeader;

                    Element clickable = new Element(row, byClickable);
                    currentLocker.ClickableOnPage = clickable;

                    Element shortDesc = new Element(row, byShortDesc);
                    currentLocker.ShortDescription = shortDesc.Text;

                    Element code = new Element(row, byCode);
                    currentLocker.LockerCode = code.Text;

                    row.Lowlight();

                    lockers.Add(currentLocker);
                }


            }


            return lockers;

        }
    }
}
