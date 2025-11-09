using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class WorkOrderLogUIActions
    {
        private const string navigatorText = "Work Order Log";

        public void Navigate()
        {
            PageHome.Instance.Navigate(navigatorText);
        }

        public bool VerifyDatagrids()
        {
            return ((WorkOrderLogPage.Instance.ResourcesDataGrid.Exists && WorkOrderLogPage.Instance.ResourcesDataGrid.Visible) &&
                    (WorkOrderLogPage.Instance.WorkOrdersDataGrid.Exists && WorkOrderLogPage.Instance.WorkOrdersDataGrid.Visible) &&
                    (WorkOrderLogPage.Instance.WorkOrderDetailsDataGrid.Exists && WorkOrderLogPage.Instance.WorkOrderDetailsDataGrid.Visible) &&
                    (WorkOrderLogPage.Instance.LogsDataGrid.Exists && WorkOrderLogPage.Instance.LogsDataGrid.Visible));
        }

        public void SelectWorkOrder(string workOrder_SourceCode)
        {
            WorkOrderLogPage.Instance.SetWorkOrderSourceCodeFilter(workOrder_SourceCode);
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            WorkOrderLogPage.Instance.WorkOrdersDataGrid.SelectRow(1);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void SelectResource(string staffCode)
        {
            WorkOrderLogPage.Instance.SetResourcesStaffCodeFilter(staffCode);
            WorkOrderLogPage.Instance.ResourcesDataGrid.SelectRow(1);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void SetResourceLogTime(string logTime)
        {
            WorkOrderLogPage.Instance.SetResourceLogTime(logTime);
        }

        public void SelectWorkOrderDetail(string assetCode)
        {
            WorkOrderLogPage.Instance.SetWorkOrderDetailAssetCode(assetCode);
            WorkOrderLogPage.Instance.WorkOrderDetailsDataGrid.SelectRow(1);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void LogAll()
        {
            WorkOrderLogPage.Instance.LogAllClick();
            WorkOrderLogPage.Instance.LogAllContinueClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public bool ChangeLogAndCheckTheData(string assetCode, string staffCode, string taskCode, string logTime, string workOrder_Number)
        {
            WorkOrderLogPage.Instance.ChangeButtonClick();
            bool Correct = WorkOrderLogPage.Instance.LogEditGetStaffCodeInputText() == staffCode;
            Correct = Correct && WorkOrderLogPage.Instance.LogEditGetTaskCodeInputText() == taskCode;
            Correct = Correct && WorkOrderLogPage.Instance.LogEditGetQuantityInputText() == logTime;
            Correct = Correct && WorkOrderLogPage.Instance.LogEditGetWorkOrderNumberInputText() == workOrder_Number;
            return Correct;
        }

        public void EditLogSetQuantity(string logTime)
        {
            WorkOrderLogPage.Instance.LogEditSetQuantityInput(logTime);
            WorkOrderLogPage.Instance.LogEditSaveButtonClick();
        }

        public bool CheckLog(string assetCode, string staffCode, string taskCode, string logTime, string workOrder_Number)
        {
            WorkOrderLogPage.Instance.LogsSetAssetCodeFilter(assetCode);
            WorkOrderLogPage.Instance.LogsSetStaffCodeFilter(staffCode);
            WorkOrderLogPage.Instance.LogsSetTaskCodeFilter(taskCode);
            WorkOrderLogPage.Instance.LogsSetQuantityFilter(logTime);
            WorkOrderLogPage.Instance.LogsSetWorkOrderNumberFilter(workOrder_Number);
            return (WorkOrderLogPage.Instance.LogsDataGrid.RowCount == 1);
        }

        public bool CheckLogHistory(string assetCode, string staffCode, string taskCode, string logTime)
        {
            WorkOrderLogPage.Instance.HistoryButtonClick();
            WorkOrderLogPage.Instance.HistorySetAssetCodeFilter(assetCode);
            WorkOrderLogPage.Instance.HistorySetAssetCodeFilterBy("Equals");
            WorkOrderLogPage.Instance.HistorySetStaffCodeFilter(staffCode);
            WorkOrderLogPage.Instance.HistorySetStaffCodeFilterBy("Equals");
            WorkOrderLogPage.Instance.HistorySetTaskCodeFilter(taskCode);
            WorkOrderLogPage.Instance.HistorySetTaskCodeFilterBy("Equals");
            WorkOrderLogPage.Instance.HistorySetQuantityFilter(logTime);
            WorkOrderLogPage.Instance.HistorySetQuantityFilterBy("Equals");
            bool Correct = (WorkOrderLogPage.Instance.HistoryDataGrid.RowCount == 1);
            WorkOrderLogPage.Instance.HistoryCloseButtonClick();
            return Correct;
        }

        public void SelectLog(string assetCode, string staffCode, string taskCode, string logTime, string workOrder_Number)
        {
            WorkOrderLogPage.Instance.LogsSetAssetCodeFilter(assetCode);
            WorkOrderLogPage.Instance.LogsSetStaffCodeFilter(staffCode);
            WorkOrderLogPage.Instance.LogsSetTaskCodeFilter(taskCode);
            WorkOrderLogPage.Instance.LogsSetQuantityFilter(logTime);
            WorkOrderLogPage.Instance.LogsSetWorkOrderNumberFilter(workOrder_Number);
            WorkOrderLogPage.Instance.LogsDataGrid.SelectRow(1);
        }
    }
}
