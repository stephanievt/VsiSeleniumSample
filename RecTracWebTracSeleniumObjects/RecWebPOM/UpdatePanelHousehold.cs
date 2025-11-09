using System.Collections.Generic;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelHousehold : UpdatePanelsCommonButtons, IUpdatePanel
    {
        private readonly List<Textbox> requiredTextboxes = new List<Textbox>();

        private static readonly By byFirstName = By.XPath("//input[starts-with(@id, 'sahousehold_firstname')]");
        private static readonly By byLastName = By.XPath("//input[starts-with(@id, 'sahousehold_lastname')]");
        private static readonly By byPrimaryEmail = By.XPath("//input[starts-with(@id, 'sahousehold_primaryemailaddress')]");
        private static readonly By byCity = By.XPath("//input[starts-with(@id, 'sahousehold_primarycity')]");
        private static readonly By byHousholdOptionsBtn = By.XPath("//button[starts-with(@id, 'sahouseholdupdate_buttongrouphhoptions')]");
        private static readonly By byWebDetailsBtn = By.XPath("//button[starts-with(@id, 'sahouseholdupdate_webdetails')]");
        private static readonly By byAddNewMemberButton = By.XPath("//button[@title='Add New Member']");
        // new member
        private static readonly By byNewMemberFirstName = By.XPath("//input[contains(@id, 'saperson_firstname_')]");
        private static readonly By byNewMemberLastName = By.XPath("//input[contains(@id, 'saperson_lastname_')]");
        // secondary guardian
        private static readonly By bySecondGuardianAddButton =
            By.XPath(
                "//button[starts-with(@id, 'sahouseholdupdate_secondaryaddnewmember')]");
        private static readonly By bySecondGuardianFirstName = By.XPath("//input[@name='sapersonsecondary_firstname']");
        private static readonly By bySeconGuardianLastName = By.XPath("//input[@name='sapersonsecondary_lastname']");


        public List<Textbox> Required => requiredTextboxes;

        public void SetChangeValue(string value)
        {
            SetCity(value);
        }

        public void SetPrimaryEmail(string value)
        {
            Textbox txt = new Textbox(byPrimaryEmail);
            txt.SetText(value);
        }
        public void SetCity(string value)
        {
            Textbox txt = new Textbox(byCity);
            txt.SetText(value);
        }

        public void SetRequiredValues(string value)
        {
            foreach (Textbox item in requiredTextboxes)
            {
                item.SetText(value);
            }
        }

        public void SetFirstName(string value)
        {
            Textbox txt = new Textbox(byFirstName);
            txt.SetText(value);
        }

        public void SetLastName(string value)
        {
            Textbox txt = new Textbox(byLastName);
            txt.SetText(value);

        }

        public void ClickNewMemberButton()
        {
            Button btn = new Button(byAddNewMemberButton);
            btn.ScrollIntoView();
            btn.Click();
        }

        public void SetLatestNewMemberFirstName(string value)
        {
            Textboxes elements = new Textboxes(byNewMemberFirstName);
            Textbox element = elements.GetLast();
            element.Highlight();
            string current = element.Text;
            if (current != value)
            {
                element.SetText(value);
            }

            element.Lowlight();
        }

        public void SetLatestNewMemberLastName(string value)
        {
            Textboxes elements = new Textboxes(byNewMemberLastName);
            Textbox currentElement = elements.GetLast();

            currentElement.Highlight();
            string current = currentElement.Text;
            if (value != current)
            {
                currentElement.SetText(value);
            }

            currentElement.Lowlight();
        }

        public void OpenWebDetails()
        {
            Button btnHouseholdOptions = new Button(byHousholdOptionsBtn);
            btnHouseholdOptions.Click();
            Button btnWebDetails = new Button(byWebDetailsBtn);
            btnWebDetails.Click();
        }

        public void ClickAddSecondaryGuardianButton()
        {
            Button btn = new Button(bySecondGuardianAddButton);
            btn.Click();
        }

        public void SetSecondaryGuardianFirstName(string nameValue)
        {
            Textbox txt = new Textbox(bySecondGuardianFirstName);
            txt.SetText(nameValue);
        }

        public void SetSecondaryGuardianLastName(string nameValue)
        {
            Textbox txt = new Textbox(bySeconGuardianLastName);
            txt.SetText(nameValue);
        }
    }
}
