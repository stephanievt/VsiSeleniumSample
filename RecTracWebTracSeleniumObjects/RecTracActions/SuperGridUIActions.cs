using System;
using System.Collections.Generic;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class SuperGridUIActions
    {
        private const string navigatorText = "SuperGrid Processing";

        public GlobalSalesPaymentPage.PayCodes PayCode { get; set; }

        public void Navigate()
        {
            PageHome.Instance.Navigate(navigatorText);
        }

        public void SelectHousehold(string valueToSearch, HouseholdInfo.LookupType lookupType)
        {
            GlobalSalesPageMain.Instance.SetLookupText(valueToSearch);
            GlobalSalesPageMain.Instance.SetLookupType(lookupType);
            GlobalSalesPageMain.Instance.SelectHousehold();
        }

        public void SelectProfile(string profile)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            SuperGridPage.Instance.SetProfile(profile);
        }

        public void Search(DateTime startDate, DateTime endDate, string lastName)
        {
            SuperGridPage.Instance.SearchClick();
            SuperGridPage.Instance.SearchPage_SetStartDate(startDate);
            SuperGridPage.Instance.SearchPage_SetEndDate(endDate);
            SuperGridPage.Instance.SearchPage_SetSearchInput(lastName);
            SuperGridPage.Instance.SearchPage_SearchClick();

        }

        public bool ViewInSuperGrid(string lastName, string rentalItem)
        {
            try
            {
                SuperGridPage.Instance.DataTable_Search.SelectRow(1);
                SuperGridPage.Instance.ViewInSuperGridClick();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void CompleteSale()
        {            
            SuperGridPage.Instance.PaymentButtonClick();

            if (PayCode != GlobalSalesPaymentPage.PayCodes.NotSelected)
            {
                GlobalSalesPaymentPage.Instance.SetPayCode(PayCode);
            }

            GlobalSalesPaymentPage.Instance.ClickProcessButton();

        }

        public void SetFeesForFirstItemInPurchaseGrid()
        {
            GlobalSalesFacilityPage.Instance.PurchaseGridTable.SelectRow(1);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesFacilityPage.Instance.PurchasePanelFeesContinueButtonClick();

        }

        public void AddWeeklyFacilityPatternItemToCart(string resource, string weekday, DateTime startDate, DateTime endDate)
        {            
            SuperGridPage.Instance.EventDetails_SetResource(resource);
            SuperGridPage.Instance.EventDetails_SetPatternOption("Weekly");
            SuperGridPage.Instance.EventDetails_SetPatternStartDate(startDate);
            SuperGridPage.Instance.EventDetails_SetPatternEndDate(endDate);
            if (weekday != "")
            {
                SuperGridPage.Instance.EventDetails_WeekdayButtonClick();
                SuperGridPage.Instance.EventDetails_SetWeekday(weekday);
                SuperGridPage.Instance.EventDetails_WeekdayButtonClick();
            }
            SuperGridPage.Instance.EventDetails_AddToCartButtonClick();
            if (GlobalSalesFacilityPage.Instance.PurchaseGridTable.Exists)
            {
                SetFeesForFirstItemInPurchaseGrid();
            }

        }

        public bool CloseErrorPanel()
        {
            if (SuperGridPage.Instance.ErrorReceived())
            {
                SuperGridPage.Instance.CloseErrorPanel();
                return true;
            }
            return false;
        }

        public bool SelectAndVerifyEachPatternOption()
        {
            bool correctData = true;

            SuperGridPage.Instance.EventDetails_SetPatternOption("Daily");
            //correctData &= SuperGridPage.Instance.EventDetails_GetEveryXDaysText() == "1";
            //the input for EveryXDay doesn't have text attribute
            
            SuperGridPage.Instance.EventDetails_SetPatternOption("Weekly");
            SuperGridPage.Instance.EventDetails_WeekdayButtonClick();
            correctData &=
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Sunday")    &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Monday")    &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Tuesday")  &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Wednesday") &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Thursday")  & 
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Friday")    &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Saturday");
            SuperGridPage.Instance.EventDetails_WeekdayButtonClick();

            SuperGridPage.Instance.EventDetails_SetPatternOption("Monthly");
            SuperGridPage.Instance.EventDetails_WeekdayButtonClick();
            correctData &=
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Sunday") &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Monday") &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Tuesday") &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Wednesday") &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Thursday") &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Friday") &
                SuperGridPage.Instance.EventDetails_WeekdayElementButtonExist("Saturday");
            SuperGridPage.Instance.EventDetails_WeekdayButtonClick();
            SuperGridPage.Instance.EventDetails_WeeksButtonClick();
            correctData &=
                SuperGridPage.Instance.EventDetails_WeeksElementButtonExists("Week 1") &
                SuperGridPage.Instance.EventDetails_WeeksElementButtonExists("Week 2") &
                SuperGridPage.Instance.EventDetails_WeeksElementButtonExists("Week 3") &
                SuperGridPage.Instance.EventDetails_WeeksElementButtonExists("Week 4") &
                SuperGridPage.Instance.EventDetails_WeeksElementButtonExists("Week 5");
            SuperGridPage.Instance.EventDetails_WeeksButtonClick();

            SuperGridPage.Instance.EventDetails_SetPatternOption("Random");
            SuperGridPage.Instance.EventDetails_RandomDatesButtonClick();
            correctData &= SuperGridPage.Instance.EventDetails_RandomDatesDatePickerExists();

            return correctData;
        }

        public void AddDailyFacilityPatternItemToCart(string resource, DateTime startDate, DateTime endDate, string startTime, string endTime)
        {
            SuperGridPage.Instance.EventDetails_SetResource(resource);
            SuperGridPage.Instance.EventDetails_SetPatternOption("Daily"); 
            SuperGridPage.Instance.EventDetails_SetPatternStartTime(startTime);
            
            SuperGridPage.Instance.EventDetails_SetPatternEndTime(endTime);
            SuperGridPage.Instance.EventDetails_SetPatternStartDate(startDate);
            SuperGridPage.Instance.EventDetails_SetPatternEndDate(endDate);
            SuperGridPage.Instance.EventDetails_AddToCartButtonClick();
            if (GlobalSalesFacilityPage.Instance.PurchaseGridTable.Exists)
            {
                SetFeesForFirstItemInPurchaseGrid();
            }
        }

        public void EmptyShoppingCart()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout * 2);
            SuperGridPage.Instance.EmptyCart();
        }

        public void AddPersonalTrainerEventToCartFromDetails(string resource, DateTime startDateTime, DateTime endDateTime)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            SuperGridPage.Instance.EventDetails_SetResource(resource);
            SuperGridPage.Instance.SetPersonalTrainerEventStartDate(startDateTime);
            SuperGridPage.Instance.SetPersonalTrainerEventEndDate(endDateTime);
            SuperGridPage.Instance.SetPersonalTrainerEventStartTime(startDateTime);   
            SuperGridPage.Instance.SetPersonalTrainerEventEndTime(endDateTime);
            SuperGridPage.Instance.EventDetails_AddToCartButtonClick();
        }

        public void AddMonthlyFacilityPatternItemToCart(string resource, string weekday, string weeks, DateTime startDate, DateTime endDate)
        {
            SuperGridPage.Instance.EventDetails_SetResource(resource);
            SuperGridPage.Instance.EventDetails_SetPatternOption("Monthly");
            if (weekday != "")
            {
                SuperGridPage.Instance.EventDetails_WeekdayButtonClick();
                SuperGridPage.Instance.EventDetails_SetWeekday(weekday);
                SuperGridPage.Instance.EventDetails_WeekdayButtonClick();
            }
            if (weeks != "")
            {
                SuperGridPage.Instance.EventDetails_WeeksButtonClick();
                SuperGridPage.Instance.EventDetails_SetWeeks(weeks);
                SuperGridPage.Instance.EventDetails_WeeksButtonClick();
            }
            SuperGridPage.Instance.EventDetails_SetPatternStartDate(startDate);
            SuperGridPage.Instance.EventDetails_SetPatternEndDate(endDate);
            SuperGridPage.Instance.EventDetails_AddToCartButtonClick();
            if (GlobalSalesFacilityPage.Instance.PurchaseGridTable.Exists)
            {
                SetFeesForFirstItemInPurchaseGrid();
            }

        }

        public void AddRandomFacilityPatternItemToCart(string resource, List<DateTime> randomDates)
        {
            SuperGridPage.Instance.EventDetails_SetResource(resource);
            SuperGridPage.Instance.EventDetails_SetPatternOption("Random"); 
            SuperGridPage.Instance.EventDetails_RandomDatesDatePickerSelect(randomDates);
           
            SuperGridPage.Instance.EventDetails_AddToCartButtonClick();
            if (GlobalSalesFacilityPage.Instance.PurchaseGridTable.Exists)
            {
                SetFeesForFirstItemInPurchaseGrid();
            }
        }

        public void AddFacilityToCart(string resource, DateTime startDateTime, DateTime endDateTime)
        {
            SuperGridPage.Instance.EventDetails_SetResource(resource);
            SuperGridPage.Instance.EventDetails_SetPatternOption("None");
            SuperGridPage.Instance.SetStartDate(startDateTime);
            SuperGridPage.Instance.SetStartTime(startDateTime);
            SuperGridPage.Instance.SetEndDate(endDateTime);
            SuperGridPage.Instance.SetEndTime(endDateTime);
            SuperGridPage.Instance.EventDetails_AddToCartButtonClick();
            PanelPurchase.Instance.ClickContinueButton();
        }

        
    }
}
