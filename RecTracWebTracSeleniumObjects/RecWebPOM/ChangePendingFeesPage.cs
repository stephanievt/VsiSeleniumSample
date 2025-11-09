using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ChangePendingFeesPage
    {
        public void SetProcessingDate(ChargePendingFeesActions.ProcessingDateOption processingDateOption)
        {
            // This is likely a very old screen. The "select" does not follow the standard pattern at all.
            By byButtonForExand = By.XPath("//button[starts-with(@class, 'ui-datetime-option')]");
            Element eleButtonForExand = new Element(byButtonForExand);
            eleButtonForExand.Click();

            string processingDateDesc = GeneralHelpers.GetEnumDescription(processingDateOption);
            // get UL and LI for the processingDateDesc
            By bySelectable = By.XPath("//a[text() = '" + processingDateDesc + "']");
            Element eleSelectable = new Element(bySelectable);
            eleSelectable.Click();
        }

        public void SetActualDate(DateTime dateToEnter)
        {
            By byPickerButton = By.XPath("//button[starts-with(@class, 'ui-datetime-option')]/following-sibling::input");

            Thread.Sleep(GenericConstantHelper.LongTimeout * 2);
            if (BrowserWindow.GetInstance().Browser == Browsers.Firefox)
            {
                Textbox ele = new Textbox(byPickerButton);
                ele.SetText(dateToEnter.ToString("MM/dd/yyyy"));
                By byButtonForExand = By.XPath("//button[starts-with(@class, 'ui-datetime-option')]");
                Element eleButtonForExand = new Element(byButtonForExand);
                eleButtonForExand.Click();
                eleButtonForExand.Click();
            }
            else
            {
                DatePicker dtPick = new DatePicker(byPickerButton);

                dtPick.SetDate(dateToEnter);
            }
        }

        public void ProcessClick()
        {
            By by = By.XPath("//button[@title='Process']");
            Button btn = new Button(by);
            btn.Click();

        }

        public void ContinueChargeClick()
        {
            DialogInformation dlg = new DialogInformation();
            dlg.ClickButtonByButtonTitle("Charge Pending Fees");

        }

}
}
