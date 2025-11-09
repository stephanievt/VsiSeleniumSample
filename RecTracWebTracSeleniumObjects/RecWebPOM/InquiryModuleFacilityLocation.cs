using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleFacilityLocation
    {
        private InquiryModuleFacilityLocation() { }

        private static InquiryModuleFacilityLocation instance;

        public static InquiryModuleFacilityLocation Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleFacilityLocation();
                }

                return instance;
            }
        }

        public Table DataTable
        {
            get
            {
                By by = By.XPath("//table[starts-with(@id, 'frlocationinquiry_datagrid')]/tbody");
                return new Table(by);
            }
        }

        public void SetFacCodeFilter(string facCode)
        {
            By by = By.XPath("//input[contains(@name,'filter_frlocation_facilitylocation')]");
            Textbox txt = new Textbox(by);
            txt.SetText(facCode, Textbox.KeyToPress.Enter);
        }

        public void SelectLocationByFacCode(string facCode)
        {
            SetFacCodeFilter(facCode);
            DataTable.SelectRow(0);

        }

        public void DetailButtonClick()
        {
            By by = By.XPath("//button[@title='Detail']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ReservationButtonClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'frlocationinquiry_buttonreservation')]");
            Button btn = new Button(by);
            btn.Click();
        }


    }
}
