using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelTrainerFacilityPurposeUpdate
    {
        private static UpdatePanelTrainerFacilityPurposeUpdate instance;

        private UpdatePanelTrainerFacilityPurposeUpdate()
        {

        }

        public static UpdatePanelTrainerFacilityPurposeUpdate Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new UpdatePanelTrainerFacilityPurposeUpdate();
                }

                return instance;
            }
        }

        public void SetFacilityByText(string facility)
        {
            By by = By.XPath("//input[@name='ptfacility_facilitycombokey']");
            Textbox txt = new Textbox(by);
            txt.SetText(facility, Textbox.KeyToPress.Tab);
        }

        public void SetPuroseCodeByText(string purpose)
        {
            By by = By.XPath("//input[@name='ptfacility_purposecode']");
            Textbox txt = new Textbox(by);
            txt.SetText(purpose, Textbox.KeyToPress.Tab);

        }

        public void SetTimeBlockByText(string block)
        {
            By by = By.XPath("//input[@name='ptfacility_webminpaymentoption']");
            Textbox txt = new Textbox(by);
            txt.SetText(block, Textbox.KeyToPress.Tab);
        }

        public void SetWaiverCodeByText(string waiverCode)
        {
            By by = By.XPath("//input[@name='ptfacility_waivercode']");
            Textbox txt = new Textbox(by);
            txt.SetText(waiverCode, Textbox.KeyToPress.Tab);
        }

        public void SaveButtonClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'ptfacilityupdate_buttonsave')]");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
