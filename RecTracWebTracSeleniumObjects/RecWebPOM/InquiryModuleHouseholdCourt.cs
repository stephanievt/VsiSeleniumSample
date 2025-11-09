using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleHouseholdCourt
    {
        private static InquiryModuleHouseholdCourt instance;

        private InquiryModuleHouseholdCourt()
        {

        }

        public static InquiryModuleHouseholdCourt Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleHouseholdCourt();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'crfacilityhhsadetailinquiry_datagrid')]"));

        public bool IsExists(FacilityInfo facility)
        {
            SetFacilityCodeFilter(facility.FacilityCode);

            if (DataTable.RowCount >= 1)
            {
                DataTable.SelectRow(1);
                return true;
            }

            return false;
        }

        public void SetFacilityCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode3')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }
    }
}
