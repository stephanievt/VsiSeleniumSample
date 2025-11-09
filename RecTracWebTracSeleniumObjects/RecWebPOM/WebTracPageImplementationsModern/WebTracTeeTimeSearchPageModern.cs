using System;
using System.ComponentModel;
using OpenQA.Selenium;
using System.Threading;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracTeeTimeSearchPageModern : IWebTracTeeTimeSearchPage
    {
        
        public TeeTimesInfo GetTeeTimesOnDetailPage()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            TeeTimesInfo teeTimes = new TeeTimesInfo();

            By byHeaderDivForExpand = By.XPath("//div[contains(@class, 'result-content tablecollapsecontainer')]");
            Elements headers = new Elements(byHeaderDivForExpand);
            foreach (Element header in headers)
            {
                if (!header.GetAttribute("class").Contains("tablecollapsecontainer--open"))
                {
                    header.Click();
                }
                By byTable = By.XPath(".//table[@id='grwebsearch_output_table']/tbody");
                Element currentTable = new Element(byTable);
                By byRow = By.XPath(".//tr");
                Elements rows = new Elements(currentTable, byRow);
                foreach (Element row in rows)
                {
                    TeeTimeInfo currentTeeTime = new TeeTimeInfo();
                    By byClickable = By.XPath(".//td/a");  // first cell
                    currentTeeTime.ClickableOnPage = new Element(row, byClickable);
                    By byTime = By.XPath(".//td[@data-title='Time']");
                    currentTeeTime.Time = new Element(row, byTime).Text;
                    By byDate = By.XPath(".//td[@data-title='Date']");
                    currentTeeTime.Date = new Element(row, byDate).Text;
                    By byHOles = By.XPath(".//td[@data-title='Holes']");
                    currentTeeTime.Holes = new Element(row, byHOles).Text;
                    By bySlots = By.XPath(".//td[@data-title='Open Slots']");
                    currentTeeTime.Slots = Convert.ToInt32(new Element(row, bySlots).Text);
                    teeTimes.Add(currentTeeTime);
                }

            }


            return teeTimes;
        }

        public void SetDisplayOption(DisplayOptions displayOptions)
        {
            if (displayOptions == DisplayOptions.Map || displayOptions == DisplayOptions.Unspecified)
            {
                throw new InvalidEnumArgumentException("Invalid display option for tee time search");
            }

            string xPath = "//button[starts-with(@id, 'display_vm')]";
            By by = By.XPath(xPath);
            Button btn = new Button(by);
            btn.Click();
            
            // containing div
            By byContainer = By.XPath("//div[@role='listbox']");
            Element container = new Element(byContainer);
            By bySpan = By.XPath(".//span[text()= '" +  displayOptions + "']");
            Element click = new Element(container, bySpan);
            click.Click();

        }
    }
}
