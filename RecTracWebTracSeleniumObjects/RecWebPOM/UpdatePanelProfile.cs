using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelProfile : UpdatePanelsCommonButtons, IUpdatePanel
    {
        private static readonly By byDescription = By.XPath("//input[@name='saprofile_description']");
        private static readonly By byProfileCode = By.XPath("//input[@name='saprofile_recordcode']");

        public void SetChangeValue(string value)
        {
            SetDescription(value);
        }

        public void SetDescription(string value)
        {
            Textbox txt = new Textbox(byDescription);
            txt.SetText(value);
        }

        public void SetCode(string value)
        {
            Textbox txt = new Textbox(byProfileCode);
            txt.SetText(value);
        }

        public void SelectProfileType(string profileType)
        {
            string selectTagName = "saprofile_recordtype";
            SelectAggregate sele = new SelectAggregate(selectTagName);
            sele.SelectItem(profileType);
        }

        /// <summary>  For whatever reason, this button is called CREATE not save.</summary>
        public void CreateButtonClick()
        {
            By byCreateButton = By.XPath("//button[@title='Create']");
            Button btn = new Button(byCreateButton);
            btn.Click();
        }

        public override void SaveButtonClick()
        {
            By bySaveButton =
                By.XPath(
                    "//button[starts-with(@id, 'saprofile') and @title='Save']");
            Button btn = new Button(bySaveButton);
            btn.Click();
        }

    }
}
