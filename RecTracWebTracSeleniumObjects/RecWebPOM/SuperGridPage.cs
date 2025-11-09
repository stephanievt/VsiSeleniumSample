using System;
using System.Collections.Generic;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class SuperGridPage
    {
        private static SuperGridPage instance;

        public void SetStartTimePersonalTrainerPanel(string startTime)
        {
            By by = By.XPath("//input[starts-with(@id, 'startTime')]");
            Textbox txt = new Textbox(by);
            txt.SetText(startTime);
        }
        public void SetEndTimePersonalTrainerPanel(string endTime)
        {
            By by = By.XPath("//input[starts-with(@id, 'endTime')]");
            Textbox txt = new Textbox(by);
            txt.SetText(endTime);
        }
        public Table DataTable_Search
        {
            get
            {
                By by = By.XPath("//table[contains(@aria-describedby,'supergridsearch')]");
                return new Table(by);
            }
        }

        public Table DataTable_Grid
        {
            get
            {
                By by = By.XPath("//table[@class='grid']");
                return new Table(by);
            }
        }
        public Table DataTable_ShoppingCart
        {
            get
            {
                By by = By.XPath("//table[contains(@aria-describedby,'globalsalesarea_detaildatagrid')]");
                return new Table(by);
            }
        }

        private SuperGridPage()
        {

        }

        public static SuperGridPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SuperGridPage();
                }

                return instance;
            }
        }

        public bool SuperGridContainsEventDetails(string text)
        {
            //By byEvent = By.XPath("//table[@class='grid']//div[contains(@class,'status-household')]//span[@class='scheduler-event-label' and contains(text().Extract(),'" + text + "')]");
            By byEvent = By.XPath("//table[@class='grid']//div[contains(@class,'status-household')]//span[@class='scheduler-event-label']");
            try
            {
                Element el = new Element(byEvent);
                if (el.Text.Contains(text))
                    return true;
                else return false;
            }
            catch
            {
                return false;
            }
        }

        public void SearchClick()
        {
            By bySearch = By.XPath("//button[contains(@id,'search')]");
            Element button = new Element(bySearch);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            button.GetWebElement().Click();
        }

        public void PaymentButtonClick()
        {
            By byBtn = By.XPath("//button[contains(@title,'Payment')]");
            Element button = new Element(byBtn);
            button.Click();
        }

        public void ViewInSuperGridClick()
        {
            By byBtn = By.XPath("//button[@title='View In Super Grid']");
            Element button = new Element(byBtn);
            button.Click();
        }
        public void EventDetails_WeekdayButtonClick()
        {
            By byFilter = By.XPath("//label[text()='Weekdays']/..//button[1]");
            Button btn = new Button(byFilter);
            btn.Click();
        }
        public void EventDetails_SetWeekday(string input)
        {
            By byVal = By.XPath("//input[contains(@id,'patternWeekday') and @value='"+input+"']");
            Elements el = new Elements(byVal);
            foreach (Element e in el)
            {
                if (e.Visible)
                {
                    e.Click();
                    break;
                }
            }
        }
        public bool EventDetails_WeekdayElementButtonExist(string input)
        {
            By byVal = By.XPath("//input[contains(@id,'patternWeekday') and @value='" + input + "']");
            Button btn = new Button(byVal);
            return btn.Exists;
            
        }

        public void EventDetails_SetPatternEndDate(DateTime date)
        {
            By by = By.XPath("//input[starts-with(@id, 'patternEndDate-details')]");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(date);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void CloseErrorPanel()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By by = By.XPath("//span[text()='Error!']/../..//div[contains(@class,'buttonpane')]//span[text()='Close']");
            Element button = new Element(by);
            button.Click();
        }

        public bool ErrorReceived()
        {
            By by = By.XPath("//span[text()='Error!']");
            Element panel = new Element(by);
            return panel.Exists;
        }

        internal string EventDetails_GetEveryXDaysText()
        {
            By byInput = By.XPath("//label[text()='Every X Days']/..//input[1]");
            Textbox txt = new Textbox(byInput);
            return txt.Text;
        }

        public void EventDetails_AddToCartButtonClick()
        {
            By byPattern =
                By.XPath(".//button[starts-with(@id, 'buttonPattern-details')]");
            By byCart = By.XPath(".//button[starts-with(@id, 'buttonCart-details')]");

            Dialog dialog = new Dialog("Event Details");

            try
            {
                Element button = new Element(dialog.DialogElement, byPattern);
                button.Click();
            }
            catch (Exception)
            {
                Element button = new Element(dialog.DialogElement, byCart);
                button.Click();
            }

            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        internal void EmptyCart()
        {            
            By byRemove = By.XPath("//button[contains(@data-buttongroup,'emptycart')]");
            By byEmptyCart = By.XPath("//button[@title='Empty Cart']");
            Element button = new Element(byRemove);
            button.Click();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Element button2 = new Element(byEmptyCart);
            button2.Click();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void EventDetails_SetPatternStartTime(string time)
        {
            By byInput = By.XPath("//label[text()='Pattern Start Time']//..//input[1]");
            Textbox txt = new Textbox(byInput);
            txt.SetText(time, Textbox.KeyToPress.Enter);
        }

        public void EventDetails_SetPatternStartTime(DateTime time)
        {
            // format the date to correct string
            string timeToEnter = time.ToString("t");
            EventDetails_SetPatternStartTime(timeToEnter);
        }

        public void EventDetails_SetPatternEndTime(string time)
        {
            By byInput = By.XPath("//label[text()='Pattern End Time']//..//input[1]");
            Textbox txt = new Textbox(byInput);
            txt.SetText(time, Textbox.KeyToPress.Enter);
        }

        public void EventDetails_SetPatternStartDate(DateTime date)
        {
            By by = By.XPath("//input[starts-with(@id, 'patternStartDate-details')]");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(date);
        }

        public void SetStartDate(DateTime dateToSet)
        {
            By by = By.XPath("//input[starts-with(@id, 'startDate-details')]");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(dateToSet);

        }

        public void SetStartTime(DateTime timeToSet)
        {
            string timeToEnter = timeToSet.ToString("t");
            By by = By.XPath("//input[starts-with(@id, 'startTime-details')]");
            Textbox txt = new Textbox(by);
            txt.SetText(timeToEnter);

        }

        public void SetEndTime(DateTime timeToSet)
        {
            string timeToEnter = timeToSet.ToString("t");
            By by = By.XPath("//input[starts-with(@id, 'endTime-details')]");
            Textbox txt = new Textbox(by);
            txt.SetText(timeToEnter);
        }

        public void SetEndDate(DateTime dateToSet)
        {
            By by = By.XPath("//input[starts-with(@id, 'endDate-details')]");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(dateToSet);

        }

        public void EventDetails_SetPatternOption(string input)
        {
            By byInput = By.XPath("//label[text()='Pattern Option']/..//input[1]");
            Textbox txt = new Textbox(byInput);
            txt.SetText(input, Textbox.KeyToPress.Enter);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public bool EventDetails_WeeksElementButtonExists(string input)
        {
            By byVal = By.XPath("//li[@class=' ']//span[text()='" + input + "']");
            Button btn = new Button(byVal);
            return btn.Exists;
        }

        public void EventDetails_WeeksButtonClick()
        {
            By byFilter = By.XPath("//label[text()='Weeks']/..//button[1]");
            Button btn = new Button(byFilter);
            btn.Click();
        }

        public void EventDetails_SetResource(string input)
        {
            By byInput = By.XPath("//label[text()='Resource']/..//input[1]");
            Textbox txt = new Textbox(byInput);
            txt.SetText(input, Textbox.KeyToPress.Enter);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        internal void EventDetails_RandomDatesButtonClick()
        {                 
            By datepicker = By.XPath("//div[contains(@class,'ui-datepicker-inline')]");
            DatePicker dp = new DatePicker(datepicker);
            if (dp.Visible)
            {
                By by = By.XPath("//label[text()='Random Dates']/..//input[1]");
                Button btn2 = new Button(by);
                btn2.Click();
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
            }
            else
            {
                By byFilter = By.XPath("//label[text()='Random Dates']/..//button[1]");
                Button btn = new Button(byFilter);
                btn.Click();
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
            }
        }

        public void CreateEvent()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By byBtn = By.XPath("//td[@class='scheduler-cell ui-widget-content']");
            Element elem = new Element(byBtn);
            elem.DoubleClick();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }

        public void SearchPage_SearchClick()
        {
            By bySearch = By.XPath("//button[@title='Search']");
            Element button = new Element(bySearch);
            button.Click();
        }
        public void SearchPage_SetEndDate(DateTime date)
        {
            By datepicker = By.XPath("//span[text()='Reservation End Date']//..//..//button[1]");
            DatePicker dp = new DatePicker(datepicker);
            dp.SetDate(date);
        }

        public void SearchPage_SetStartDate(DateTime date)
        {
            By datepicker = By.XPath("//span[text()='Reservation Begin Date']//..//..//button[1]");
            DatePicker dp = new DatePicker(datepicker);
            dp.SetDate(date);
        }

        public void EventDetails_SetWeeks(string input)
        {
            By byVal = By.XPath("//li[@class=' ']//span[text()='" + input + "']");
            Elements el = new Elements(byVal);
            foreach (Element e in el)
            {
                if (e.Visible)
                {
                    e.Click();
                    break;
                }
            }
        }

        public bool EventDetails_RandomDatesDatePickerExists()
        {
            By datepicker = By.XPath("//div[contains(@class,'ui-datepicker-inline')]");
            DatePicker dp = new DatePicker(datepicker);
            if (dp.Exists)
            {
                By byFilter = By.XPath("//label[text()='Random Dates']/..//input[1]");
                Button btn = new Button(byFilter);
                btn.Click();
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
                return true;
            }
            return false;
        }

        public void SearchPage_SetSearchInput(string input)
        {
            By byInput = By.XPath("//input[contains(@id,'supergridsearch_searchcharacter')]");
            Textbox txt = new Textbox(byInput);
            txt.SetText(input, Textbox.KeyToPress.Enter);
        }

        public void SetProfile(string profile)
        {
            By byProfile = By.XPath("//div[contains(@class,'newline profile-wrap')]//input[1]");
            Textbox txt = new Textbox(byProfile);
            txt.SetText(profile, Textbox.KeyToPress.Enter);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void EventDetails_RandomDatesDatePickerSelect(List<DateTime> dates)
        {
            By datepicker = By.XPath("//input[@data-scheduler-change-option1='patternRandomDates']");
            DatePickerMulti dp = new DatePickerMulti(datepicker);
            dp.SetDates(dates);

        }


        public void StartRentalClick()
        {
            By byStartRental = By.XPath("//button[@title='Start Rental']");
            Element button = new Element(byStartRental);
            button.Click();
        }

        public void OpenFirstEventOf(string itemName)
        {
            By byEvent = By.XPath("//div[contains(@data-scheduler-tooltip,'"+itemName+"')]//span[@class='scheduler-event-label']");
            Element el = new Element(byEvent);
            el.DoubleClick();
        }

        public void UpdateFeesFromCartClick()
        {

            By by = By.XPath("//button[starts-with(@id, 'globalsalesarea_buttonupdatefeesfromcart')]");
            Button btn = new Button(by);
            btn.Click();
        }

        public void SetPersonalTrainerEventStartDate(DateTime startDate)
        {
            By by = By.XPath("//input[@data-scheduler-change-option1='startDate']");
            DatePickers dtPicks = new DatePickers(by);
            dtPicks[1].SetDate(startDate);


        }

        public void SetPersonalTrainerEventEndDate(DateTime endDate)
        {
            By by = By.XPath("//input[@data-scheduler-change-option1='endDate']");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(endDate);

        }


        public void SetPersonalTrainerEventStartTime(DateTime startTime)
        {
            // get time portion and format
            string startTimeString = startTime.ToString("hh:mm tt");
            By by = By.XPath("//input[starts-with(@id, 'startTime-details')]");
            Textbox txt = new Textbox(by);
            txt.SetText(startTimeString);

        }

        public void SetPersonalTrainerEventEndTime(DateTime endTime)
        {
            string endTimeString = endTime.ToString("hh:mm tt");
            By by = By.XPath("//input[starts-with(@id, 'endTime-details')]");
            Textbox txt = new Textbox(by);
            txt.SetText(endTimeString);

        }

        public void SetMemberDetails(HouseholdInfo memberLookup, bool isCourt = false)
        {
            // have to use the picklist
            By by = By.XPath("//div[@dataautoid='dialog-screen']");
            Element parent = new Element(by);
            string pickName;
            if (isCourt)
            {
                pickName = "crtimeupdate_crmemberlookup1";
            }
            else
            {
                pickName = "pttimeupdate_ptmemberlookup1";
            }
            PickListElement pickMember = new PickListElement(parent, pickName);
            pickMember.SelectionButtonClick();

            PlayersPicklist playersSelect = new PlayersPicklist();
            playersSelect.SetSearch(memberLookup.PrimaryLastName);
            playersSelect.SearchClick();
            playersSelect.DataTable.SelectRow(0);
            playersSelect.SelectClick();

        }


        public void MemberDetailsProcessandFinishClick()
        {
            By byParent = By.XPath("//div[@dataautoid='dialog-screen']");
            Element parent = new Element(byParent);
            //You have seen this title WITH and without the typo in the title
            try
            {
                By by = By.XPath(".//button[@title='Process and Finsh']");
                Button btn = new Button(parent, by);
                btn.Click();
            }
            catch (NoSuchElementException)
            {
                By by = By.XPath(".//button[@title='Process and Finish']");
                Button btn = new Button(parent, by);
                btn.Click();
            }
        }

        public void EventDetailsSetStartDate(DateTime startDate)
        {
            By by = By.XPath("//input[starts-with(@id, 'startDate-details')]");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(startDate);
        }

        public void EventDetailsSetEndDate(DateTime endDate)
        {
            By by = By.XPath("//input[starts-with(@id, 'endDate-details')]");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(endDate);

        }

        public void EventDetailsStartTime(string startTime)
        {
            By by = By.XPath("//input[starts-with(@id, 'startTime-details')]");
            Textbox txt = new Textbox(by);
            txt.SetText(startTime);
        }

        public void EventDetailsEndTime(string endTime)
        {
            By by = By.XPath("//input[starts-with(@id, 'endTime-details')]");
            Textbox txt = new Textbox(by);
            txt.SetText(endTime);
        }

        public void AddToCartButtonClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'buttonCart-details')]");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
