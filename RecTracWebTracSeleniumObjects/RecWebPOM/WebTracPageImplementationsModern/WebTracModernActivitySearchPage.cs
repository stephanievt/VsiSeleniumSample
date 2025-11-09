using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernActivitySearchPage : IWebtracActivitySearchPage
    {
        public DisplayOptions DisplayOption { get; set; }
        public void DoSearch()
        {
            if (DisplayOption != DisplayOptions.Unspecified)
            {
                this.SelectDisplayOption(DisplayOption);
            }

            new WebTracModernSearchShared().SearchClick();

            Thread.Sleep(GenericConstantHelper.LongTimeout * 3);
        }

        public void SelectDisplayOption(DisplayOptions option)
        {
            // As I work with the dev team, we will get better identifiers for this stuff

            By byContainingDiv = By.XPath("//div[contains(@class, 'result-criteria')]");
            By byLabelSibling = By.XPath(".//span[text()='Display Option']//parent::label");

            // Get the label then the following sibline then the button to click
            // the DIV holding the UL is a sibling of the button

            Element elementContainingDiv = new Element(byContainingDiv);
            elementContainingDiv.Highlight();
            elementContainingDiv.Lowlight();
            Element elementLabel = new Element(elementContainingDiv, byLabelSibling);
            elementLabel.Highlight();
            elementLabel.Lowlight();
            Element buttonForDrop = elementLabel.GetFollowingSibling("div");
            buttonForDrop.Highlight();
            buttonForDrop.Lowlight();
            buttonForDrop.Click();
            Element divContainingUl = buttonForDrop.GetFollowingSibling("div");
            By byLi = By.XPath(".//li[@data-value='" + option.ToString()  + "']");
            Element elementToSelect = new Element(divContainingUl, byLi);
            elementToSelect.Click();



        }

        public void SetActivityNumberFilter(string activityNumber)
        {

            Element containingDiv = ExpandDesiredFilterElement("primarycode");
            By byCodeInput = By.XPath(".//input[@id='primarycode']");
            Textbox txt = new Textbox(containingDiv, byCodeInput);
            txt.SetText(activityNumber);
        }

        public void SetLocationFilter(string location)
        {
            Element containingDiv = ExpandDesiredFilterElement("location");
            By byElement = By.XPath(".//li[@title='" +  location + "']");
            Element ele = new Element(containingDiv, byElement);
            ele.Click();
        }

        private Element ExpandDesiredFilterElement(string labelForText)
        {
            By byContainingDiv = By.XPath("//label[@for='" + labelForText + "']//parent::div");
            Element containingDiv = new Element(byContainingDiv);
            containingDiv.Highlight();
            containingDiv.ScrollIntoView();
            containingDiv.Lowlight();
            if (containingDiv.GetAttribute("class").Contains("state-collapsed"))
            {
                containingDiv.Click();
            }

            return containingDiv;
        }

        public void SelectAge(string age)
        {

            ExpandDesiredFilterElement("age");

            // Click Clear selection first
            // Container for links / contents
            By byContainerForContents = By.XPath("//div[starts-with(@class, 'newline search-criteria')]/label[@for='age']");
            Element eleContainerForContents = new Element(byContainerForContents).GetParentElement();

            By byClearSelection = By.XPath(".//a[text()='Clear Selection']");
            Element eleClear = new Element(eleContainerForContents, byClearSelection);
            eleClear.Click();

            By byThingToClick = By.XPath("//span[@class='listitem__text' and text()='" + age  + "']//preceding-sibling::span");
            Element ele = new Element(byThingToClick);
            ele.Click();
        }

        public void SelectBeginMonthFromSelect(string monthName)
        {
            
            Element containingDiv = ExpandDesiredFilterElement("beginmonth");
            
            // button for expand
            By byClickToExpandSelect = By.XPath("//button[starts-with(@id, 'beginmonth_vm_1_button')]");
            Element eleToExpand = new Element(byClickToExpandSelect);
            if (!eleToExpand.GetAttribute("class").Contains("combobox--state-focus"))
            {
                eleToExpand.Click();
            }

            By byMonthToClick = By.XPath(".//span[text()='"+  monthName + "']");
            Element monthToClick = new Element(containingDiv, byMonthToClick);
            monthToClick.Click();

        }

        public void SetTypeFilter(string typeValue)
        {
            Element containingDiv = ExpandDesiredFilterElement("type");
            // li to click
            By byItem = By.XPath(".//li[@data-value='" + typeValue  + "']");
            Element ele = new Element(containingDiv, byItem);
            ele.Click();
        }

        public void NextMonthClick()
        {
            By by = By.XPath("//a[contains(text(), 'Next Month')]");
            Element ele = new Element(by);
            ele.Click();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }

        public void NextYearClick()
        {
            By by = By.XPath("//a[contains(text(), 'Next Year')]");
            Element ele = new Element(by);
            ele.Click();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }

        public ActivitySectionsInfo GetDayResultsCalendarView(DateTime activitySectionDate)
        {
            ActivitySectionsInfo returnSections = new ActivitySectionsInfo();

            string month = activitySectionDate.ToString("MMMM");
            // In Search Select begin month
            SelectBeginMonthFromSelect(month);

            // Find the table that contains the calendar
            By byCalendarTable = By.XPath("//table[@class='calendar__month']");
            Table tblCalendar = new Table(byCalendarTable);
            tblCalendar.ScrollIntoView();
            
            string dateForCell = activitySectionDate.DayOfWeek + " " + activitySectionDate.ToString("MM/dd/yyyy");
            By byCellForDay = By.XPath(".//span[text()='" + dateForCell + "']//parent::button//parent::div//parent::td"); // td
            Element cellForDay = new Element(tblCalendar, byCellForDay);
            cellForDay.Highlight();

            // each section is a hyperlink in the cell
            By bySectionLinks = By.TagName("a");
            Elements sectionsElements = new Elements(cellForDay, bySectionLinks);
            foreach (Element sectionElement in sectionsElements)
            {
                ActivitySectionInfo currentSection = new ActivitySectionInfo();
                string wip = sectionElement.Text;
                var arrayOfWip = wip.Split(new[] {'\r', '\n'}, StringSplitOptions.RemoveEmptyEntries);

                currentSection.ShortDescription = arrayOfWip[0];
                var arrayOfTime = arrayOfWip[1].Split('-');
                currentSection.BeginTime = Convert.ToDateTime(arrayOfTime[0]);
                currentSection.EndTime = Convert.ToDateTime(arrayOfTime[1]);
                string availableTemp = GeneralHelpers.ProperCase(sectionElement.GetAttribute("title"));
                switch (availableTemp)
                {
                    case "Available":
                        currentSection.AvailableToPatronCalendarView = ActivitySectionInfo.PatronAvailability.Available;
                        break;
                    case "Unavailable":
                        currentSection.AvailableToPatronCalendarView = 
                            ActivitySectionInfo.PatronAvailability.Unavailable;
                            break;
                    default:
                        throw new ApplicationException("Value not set");
                        
                }
                

                returnSections.AddActivitySectionInfo(currentSection);
            }

            return returnSections;

        }

        public ActivitySectionsInfo GetResultsActivitySectionsDetailView()
        {

            const string Avail = "Available";
            const string Unavail = "Unavailable";
            const string Check = "Check Availability";
            const string Full = "Full";

            // get each of the output tables.
            // Observe the DOT leading this XPath expression which is what seeks from the table
            By byActivityColumnText = By.XPath(".//td[contains(@data-title, 'Activity')]");
            By byDescriptionColumnText = By.XPath(".//td[@data-title='Description']");
            By byDatesColumnText = By.XPath(".//td[@data-title='Dates']"); // this will yield a TD with 2 spans; one with the begin date and one with the end date
            By byTimesColumnText = By.XPath(".//td[@data-title='Times']"); // this will yield a TD with 2 spans; one with the begin time and one with the end time
            By byDays = By.XPath(".//td[@data-title='Days']");
            By byStatus = By.XPath(".//td[@data-title='Availability']");

            ActivitySectionsInfo allSections = new ActivitySectionsInfo();
            ActivityInfo activity = new ActivityInfo();
            ActivitySectionInfo activitySection = new ActivitySectionInfo();



            // h2 has the activity
            By byActivitySegment = By.XPath("//h2/em");
            Elements actSegments = new Elements(byActivitySegment);
            foreach (Element actSegment in actSegments)
            {
                activity.ActivityCode = actSegment.Text;
                activitySection.ActivityInfo = activity;

                // If the parent (up a couple) is COLLAPSED, click it
                Element parentToExpand = actSegment.GetParentElement("h2").GetParentElement("div")
                    .GetParentElement("div").GetParentElement("div");
                if (parentToExpand.GetAttribute("style").Contains("overflow: hidden"))
                {
                    parentToExpand.Click();
                }

                // rows in tbody
                By byContainerForRows = By.XPath(".//table[@id='arwebsearch_output_table']/tbody");
                Element tableResults = new Element(parentToExpand, byContainerForRows);
                Elements allRows = new Elements(tableResults, By.TagName("tr"));
                foreach (Element row in allRows)
                {
                    row.ScrollIntoView();
                    row.Highlight();
                    ActivitySectionInfo activitySectionInfo = new ActivitySectionInfo();

                    // This element is sought fom the desired table. XPath (as mentioned above) DOT 
                    Element element = row.GetChildElement(byActivityColumnText);
                    element.Highlight();
                    // get activity code clickable lin k
                    Element actCodeLink = new Element(element, By.TagName("a"));
                    activitySectionInfo.ActivityCodeLink = actCodeLink;
                    // Get click able element on page which on the detail page is an ANCHOR child to the FIRST td
                    By byFirstTD = By.TagName("td");
                    Element firstTd = row.GetChildElement(byFirstTD);
                    By byClickableElement = By.XPath(".//a");
                    activitySectionInfo.AddToCartButton = new Element(firstTd, byClickableElement);
                    string[] stringArray = element.Text.Split('-');
                    activitySectionInfo.ActivityInfo = new ActivityInfo();
                    activitySectionInfo.ActivityInfo.ActivityCode = stringArray[0].Trim();
                    activitySectionInfo.SectionCode = stringArray[1].Trim();
                    element.Lowlight();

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
                            activitySectionInfo.AvailableToPatronListView = ActivitySectionInfo.PatronAvailability.Available;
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



                    allSections.AddActivitySectionInfo(activitySectionInfo);
                    row.Lowlight();

                }

            }



            return allSections;
        }

        public string GetCalendarHeader()
        {
            By by = By.XPath("//h1[@class='calendar__header']");
            Element ele = new Element(by);
            return ele.Text; 

        }

        public string GetCalendarHeaderMonth()
        {
            By by = By.XPath("//h1[@class='calendar__header']/strong");
            Element ele = new Element(by);
            return ele.Text;
        }

        public string GetCalendaryHeaderYear()
        {
            By by = By.XPath("//h1[@class='calendar__header']/span");
            Element ele = new Element(by);
            return ele.Text;
        }

    }
}
