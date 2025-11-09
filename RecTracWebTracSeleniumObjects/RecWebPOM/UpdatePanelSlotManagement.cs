using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelSlotManagement : UpdatePanelsCommonButtons, IUpdatePanel
    {
        public enum AmPm
        {
            AM,
            PM
        }

        public void SetLocation(string value)
        {
            By by = By.XPath("//input[@name='saslot_combokey']");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);

        }

        public void SetChangeValue(string value)
        {
            // is value a valid integer
            bool result = int.TryParse(value, out int i); 
            if (!result)
            {
                throw new ArgumentException("The value MUST be convertible to an integer for input into this field.");
            }
            SetTotalSlots(i);

        }

        public void SetTotalSlots(int slots)
        {
            string sSlots = slots.ToString();
            By by = By.XPath("//input[@name='saslot_maxcount']");
            Textbox txt = new Textbox(by);
            txt.SetText(sSlots, Textbox.MaskType.Numeric);
        }

        public void SetDate(DateTime dateToSet)
        {
            By by = By.XPath("//input[starts-with(@id, 'saslot_slotdate')]");
            DatePicker dt = new DatePicker(by);
            dt.SetDate(dateToSet);
        }

        public void SetBeginTime(string hh, string mm, AmPm ampm)
        {
            By by = By.XPath("//input[@name='saslot_begintime']");
            Textbox txt = new Textbox(by);

            hh = hh.PadLeft(2, '0');
            mm = mm.PadLeft(2, '0');

            string valueToSet = FormatTimeString(hh, mm, ampm);
            txt.SetText(valueToSet);

        }

        public void SetEndTime(string hh, string mm, AmPm ampm)
        {
            By by = By.XPath("//input[@name='saslot_endtime']");
            Textbox txt = new Textbox(by);
            string valueToSet = FormatTimeString(hh, mm, ampm);
            txt.SetText(valueToSet);
        }

        private string FormatTimeString(string hh, string mm, AmPm ampm)
        {
            hh = hh.PadLeft(2, '0');
            mm = mm.PadLeft(2, '0');

            string valueToSet = hh + ":" + mm + ampm.ToString();
            return valueToSet;
        }
    }
}
