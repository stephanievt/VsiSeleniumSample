using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class WorkOrderLogPage
    {
        private static WorkOrderLogPage instance;

        private WorkOrderLogPage()
        {

        }

        public static WorkOrderLogPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new WorkOrderLogPage();
                }

                return instance;
            }
        }

        public Table LogsDataGrid
        {
            get
            {
                By by = By.XPath("//table[contains(@aria-describedby,'mtcombologarea_combologdatagrid')]");
                return new Table(by);
            }
        }

        public Table ResourcesDataGrid
        {
            get
            {
                By by = By.XPath("//table[contains(@aria-describedby,'mtcombologarea_staffdatagrid')]");
                return new Table(by);
            }
        }
        
        public Table WorkOrderDetailsDataGrid
        {
            get
            {
                By by = By.XPath("//table[contains(@aria-describedby,'mtcombologarea_workorderdetailsdatagrid')]");
                return new Table(by);
            }
        }

        public Table WorkOrdersDataGrid
        {
            get
            {
                By by = By.XPath("//table[contains(@aria-describedby,'mtcombologarea_workorderdatagrid')]");
                return new Table(by);
            }
        }

        public Table HistoryDataGrid
        {
            get
            {
                By by = By.XPath("//table[contains(@aria-describedby,'mtcombologhistory_datagrid')]");
                return new Table(by);
            }
        }

        public void SetWorkOrderSourceCodeFilter(string workOrder_SourceCode)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologarea_workorderdatagrid') and contains(@name,'filter_mtworkorder_sourcecode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(workOrder_SourceCode, Textbox.KeyToPress.Enter);
        }

        public void SetResourcesStaffCodeFilter(string staffCode)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologarea_staffdatagrid') and contains(@name,'filter_sastaff_recordcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(staffCode, Textbox.KeyToPress.Enter);
        }

        public void SetResourceLogTime(string logTime)
        {
            By by = By.XPath("//input[@name='mtcombologarea_logtime']");
            Textbox txt = new Textbox(by);
            txt.SetText(logTime, Textbox.KeyToPress.Enter);
        }

        public void SetWorkOrderDetailAssetCode(string assetCode)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologarea_workorderdetails') and contains(@name,'filter_mtworkorderdetails_assetcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(assetCode, Textbox.KeyToPress.Enter);
        }
        
        public string LogEditGetStaffCodeInputText()
        {
            By by = By.XPath("//label[contains(@for,'staffcode')]/..//input[1]");
            Textbox txt = new Textbox(by);
            return txt.Value;
        }

        public string LogEditGetTaskCodeInputText()
        {
            By by = By.XPath("//label[contains(@for,'taskcode')]/..//input[1]");
            Textbox txt = new Textbox(by);
            return txt.Value;
        }

        public string LogEditGetQuantityInputText()
        {
            By by = By.XPath("//input[contains(@id,'mtcombologupdate_quantity')]");
            Textbox txt = new Textbox(by);
            return txt.Value;
        }
        
        public void LogEditSetQuantityInput(string logTime)
        {
            By by = By.XPath("//input[contains(@id,'mtcombologupdate_quantity')]");
            Textbox txt = new Textbox(by);
            txt.SetText(logTime, Textbox.KeyToPress.Enter);
        }

        public void HistorySetAssetCodeFilterBy(string filter)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologhistory_datagrid') and contains(@name,'filter_mtcombologhistory_assetcode')]//..//..//../");
            FilterType f = new FilterType(by);
            f.SelectOption(filter);
        }

        public void HistorySetStaffCodeFilterBy(string filter)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologhistory_datagrid') and contains(@name,'filter_mtcombologhistory_resourcecode')]//..//..//../");
            FilterType f = new FilterType(by);
            f.SelectOption(filter);
        }
        public void HistorySetQuantityFilterBy(string filter)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologhistory_datagrid') and contains(@name,'filter_mtcombologhistory_quantity')]//..//..//../");
            FilterType f = new FilterType(by);
            f.SelectOption(filter);
        }

        public void HistorySetTaskCodeFilterBy(string filter)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologhistory_datagrid') and contains(@name,'filter_mtcombologhistory_taskcode')]//..//..//../");
            FilterType f = new FilterType(by);
            f.SelectOption(filter);
        }

        public string LogEditGetWorkOrderNumberInputText()
        {
            By by = By.XPath("//label[contains(@for,'workordernumber')]/..//input[1]");
            Textbox txt = new Textbox(by);
            return txt.Value;
        }
        
        public void LogsSetStaffCodeFilter(string staffCode)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologarea_combologdatagrid') and contains(@name,'filter_mtcombolog_resourcecode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(staffCode, Textbox.KeyToPress.Enter);
        }

        public void LogsSetQuantityFilter(string logTime)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologarea_combologdatagrid') and contains(@name,'filter_mtcombolog_quantity')]");
            Textbox txt = new Textbox(by);
            txt.SetText(logTime, Textbox.KeyToPress.Enter);
        }

        public void LogsSetWorkOrderNumberFilter(string workOrder_Number)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologarea_combologdatagrid') and contains(@name,'filter_mtcombolog_workordernumber')]");
            Textbox txt = new Textbox(by);
            txt.SetText(workOrder_Number, Textbox.KeyToPress.Enter);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void LogsSetTaskCodeFilter(string taskCode)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologarea_combologdatagrid') and contains(@name,'filter_mtcombolog_taskcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(taskCode, Textbox.KeyToPress.Enter);
            
        }

        public void HistorySetAssetCodeFilter(string assetCode)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologhistory_datagrid') and contains(@name,'filter_mtcombologhistory_assetcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(assetCode, Textbox.KeyToPress.Enter);
        }

        public void HistorySetStaffCodeFilter(string staffCode)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologhistory_datagrid') and contains(@name,'filter_mtcombologhistory_resourcecode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(staffCode, Textbox.KeyToPress.Enter);
        }

        public void HistorySetQuantityFilter(string logTime)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologhistory_datagrid') and contains(@name,'filter_mtcombologhistory_quantity')]");
            Textbox txt = new Textbox(by);
            txt.SetText(logTime, Textbox.KeyToPress.Enter);
        }
        
        public void HistorySetTaskCodeFilter(string taskCode)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologhistory_datagrid') and contains(@name,'filter_mtcombologhistory_taskcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(taskCode, Textbox.KeyToPress.Enter);
        }


        public void LogsSetAssetCodeFilter(string assetCode)
        {
            By by = By.XPath("//input[contains(@name,'mtcombologarea_combologdatagrid') and contains(@name,'filter_mtcombolog_assetcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(assetCode, Textbox.KeyToPress.Enter);
        }

        public void HistoryButtonClick()
        {
            By by = By.XPath("//button[@title='History']");
            Element btn = new Element(by);
            btn.Click();
        }
        public void HistoryCloseButtonClick()
        {
            By by = By.XPath("//span[text()='Combo Log History']//..//button[@title='Close']");
            Element btn = new Element(by);
            btn.Click();
        }
        public void LogAllClick()
        {
            By by = By.XPath("//button[@title='Log All']");
            Element btn = new Element(by);
            btn.Click();
        }

        public void LogAllContinueClick()
        {
            By by = By.XPath("//button[@title='Continue']");
            Element btn = new Element(by);
            btn.Click();
        }

        public void DeleteClick()
        {
            By by = By.XPath("//button[@title='Delete']");
            Element btn = new Element(by);
            btn.Click();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }
        
        public void LogEditCancelButtonClick()
        {
            //By by = By.XPath("//button[@title='Cancel']");
            By by = By.XPath("//span[text()='Edit Log']//..//button[@title='Close']");
            Element btn = new Element(by);
            btn.Click();
        }

        public void LogEditSaveButtonClick()
        {
            By by = By.XPath("//button[contains(@id,'mtcombologupdate_buttonsave')]");
            Element btn = new Element(by);
            btn.Click();
        }

        public void ChangeButtonClick()
        {
            By by = By.XPath("//button[@title='Change']");
            Element btn = new Element(by);
            btn.Click();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }
    }
}
