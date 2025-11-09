using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleSlotManagement 
    {
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'saslotmain_datagrid')]/tbody"));


        public void SetDateFilter(DateTime dateToSet)
        {
            By by = By.XPath("//input[contains(@name, 'filter_saslot_slotdate')]");
            DatePicker dtPick = new DatePicker(by);
            dtPick.SetDate(dateToSet);
        }

        public void SetLocationFilter(string facility)
        {
            By by = By.XPath("//input[contains(@name, 'filter_saslot_slotdate')]");
            Textbox txt = new Textbox(by);
            txt.SetText(facility, Textbox.KeyToPress.Enter);
        }

        public string TotalSlots
        {
            get
            {
                By by = By.XPath(".//td[@data-property='saslot_maxcount']");
                Element ele = new Element(DataGrid, by);
                // gets the first one.
                string totalSlots = ele.Text;
                return totalSlots;
            }
        }

        public int TotalSlotsNum
        {
            get
            {
                return Convert.ToInt32(TotalSlots);
            }
        }

        public string GetChangedText()
        {
            return TotalSlots;

        }
    }
}
