using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelLockerRoom : UpdatePanelsCommonButtons, IUpdatePanel
    {

        private readonly By byLockerRoomCode = By.XPath("//input[@name='lklockerroom_lockerroom']");
        private readonly By byShortDescription = By.XPath("//input[starts-with(@id, 'lklockerroom_shortdescription')]");

        public void SetLockerRoomCode(string value)
        {
            Textbox txt = new Textbox(byLockerRoomCode);
            txt.SetText(value);
        }

        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetShortDescription(string value)
        {
            Textbox txt = new Textbox(byShortDescription);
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
