using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class GlobalSalesUIActions
    {
        private const string navigatorText = "Global Sales";

        public string InventoryOnHand { get; set; }

        public int InventoryQuantity { get; set; }

        public void Navigate()
        {
            PageHome.Instance.Navigate(navigatorText);
        }


        public void SkipHouseholdSelect()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPageMain.Instance.SkipHouseholdSelect();
        }

        public string CrossReference { get; set; }

        public GlobalSalesPaymentPage.PayCodes PayCode { get; set; }

        public void SelectHousehold(string valueToSearch, HouseholdInfo.LookupType lookupType)
        {
            GlobalSalesPageMain.Instance.SetLookupText(valueToSearch);
            GlobalSalesPageMain.Instance.SetLookupType(lookupType);
            GlobalSalesPageMain.Instance.SelectHousehold();
        }

        public void ContinueOnQuestions()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            //If questions dialog present, click continue
            // The way the constructor works, if not present, element not found error occurs
            AddToCartQuestionsPanel questionDialog = new AddToCartQuestionsPanel();
            if (questionDialog.Visible)
            {
                questionDialog.ContinueClick();
            }
            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }
        
        
        public void AddFacilityToCart(FacilityInfo facility)
        {
            SelectFacility(facility);
            if(!String.IsNullOrEmpty(facility.StartTime))
            {
                GlobalSalesFacilityPage.Instance.SetStartTime(facility.StartTime);
            }

            if (!String.IsNullOrEmpty(facility.EndTime))
            {
                GlobalSalesFacilityPage.Instance.SetEndTime(facility.EndTime);
            }
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
            //If questions dialog present, click continue
            AddToCartQuestionsPanel questionDialog = new AddToCartQuestionsPanel();
            if (questionDialog.Exists)
            {
                questionDialog.ContinueClick();
            }
            
        }

        public void AddTripToCart(string tripCode)
        {
            GlobalSalesPageMain.Instance.SelectTrip(tripCode);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();

        }

        public void SelectFacility(FacilityInfo facility)
        {
            GlobalSalesPageMain.Instance.FacilityTabClick();
            GlobalSalesPageMain.Instance.SelectFacility(facility);
        }

        public void AddRentalItemToCart(string item)
        {
            GlobalSalesPageMain.Instance.RentalItemTabClick();
            GlobalSalesPageMain.Instance.SelectRentalItem(item);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
        }

        public void AddStandardPassToCart(string passCode)
        {
            GlobalSalesPageMain.Instance.StandardPassTabClick();
            GlobalSalesPageMain.Instance.SelectStandardPass(passCode);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
        }

        public void AddStandardPassToCart(string passCode, DateTime beginDate, DateTime expirationDate)
        {
            GlobalSalesPageMain.Instance.StandardPassTabClick();
            GlobalSalesPageMain.Instance.SelectStandardPass(passCode);
            GlobalSalesStandardPassPage.Instance.SetMemberBeginDate(beginDate);
            GlobalSalesStandardPassPage.Instance.SetExpirationDate(expirationDate);
                        GlobalSalesPageMain.Instance.AddToCartButtonClick();
        }

        public void AddPunchPassToCart(string passCode)
        {
            GlobalSalesPageMain.Instance.PunchPassTabClick();
            GlobalSalesPageMain.Instance.SelectPunchPass(passCode);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
        }


        public void CompleteSale()
        {
            if (!string.IsNullOrEmpty(CrossReference))
            {
                GlobalSalesSelectionMatrix.Instance.SetCrossReference(CrossReference);
                GlobalSalesSelectionMatrix.Instance.ContinueButtonClick();

            }
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPageMain.Instance.PaymentButtonClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (PayCode != GlobalSalesPaymentPage.PayCodes.NotSelected)
            {
                GlobalSalesPaymentPage.Instance.SetPayCode(PayCode);
            }

            GlobalSalesPaymentPage.Instance.ClickProcessButton();

        }

        public void CompleteRefundFromCart()
        {
            if (!string.IsNullOrEmpty(CrossReference))
            {
                GlobalSalesSelectionMatrix.Instance.SetCrossReference(CrossReference);
                GlobalSalesSelectionMatrix.Instance.ContinueButtonClick();

            }
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPageMain.Instance.PaymentButtonClick();
            if (PayCode != GlobalSalesPaymentPage.PayCodes.NotSelected)
            {
                GlobalSalesPaymentPage.Instance.SetPayCode(PayCode);
            }
            GlobalSalesPaymentPage.Instance.ClickProcessButton();

        }

        public void CompleteRefundFromPaymentPage()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (PayCode != GlobalSalesPaymentPage.PayCodes.NotSelected)
            {
                GlobalSalesPaymentPage.Instance.SetPayCode(PayCode);
            }
            GlobalSalesPaymentPage.Instance.ClickProcessButton();
        }



        public void CompleteSale(string memberFirstName, string memberLastName)
        {
            GlobalSalesSelectionMatrix.Instance.SelectAllForMember(memberFirstName, memberLastName);
            GlobalSalesSelectionMatrix.Instance.ContinueButtonClick();
            CompleteSale();
        }

        public void AddPosServiceItemToCart(string item)
        {
            GlobalSalesPageMain.Instance.PosServiceTabClick();
            GlobalSalesPosServicePage.Instance.SelectItem(item);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
        }

        public void AddPosTicketItemToCart(string item)
        {
            GlobalSalesPageMain.Instance.PosTicketTabClick();
            GlobalSalesPosTicketPage.Instance.SelectItem(item);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
        }

        public void AddPosInventoryItemToCart(string inventoryItem)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            GlobalSalesPageMain.Instance.PosInventoryTabClick();
            if (InventoryQuantity != 0)
            {
                GlobalSalesPageMain.Instance.SetInventoryQuantity(InventoryQuantity);
            }
            InventoryOnHand = GlobalSalesPageMain.Instance.GetInventoryQuantityOnHand(inventoryItem);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
        }


    }
}
