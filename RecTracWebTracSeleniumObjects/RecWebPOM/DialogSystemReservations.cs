using System.ComponentModel;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogSystemReservations : Dialog
    {
        private const string title = "System Reservations";

        public enum ProcessOption
        {
            [Description("Test Mode")]
            TestMode,
            [Description("Process")]
            Process,
            [Description("Process and Override Warnings")]
            ProcessAndOverrideWarnings
        }



        public void SetProcessOption(ProcessOption processOption)
        {
            string processOptionText = GeneralHelpers.GetEnumDescription(processOption);
            SelectAggregate sele = new SelectAggregate("systemreservations_processoption");
            sele.SelectItem(processOptionText);
        }

        public void SetStatusesToIncludeAll()
        {
            SelectMulti sele = new SelectMulti("systemreservations_arstatuses");
            sele.CheckAll();
        }

        public void ProcessButtonClick()
        {
            By by = By.XPath("//button[@title='Process']");
            Button btn = new Button(by);
            btn.Click();
        }

        public DialogSystemReservations() : base(title)
        {
        }
    }
}
