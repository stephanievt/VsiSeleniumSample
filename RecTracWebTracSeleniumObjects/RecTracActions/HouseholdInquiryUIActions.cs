using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class HouseholdInquiryUIActions
    {
        public void LoadLockerHistory()
        {
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickLockerHistory();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }
        public void LoadCourtHistory()
        {
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickCourtHistory();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }
        public void LoadTicketHistory()
        {
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickTicketHistory();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);

        }
        public void LoadPosServiceItemHistory()
        {
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickServiceItemHistory();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void LoadFacilityHistory()
        { 
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickFacilityHistoryMenu();
            Thread.Sleep(GenericConstantHelper.MediumTimeout); // make sure that before the next thing is performed, results have time to load
        }

        public void LoadActivityHistory()
        {
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickActivitiesHistory();
        }

        public void LoadRentalsHistory()
        {
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickRentalsHistoryMenu();
        }

        public void LoadInventoryHistory()
        {
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickInventoryHistory();
        }

        public void LoadTransactionHistory()
        {
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickTransactionHistoryMenu();

        }

        public void LoadTrainerHistory()
        {
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickTrainerHistoryMenu();
        }
        public void LoadPassHistory()
        {
            InquiryModuleHousehold.Instance.ClickTransactionHistory();
            InquiryModuleHousehold.Instance.ClickPassesHistoryMenu();
        }


        public bool IsExists(string value)
        {
            return InquiryModuleHousehold.Instance.IsExistsByAllCodes(value);
        }

        public void Navigate()
        {
            bool done = false;
            do
            {
                if (done)
                    break;
                try
                {
                    string navString = "Household Inquiry";
                    PageHome.Instance.Navigate(navString);
                    done = true;
                }
                catch (NoSuchElementException)
                {
                    // eat and retry
                }

            } while (true);

            
        }

        public void SelectHousehold(string valueToSearch, HouseholdInfo.LookupType lookupType)
        {
            By byHouseholdLookupResultsTable =
            By.XPath("//table[starts-with(@id, 'globalsaleslookup_hhdatagridby')]");
            GlobalSalesPageMain.Instance.SetLookupText(valueToSearch);
            GlobalSalesPageMain.Instance.SetLookupType(lookupType);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Table tableResults = new Table(byHouseholdLookupResultsTable);
            tableResults.SelectRow(1);
        }
    }
}
