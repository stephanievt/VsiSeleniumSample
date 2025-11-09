using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class GlobalSalesPurchaseHistoryUIActions
    {
        /// <summary>
        /// Cancels the activity item to cart.
        /// Select purchase history tab.
        /// Set description filter for desired item.
        /// Select row 1 which should be the desired based on filter.
        /// Click Cancel Button then Cancel Menu. 
        /// </summary>
        /// <param name="description">The description of the item for entry into primary filter.</param>
        public void CancelActivityItemToCart(string description)
        {
            GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPurchaseHistoryPage.Instance.SetDescriptionFilter(description);
            GlobalSalesPurchaseHistoryPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPurchaseHistoryPage.Instance.CancelButtonClick();
            GlobalSalesPurchaseHistoryPage.Instance.CancelMenuClick();
        }

        public void ChangeTransferActivityItem(string description, string activityToChangeTo)
        {
            GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPurchaseHistoryPage.Instance.SetDescriptionFilter(description);
            GlobalSalesPurchaseHistoryPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPurchaseHistoryPage.Instance.ChangeButtonClick();
            GlobalSalesPurchaseHistoryPage.Instance.ChangeTransferMenuClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPurchaseHistoryPage.Instance.SetActitivityChangeToInDialog(activityToChangeTo);
            GlobalSalesPurchaseHistoryPage.Instance.ContinueClickInDialog();
            Thread.Sleep(GenericConstantHelper.LongTimeout * 2);
            GlobalSalesPurchaseHistoryPage.Instance.ContinueClickInDialog();

        }

        // This gets the item to the cart but does not complete the sale so that cart can be checked in test.

        public void CancelTripBookingIntoCart(string descriptionStartsWith)
        {
            GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPurchaseHistoryPage.Instance.SetDescriptionFilter(descriptionStartsWith);
            GlobalSalesPurchaseHistoryPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPurchaseHistoryPage.Instance.CancelButtonClick();
            GlobalSalesPurchaseHistoryPage.Instance.CancelMenuClick();
        }

        public void ChangeTransferFacilityItem(string facilityDescription, FacilityInfo facilityToTransferTo)
        {
            GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPurchaseHistoryPage.Instance.SetDescriptionFilter(facilityDescription);
            GlobalSalesPurchaseHistoryPage.Instance.SelectiItemToChangeInGrid(facilityDescription);
            GlobalSalesPurchaseHistoryPage.Instance.ChangeButtonClick();
            GlobalSalesPurchaseHistoryPage.Instance.ChangeTransferMenuClick();
            // Dialog for selecing facility info, get the picklist button for displaying facility management screen.
            //// Dialog for selecing facility info, get the picklist button for displaying facility management screen.
            Dialog dlg = new Dialog(facilityDescription);
            PickListElement pick = new PickListElement(dlg.DialogElement, "globalsaleschange_frcombokey");
            pick.SelectionButtonClick();

            bool found = new ModuleFacilityManagement().IsExists(facilityToTransferTo);
            if (!found)
            {
                throw new ApplicationException("Facility item to to transfer to not found.");
            }
            Button btnSelect = new Button(By.XPath("//button[@title='Select']"));
            btnSelect.Click();

            dlg.ContinueButtonClick();
            dlg.ContinueButtonClick(); // questions dialog
        }

        public void SeelectItemByDescription(string description)
        {
            GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPurchaseHistoryPage.Instance.SetDescriptionFilter(description);
            GlobalSalesPurchaseHistoryPage.Instance.SelectiItemToChangeInGrid(description);
        }

        public void DepositRefundInitiate(string itemDescriptionStart)
        {
            GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
            GlobalSalesPurchaseHistoryPage.Instance.SelectiItemToChangeInGrid(itemDescriptionStart);
            GlobalSalesPurchaseHistoryPage.Instance.UpdateFeesButtonClick();
            GlobalSalesPurchaseHistoryPage.Instance.DepositRefundMenuClick();
        }

        public void UpdateFees()
        {
            GlobalSalesPurchaseHistoryPage.Instance.UpdateFeesButtonClick();
            GlobalSalesPurchaseHistoryPage.Instance.UpdateFeesMenuClick();
        }
        public void CancelPass(string item)
        {
            GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPurchaseHistoryPage.Instance.SetFileLink1Filter(item);
            GlobalSalesPurchaseHistoryPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPurchaseHistoryPage.Instance.CancelButtonClick();
            GlobalSalesPurchaseHistoryPage.Instance.CancelMenuClick();
        }

        public void RenewPass(string item)
        {
            GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPurchaseHistoryPage.Instance.SetFileLink1Filter(item);
            GlobalSalesPurchaseHistoryPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPurchaseHistoryPage.Instance.ProcessButtonClick();
            GlobalSalesPurchaseHistoryPage.Instance.RenewalMenuCLick();
            Dialog dlg = new Dialog("ZZDefault Pass Code"); // Dialogs are pesky
            dlg.ContinueButtonClick();

        }

        public void ProcessEnrollFromWaitlist(string item)
        {
            GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesPurchaseHistoryPage.Instance.SetDescriptionFilter(item);
            GlobalSalesPurchaseHistoryPage.Instance.SetStatusFilter("WaitList");
            GlobalSalesPurchaseHistoryPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPurchaseHistoryPage.Instance.ProcessButtonClick();
            GlobalSalesPurchaseHistoryPage.Instance.EnrollFromWaitlistMenuClick();

        }

        public bool ExistItemInGrid_BeginDateFilter(DateTime d)
        {
            GlobalSalesPurchaseHistoryPage.Instance.SetBeginDateFilterBy("On");
            GlobalSalesPurchaseHistoryPage.Instance.SetBeginDateValue(d);
            return GlobalSalesPurchaseHistoryPage.Instance.DataTable.RowCount == 1;
        }

        public bool ExistItemInGrid_FileLinkCode1Filter(string text)
        {
            GlobalSalesPurchaseHistoryPage.Instance.SetFileLink1Filter(text);
            return GlobalSalesPurchaseHistoryPage.Instance.DataTable.RowCount == 1;
        }
        public bool ExistItemInGrid_StatusFilter(string text)
        {
            GlobalSalesPurchaseHistoryPage.Instance.SetStatusFilter(text);
            return GlobalSalesPurchaseHistoryPage.Instance.DataTable.RowCount == 1;
        }
    }
}
