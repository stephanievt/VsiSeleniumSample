using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleCyms
    {
        public Table DataTable
        {
            get
            {
                By by = By.XPath("//table[starts-with(@id, 'frfacilitycymsinquiry_datagrid')]");
                return new Table(by);
            }
        }

        public void DoPrimaryFilter(string code)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            ModuleFacilityManagement fac = new ModuleFacilityManagement();
            fac.SetFacilityCodeFilter(code);
            if (DataTable.RowCount > 0)
            {
                DataTable.SelectRow(1);
            }

        }

        public bool IsExists(string code)
        {
            
            // The filter elements are the same as facility mgmt module. 
            DoPrimaryFilter(code);

            By byColumnsForSection = By.XPath("//td[@data-property='frfacility_facilitycode']/div");
            return DataTable.IsItemExists(byColumnsForSection, code);

        }

        public Button ReservationsButton
        {
            get
            {
                By by = By.XPath("//button[starts-with(@id, 'frfacilitycymsinquiry_buttonsadetail')]");
                Button btn = new Button(by);
                return btn;
            }
        }

        public Button AllReservationsButton
        {
            get
            {
                By by = By.XPath("//button[starts-with(@id, 'frfacilitycymsinquiry_buttonallsadetail')]");
                Button btn = new Button(by);
                return btn;
            }
        }

        public Button FacilityDetailsButton
        {
            get
            {
                By by = By.XPath("//button[starts-with(@id, 'frfacilitycymsinquiry_buttonview')]");
                Button btn = new Button(by);
                return btn;
            }
        }
    }
}
