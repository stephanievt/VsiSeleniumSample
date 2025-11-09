using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class HistoryPurgePage
    {
        public enum CodeMatches
        {
            Matches,
            Equals,
            Begins,
            Ends

        }
        private string NavigationTitle = "History Purge";

        public void Navigate()
        {
            PageHome.Instance.Navigate(NavigationTitle);
        }

        public void SetStartDate(DateTime value)
        {
            By by = By.XPath("//input[@name='historypurge_purgestartdate']");
            DatePicker dt = new DatePicker(by);
            dt.SetDate(value);
        }

        public void SetEndDate(DateTime value)
        {
            By by = By.XPath("//input[@name='historypurge_purgeenddate']");
            DatePicker dt = new DatePicker(by);
            dt.SetDate(value);
        }

        public void SelectModule(Modules module)
        {
            SelectMulti sele = new SelectMulti("historypurge_purgemodules");

            switch (module)
            {

                case (Modules.RentalReservations):
                    sele.SelectItem("Rentals");
                    break;
                case (Modules.ActivityEnrollments):
                    sele.SelectItem("Activities");
                    break;
                case (Modules.Tickets):
                    sele.SelectItem("Tickets");
                    break;
                case (Modules.TeeTimes):
                    sele.SelectItem("Tee Times");
                    break;
                default:
                    throw new ApplicationException(
                        "Module not yet implemented in method for just in time framework development");
            }
        }
        public void SelectNoModules()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout * 2);
            SelectMulti modules = new SelectMulti("historypurge_purgemodules");
            modules.UnCheckAll();
        }

        public void PurgeHistoryButtonClick()
        {
            Button btn = new Button(By.XPath("//button[@title='Purge History']"));
            btn.Click();
        }

        public void SetPurgeEndDate(DateTime dateToPick)
        {
            By byPickerForDate = By.XPath("//input[@name='historypurge_purgeenddate']");
            DatePicker datePick = new DatePicker(byPickerForDate);
            datePick.SetDate(dateToPick);
        }

        public void VSIOverrideButtonClick()
        {
            By by = By.XPath("//button[@title='VSI Override']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void SetActivitySectionByTextBox(string sectionValue)
        {
            
            By by = By.XPath("//input[@name='historypurge_ar_equals']");
            Textbox txt = new Textbox(by);
            txt.SetText(sectionValue, Textbox.KeyToPress.Tab);
        }

        public void SetRentalItemCodeByTextBox(string rentalItemCode)
        {
            By by = By.XPath("//input[@name='historypurge_rn_equals']");
            Textbox txt = new Textbox(by);
            txt.SetText(rentalItemCode, Textbox.KeyToPress.Tab);
        }

        public void SetTicketItemCodeOption(CodeMatches match)
        {
            SelectAggregate sele = new SelectAggregate("historypurge_pst_equals_option");
            sele.SelectItem(match.ToString());
        }

        public void SetRentalItemCodeOption(CodeMatches match)
        {
            SelectAggregate sele = new SelectAggregate("historypurge_rn_equals_option");
            sele.SelectItem(match.ToString());

        }

        public void SetActivityWildcardOption(CodeMatches match)
        {
            SelectAggregate sele = new SelectAggregate("historypurge_ar_equals_option");
            sele.SelectItem(match.ToString());
        }

        public Textbox BeginTicketCodeTextBox
        {
            get
            {
                By by = By.XPath("//input[@name='historypurge_pst_begin']");
                Textbox txt = new Textbox(by);
                return txt;
            }
        }

        public Textbox EndTicketCodeTextBox
        {
            get
            {
                By by = By.XPath("//input[@name='historypurge_pst_end']");
                Textbox txt = new Textbox(by);
                return txt;
            }
        }

        public void SelectGolfCourse(string itemToSelect)
        {
            SelectMulti sele = new SelectMulti("historypurge_gr_golfcourse");
            sele.UnCheckAll();
            sele.SelectItem(itemToSelect);
        }
    }
}
