using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelRentalClass : UpdatePanelsCommonButtons, IUpdatePanel
    {
        
        // finders
        private readonly By byShortDescription = By.XPath("//input[starts-with(@id,'rnrentalclass_shortdescription')]");
        private readonly By byRentalClass = By.XPath("//input[starts-with(@id,'rnrentalclass_rentalclass')]");

        // ReSharper disable once RedundantDefaultMemberInitializer 
        // I want this expressly shown here.
        private bool IsDateTimeSettingExpanded = false;
        
        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetDefaultBeginDate(DateTime dateToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[@name='rnrentalclass_defaultbegindate']");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(dateToSet);
        }

        public void SetDefaultEndDate(DateTime dateToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[@name='rnrentalclass_defaultenddate']");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(dateToSet);
        }

        public void SetShortDescription(string value)
        {
            Textbox txt = new Textbox(byShortDescription);
            txt.SetText(value);
        }

        public void SetRentalClass(string value)
        {
            Textbox txt = new Textbox(byRentalClass);
            txt.SetText(value);
        }

        public void SetDefaultRentalDays(int daysToSet)
        {
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultrentaldays')]");
            Textbox txt = new Textbox(by);
            txt.SetText(daysToSet.ToString(), Textbox.MaskType.Numeric);
        }

        public void SetAllDefaulEndTimes(TimeSpan timeToSet)
        {
            SetSundayDefaultEndTime(timeToSet);
            SetMondayDefaultEndTime(timeToSet);
            SetTuesdayDefaultEndTime(timeToSet);
            SetWednesdayDefaultEndTime(timeToSet);
            SetThursdayDefaultEndTime(timeToSet);
            SetFridayDefaultEndTime(timeToSet);
            SetSaturdayDefaultEndTime(timeToSet);
        }

        public void SetSundayDefaultBeginTime(TimeSpan timetoSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultbegintimesunday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timetoSet), Textbox.KeyToPress.Tab);
        }

        public void SetSundayDefaultEndTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultendtimesunday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }


        public void SetMondayDefaultBeginTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultbegintimemonday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetMondayDefaultEndTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultendtimemonday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetTuesdayDefaultBeginTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultbegintimetuesday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetTuesdayDefaultEndTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultendtimetuesday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetWednesdayDefaultBeginTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultbegintimewednesday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetWednesdayDefaultEndTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultendtimewednesday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetThursdayDefaultBeginTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultbegintimethursday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetThursdayDefaultEndTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultendtimethursday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetFridayDefaultBeginTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultbegintimefriday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetFridayDefaultEndTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultendtimefriday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetSaturdayDefaultBeginTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultbegintimesaturday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        public void SetSaturdayDefaultEndTime(TimeSpan timeToSet)
        {
            ExpandDateTimeSettings();
            By by = By.XPath("//input[starts-with(@id, 'rnrentalclass_defaultendtimesaturday')]");
            Textbox txt = new Textbox(by);
            txt.SetText(FormatTimeSpanForEntry(timeToSet), Textbox.KeyToPress.Tab);
        }

        private string FormatTimeSpanForEntry(TimeSpan timeToFormat)
        {
            DateTime time = DateTime.Today.Add(timeToFormat);
            string displayTime = time.ToString("hh:mm tt"); // It will give "03:00 AM"
            return displayTime;

        }

        private void ExpandDateTimeSettings()
        {
            By byHeader = By.XPath("//h4[text()='Date / Time Settings']");
            By byBeginDateLabel = By.XPath("//label[text()='Default Begin Date']");

            Element beginDateLabel = new Element(byBeginDateLabel);
            if (!IsDateTimeSettingExpanded) // do not execute this code multiple times for several text box setters
            {
                if (!beginDateLabel.Visible)
                {
                    Element eleHeader = new Element(byHeader);
                    eleHeader.Click();
                    IsDateTimeSettingExpanded = true;
                }
            }
        }
    }
}
