using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    /// <summary>  This class represents the MODULE page displayed when accessing Facility History from Household Inquiry.</summary>
    public class InquiryModuleHouseholdFacility
    {
        private static InquiryModuleHouseholdFacility instance;

        private InquiryModuleHouseholdFacility()
        {

        }

        public static InquiryModuleHouseholdFacility Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleHouseholdFacility();
                }

                return instance;
            }
        }
        
        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'frfacilityhhsadetailinquiry_datagrid')]"));

        public bool IsExists(FacilityInfo facility)
        {
            By byFacilityClassification = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode1')]");
            By byFacilityLocation = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode2')]");
            By byFacilityCode = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode3')]");

            // filter by classification, location, code
            Textbox txt = new Textbox(byFacilityClassification);
            txt.SetText(facility.FacilityClassification, Textbox.KeyToPress.Enter);
            txt = new Textbox(byFacilityLocation);
            txt.SetText(facility.FacilityLocation, Textbox.KeyToPress.Enter);
            txt = new Textbox(byFacilityCode);
            txt.SetText(facility.FacilityCode, Textbox.KeyToPress.Enter);
            Thread.Sleep(GenericConstantHelper.LongTimeout); // give the table time to build after applying filter
            if (DataTable.RowCount >= 1)
            {
                DataTable.SelectRow(1);
                return true;
            }

            return false;
        }
    }
}
