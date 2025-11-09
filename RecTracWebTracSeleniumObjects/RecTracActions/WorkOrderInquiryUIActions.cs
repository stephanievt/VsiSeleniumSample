using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class WorkOrderInquiryUIActions
    {
        private const string navigatorText = "Work Order Inquiry";

        public void Navigate()
        {
            PageHome.Instance.Navigate(navigatorText);
        }

        public void VerifyWorkOrderUpdateTabs()
        {
            WorkOrderInquiryPage.Instance.CoreTabClick();
            WorkOrderInquiryPage.Instance.DocumentsTabClick();
            WorkOrderInquiryPage.Instance.PhotosTabClick();
            WorkOrderInquiryPage.Instance.TasksTabClick();
            WorkOrderInquiryPage.Instance.ServiceRequestsTabClick();
            WorkOrderInquiryPage.Instance.CloseUpdatePanel();
        }

        public void VerifyWorkOrderLogs(string[] TaskCodes)
        {
            for (int i=0;i<TaskCodes.Length;i++)
            {
                WorkLogInquiryPage.Instance.SetTaskCodeFilter(TaskCodes[i]);
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
                WorkLogInquiryPage.Instance.DataTable.SelectRow(1);
            }
            WorkLogInquiryPage.Instance.BackButtonClick();
        }

        public void SelectWorkOrder(string SourceCode)
        {
            WorkOrderInquiryPage.Instance.SetSourceCodeFilter(SourceCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            WorkOrderInquiryPage.Instance.DataTable.SelectRow(1);
        }
    }
}
