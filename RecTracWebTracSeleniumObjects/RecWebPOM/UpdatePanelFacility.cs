using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelFacility : UpdatePanelsCommonButtons, IUpdatePanel
    {

        private readonly By byFacilityCode = By.XPath("//input[@name='frfacility_facilitycode']");
        private readonly By byFacilityClass = By.XPath("//input[@name='frfacility_facilityclass']");
        private readonly By byFacilityLocation = By.XPath("//input[@name='frfacility_facilitylocation']");
        private readonly By byShortDescription = By.XPath("//input[starts-with(@id, 'frfacility_shortdescription')]");


        public bool Displayed {
            get
            {
                // if the fac code field is present..
                Textbox txt = new Textbox(byFacilityCode);
                return txt.Visible;
            }
        }

 
        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetShortDescription(string description)
        {
            Textbox txtShortDescription = new Textbox(byShortDescription);
            txtShortDescription.SetText(description);
        }


        public void SetFacilityCode(string value)
        {
            Textbox txt = new Textbox(byFacilityCode);
            txt.SetText(value);
        }

        /// <summary>  This method sets the facility class by entering <strong>the exact value</strong> into the text box. No selection from selectors is available with this method.</summary>
        /// <param name="value">The value.</param>
        public void SetFacilityClassByText(string value)
        {
            Textbox txt = new Textbox(byFacilityClass);
            txt.SetText(value);
        }

        public void SetFacilityLocationByText(string value)
        {
            Textbox txt = new Textbox(byFacilityLocation);
            txt.SetText(value);
        }

        public override void SaveButtonClick()
        {
            By bySaveButton = By.XPath("//button[@title='Save']");
            Button btn = new Button(bySaveButton);
            btn.Click();
        }

    }
}
