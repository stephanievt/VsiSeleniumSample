using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracActivitySearchPage : IWebtracActivitySearchPage
    {

        private readonly By byDisplayOptionSelect = By.XPath("//select[@id='display']");
        private readonly By byDispbyBeginMonthSelect = By.XPath("//select[@id='beginmonth']");
        private readonly By byNextMonthButton = By.XPath("//a[@data-tooltip='Next Month >']");
        private readonly By byCalendarHeader = By.XPath("//div[@class='calendar']/div[@class='controls']/h1");
        private readonly By byNextYearButton = By.XPath("//a[@data-tooltip='Next Year >>']");
        public DisplayOptions DisplayOption { get; set; }
        public void DoSearch()
        {
            if (DisplayOption != DisplayOptions.Unspecified)
            {
                this.SelectDisplayOption(DisplayOption);
            }

            new WebtracSearchShared().SearchClick();

            Thread.Sleep(GenericConstantHelper.LongTimeout * 3);
        }

        public void SelectDisplayOption(DisplayOptions option)
        {
            Select selectDisplayOption = new Select(byDisplayOptionSelect);
            selectDisplayOption.ScrollIntoView();
            selectDisplayOption.Highlight();
            selectDisplayOption.SelectByValue(option.ToString());
            selectDisplayOption.Lowlight();
        }

        public void SelectAge(string age)
        {
            // I am no longer convinced there is any value in having the finder BY objects declared per CLASS 
            By byAge = By.XPath("//select[@id='age']");
            Select ageSelect = new Select(byAge);
            ageSelect.SelectByText(age);
        }

        public void NextMonthClick()
        {
            Element anchorNextMonth = new Element(byNextMonthButton);
            anchorNextMonth.Click();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }

        public void NextYearClick()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Element aNextYear = new Element(byNextYearButton);
            aNextYear.Click();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }

        public void SetTypeFilter(string typeValue)
        {
            By by = By.XPath("//select[@id='type']");
            Select sele = new Select(by);
            sele.SelectByText(typeValue);
        }

        public ActivitySectionsInfo GetDayResultsCalendarView(DateTime activitySectionDate)
        {
            ActivitySectionsInfo returnSections = new ActivitySectionsInfo();

            string month = activitySectionDate.ToString("MMMM");
            Select selBeginMonth = new Select(byDispbyBeginMonthSelect);
            selBeginMonth.SelectByText(month);

            // Find the table that contains the calendar
            By byCalendarTable = By.XPath("//div[@class='date-blocks']/table");
            Table tblCalendar = new Table(byCalendarTable);
            tblCalendar.ScrollIntoView();

            string dateForCell = activitySectionDate.DayOfWeek + " " + activitySectionDate.ToString("MM/dd/yyyy");
            By byCellForDay = By.XPath(".//div[text()='" + dateForCell + "']//parent::div//parent::td"); // td
            Element cellForDay = null;
            Elements cellsForDay = new Elements(byCellForDay);
            
            foreach (var cell in cellsForDay)
            {
                string classText = cell.GetAttribute("class");
                if (cell.Visible && classText != "day prev-month-day") // do NOT select previous month cell
                {
                    cellForDay = cell;
                    break;
                }

            }
            // ReSharper disable once PossibleNullReferenceException
            cellForDay.Highlight();
            // Within the cell, there is a div for each section displayed
            By byDivContainingSection = By.XPath(".//div[@class = 'linkwrapper']");
            Elements containingDivs = new Elements(cellForDay, byDivContainingSection);
            // one section for each DIV
            foreach (var div in containingDivs)
            {
                div.Highlight();

                // get the a 
                By bySection = By.XPath(".//a[starts-with(@class, 'block button')]");
                Element sectionElementOnPage = new Element(div, bySection);
                ActivitySectionInfo currentSectionData = new ActivitySectionInfo();

                string stringToParseforValues = sectionElementOnPage.Text;
                // ReSharper disable once RedundantExplicitParamsArrayCreation
                // ReSharper disable once RedundantExplicitArrayCreation
                string[] arrayToParse = stringToParseforValues.Split(new char[] { '\r', '\n' });

                currentSectionData.ShortDescription = arrayToParse[0];
                currentSectionData.SectionCode = String.Empty;
                string[] getDates = arrayToParse[2].Split('-');
                currentSectionData.BeginTime = Convert.ToDateTime(getDates[0].Trim());
                currentSectionData.EndTime = Convert.ToDateTime(getDates[1].Trim());

                currentSectionData.DisplayBackgroundColor = sectionElementOnPage.BackgroundColor;
                switch (sectionElementOnPage.BackgroundColor)
                {
                    case ElementVisibility.Color.LightGreen:
                        currentSectionData.AvailableToPatronCalendarView = ActivitySectionInfo.PatronAvailability.Available;
                        break;
                    case ElementVisibility.Color.Blue:
                        currentSectionData.AvailableToPatronCalendarView = ActivitySectionInfo.PatronAvailability.Unavailable;
                        break;
                }

                returnSections.AddActivitySectionInfo(currentSectionData);
                div.Lowlight();
            }

            return returnSections;
        }


        // get all the activity sections
        // so this will populate ActivitySectionsInfo (plural) which is a list of sections. 
        // Finding elements on page will be done dynamically here.
        public ActivitySectionsInfo GetResultsActivitySectionsDetailView()
        {
            const string Avail = "Available";
            const string Unavail = "Unavailable";
            const string Check = "Check Availability";
            const string Full = "Full";

            // It looks like it might be using on;y the first one for the activity and sections codes and descriptions...
            ActivitySectionsInfo actSectInfo = new ActivitySectionsInfo(); // plural indicates LIST of sections

            // get each of the output tables.
            By byOutputTables = By.Id("arwebsearch_output_table");
            // Observe the DOT leading this XPath expression which is what seeks from the table
            By byActivityColumnText = By.XPath(".//td[contains(@data-title, 'Activity')]");
            By byDescriptionColumnText = By.XPath(".//td[@data-title='Description']");
            By byDatesColumnText = By.XPath(".//td[@data-title='Dates']"); // this will yield a TD with 2 spans; one with the begin date and one with the end date
            By byTimesColumnText = By.XPath(".//td[@data-title='Times']"); // this will yield a TD with 2 spans; one with the begin time and one with the end time
            By byDays = By.XPath(".//td[@data-title='Days']");
            By byStatus =   By.XPath(".//td[@data-title='Availability']");
            By byClickable = By.XPath(".//a[@title='Add To Selection List']");
            

            Tables tables = new Tables(byOutputTables);
            
            foreach (Table table in tables)
            {
                
                table.Highlight();
                By byTbody = By.XPath(".//tbody");
                Element tBody = new Element(table, byTbody);
                By byDataRow = By.XPath(".//tr");
                Elements allRows = new Elements(tBody, byDataRow);
                table.Lowlight();
                foreach (Element row in allRows)
                {
                    
                    row.ScrollIntoView();
                    row.Highlight();
                    ActivitySectionInfo activitySectionInfo = new ActivitySectionInfo();
                    row.Lowlight();
                    // This element is sought fom the desired table. XPath (as mentioned above) DOT 
                    Element element = row.GetChildElement(byActivityColumnText);
                    element.Highlight();
                    activitySectionInfo.ActivityCodeLink = new Element(element, By.TagName("a"));
                    // add to cart link
                    Element tdForAddToCard = row.GetChildElement(By.TagName("td")); // first column
                    Element eleForAddToCart = tdForAddToCard.GetChildElement(By.TagName("a"));
                    activitySectionInfo.AddToCartButton = eleForAddToCart;
                    string[] stringArray = element.Text.Split('-');
                    activitySectionInfo.ActivityInfo = new ActivityInfo();
                    activitySectionInfo.ActivityInfo.ActivityCode = stringArray[0].Trim();
                    activitySectionInfo.SectionCode = stringArray[1].Trim();
                    element.Lowlight();

                    // clickable
                    element = row.GetChildElement(byClickable);
                    activitySectionInfo.AddToCartButton = element;

                    element = row.GetChildElement(byDescriptionColumnText);
                    element.Highlight();
                    activitySectionInfo.ShortDescription = element.Text;
                    element.Lowlight();

                    // Status
                    element = row.GetChildElement(byStatus);
                    element.Highlight();
                    switch (element.Text)
                    {
                        case (Avail):
                            activitySectionInfo.AvailableToPatronListView = ActivitySectionInfo.PatronAvailability.Available ;
                            break;
                        case (Unavail):
                            activitySectionInfo.AvailableToPatronListView = ActivitySectionInfo.PatronAvailability.Unavailable;
                            break;
                        case (Check):
                            activitySectionInfo.AvailableToPatronListView =
                                ActivitySectionInfo.PatronAvailability.CheckAvailability;
                            break;
                        case (Full):
                            activitySectionInfo.AvailableToPatronListView = ActivitySectionInfo.PatronAvailability.Full;
                            break;
                        default:
                            throw new ApplicationException("Value for availability status does not match one of the expected values. Check test and WebTrac functionality. ");
                            
                    }

                    element.Lowlight();

                    // begin and end dates
                    element = row.GetChildElement(byDatesColumnText);
                    element.Highlight();
                    // get spans
                    By byForDates = By.TagName("span");
                    var elements = element.GetWebElement().FindElements(byForDates);
                    activitySectionInfo.BeginDate = Convert.ToDateTime(elements[0].Text).Date;
                    activitySectionInfo.EndDate = Convert.ToDateTime(elements[1].Text).Date;
                    element.Lowlight();

                    // begin and end times
                    element = row.GetChildElement(byTimesColumnText);
                    element.Highlight();
                    elements = element.GetWebElement().FindElements(byForDates);
                    activitySectionInfo.BeginTime = Convert.ToDateTime(elements[0].Text);
                    activitySectionInfo.EndTime = Convert.ToDateTime(elements[1].Text);
                    element.Lowlight();

                    // DAYS 
                    element = row.GetChildElement(byDays);
                    element.Highlight();
                    activitySectionInfo.Sunday = WebTracDomHelpers.MeetDays.Contains(WebTracDomHelpers.Sunday);
                    activitySectionInfo.Monday = WebTracDomHelpers.MeetDays.Contains(WebTracDomHelpers.Monday);
                    activitySectionInfo.Tuesday = WebTracDomHelpers.MeetDays.Contains(WebTracDomHelpers.Tuesday);
                    activitySectionInfo.Wednesday = WebTracDomHelpers.MeetDays.Contains(WebTracDomHelpers.Wednesday);
                    activitySectionInfo.Thursday = WebTracDomHelpers.MeetDays.Contains(WebTracDomHelpers.Thursday);
                    activitySectionInfo.Friday = WebTracDomHelpers.MeetDays.Contains(WebTracDomHelpers.Friday);
                    activitySectionInfo.Saturday = WebTracDomHelpers.MeetDays.Contains(WebTracDomHelpers.Saturday);
                    element.Lowlight();



                    actSectInfo.AddActivitySectionInfo(activitySectionInfo);
                    row.Lowlight();

                }

            }


            return actSectInfo;
        }

        public string GetCalendarHeader()
        {
            Element lblHeader = new Element(byCalendarHeader);
            return lblHeader.Text;
        }

        public string GetCalendarHeaderMonth()
        {
            string header = GetCalendarHeader();
            var segments = header.Split('-');
            return segments[0].Trim();

        }

        public string GetCalendaryHeaderYear()
        {
            string header = GetCalendarHeader();
            var segments = header.Split('-');
            return segments[1].Trim();
        }

        public void SetActivityNumberFilter(string activityCode)
        {
            By by = By.XPath("//input[@id='primarycode']");
            Textbox txt = new Textbox(by);
            txt.SetText(activityCode);
        }

        public void SetLocationFilter(string location)
        {
            By by = By.XPath("//select[@id='location']");
            Select sele = new Select(by);
            sele.SelectByText(location);
        }
    }
}
