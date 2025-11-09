using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelActivity : UpdatePanelsCommonButtons, IUpdatePanel
    {

        private readonly By byActivityCode = By.XPath("//input[starts-with(@id,'aractivity_activitycode')]");
        private readonly By byLongDescription = By.XPath("//input[starts-with(@id,'aractivity_longdescription')]");
        private readonly By byShortDescription = By.XPath("//input[starts-with(@id, 'aractivity_shortdescription')]");


        public void SetActivityCode(string code)
        {
            Textbox txt = new Textbox(byActivityCode);
            txt.SetText(code);

        }

        public void SetShortDescription(string description)
        {
            Textbox txtShortDescription = new Textbox(byShortDescription);
            txtShortDescription.SetText(description);
        }

        public void SetLongDescription(string description)
        {
            Textbox txtLongDescription = new Textbox(byLongDescription);
            txtLongDescription.SetText(description);

        }

        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }



    }
}
