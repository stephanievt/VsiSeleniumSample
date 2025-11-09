using System.Collections.ObjectModel;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdateProfileKiosk
    {
        public void SetSessionTimeoutSeconds(int value)
        {
            By bySessionTimeout = By.XPath("//input[@name='saprofiledetails_kiosksessiontimeout']");
            Textbox txt = new Textbox(bySessionTimeout);
            txt.SetText(value.ToString(), Textbox.MaskType.Numeric);
        }

        public void ClickVisitCheckinTab()
        {
            //Visit Check-In
            By aVisitCheckin = By.LinkText("Visit Check-In");
            Element ele = new Element(aVisitCheckin);
            ele.Click();
        }

        public void ClickUseHouseholdCheckInOption()
        {
            By by = By.XPath("//input[@name='saprofiledetails_kioskusehouseholdcheckin']/.."); //parent button
            Button btn = new Button(by);
            btn.Click();

        }

        public void SetValidPassByTextbox(string value)
        {
            By by = By.XPath("//input[@name='saprofiledetails_kioskvalidpasslist']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }


        public void SetKioskAllFeatures()
        {

            // click the select to drop the box
            string wip = "//select[@name='saprofiledetails_kioskfeatures']/following-sibling::button";
            By byButton = By.XPath(wip);
            Button btn = new Button(byButton);
            btn.Click();

            By byCheckboxes = By.XPath("//input[starts-with(@id, 'ui-multiselect-saprofiledetails_kioskfeatures')]");
            ReadOnlyCollection<IWebElement> inputs = BrowserWindow.GetInstance().Driver.FindElements(byCheckboxes);
            foreach (var input in inputs)
            {
                input.Click();
            }
        }

        public void SetEnableManualEntry(bool value)
        {
            ClickVisitCheckinTab();
            // finder is for the BUTTON parent of the INPUT 
            By byManualEntry = By.XPath("//input[contains(@id, 'saprofiledetails_kioskallowmanualentry')]/..");
            Checkbox chk = new Checkbox(byManualEntry);
            chk.SetValue(value);
        }

    }
}
