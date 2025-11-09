using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using System;
using System.Threading;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class InstallmentBillingTemplateUIActions : ManagementActor, IManagementActor
    {
        public bool IsClonable => true;

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dialog = new DialogDefaultRecordAdd();
            if (dialog.Displayed)
            {
                dialog.ContinueButtonClick();
            }

            UpdatePanelInstallmentBillingTemplate updatePanel = new UpdatePanelInstallmentBillingTemplate();
            updatePanel.SetCode(code);
            updatePanel.SetAudtoDebitPaymentOption();
            updatePanel.SetDefaultAutoPayOption();

            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Add(InstallmentBillInfo billInfoToAdd)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dialog = new DialogDefaultRecordAdd();
            if (dialog.Displayed)
            {
                dialog.ContinueButtonClick();
            }

            UpdatePanelInstallmentBillingTemplate updatePanel = new UpdatePanelInstallmentBillingTemplate();
            updatePanel.SetCode(billInfoToAdd.Code);
            if (!string.IsNullOrEmpty(billInfoToAdd.Description))
            {
                updatePanel.SetDescription(billInfoToAdd.Description);
            }

            updatePanel.SetBillingFrequency(billInfoToAdd.BillFrequence);
            updatePanel.SetDay(billInfoToAdd.Day);
            updatePanel.SetInstallmentBillPaymentOption();
            updatePanel.SetDefaultAutoPayOption(billInfoToAdd.DefaultPaymentOption);

            // there will be more values to be able to add later. Expand this method as needed.

            new UpdatePanelsCommonButtons().SaveButtonClick();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }

        public void Delete(string code)
        {
            bool exists = new ModuleInstallmentBillingTemplate().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new Exception("Cannot perform delete. Golf course to delete does not exist.");
            }

            Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleInstallmentBillingTemplate().IsExists(code);
        }

        public void Navigate()
        {
            PageHome.Instance.Navigate("Installment Billing Template Management");
        }
    }
}
