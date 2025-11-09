using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleHouseholdTrainers
    {
        private static InquiryModuleHouseholdTrainers instance;

        private InquiryModuleHouseholdTrainers()
        {

        }

        public static InquiryModuleHouseholdTrainers Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleHouseholdTrainers();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'ptfacilityhhsadetailinquiry_datagrid')]"));

        public void SetTrainerCodeFilter(string value)
        {
            Textbox txt = new Textbox(By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode1')]"));
            txt.SetText(value, Textbox.KeyToPress.Enter);

        }
    }
}
