using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using Resulter;


namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class WorkTests
    {
        public TestContext TestContext { get; set; }

        private Session currentSession;
        private int runId;

        readonly TestConfig testConfig = TestConfigurator.GetConfig;

        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        /// <summary>
        ///   <para>
        ///     <strong>Data</strong>:</para>
        ///   <para>Staff Management: New Staff</para><para>
        ///                      -> Record Code: Staff </para>
        ///   <para>Payroll Code Management: New Payroll Code</para><para>
        ///                      -> Payroll Code: DefaultPayroll </para>
        ///   <para>Task Category Management: New Task Category</para><para>
        ///                      -> Category Code: Software </para>
        ///   <para>Task Class Management: New Task Class</para><para>
        ///                      -> Task Class: Software </para>
        ///   <para>Task Code Management: New Task Code</para><para>
        ///                      -> Task Code: Project1 </para><para>
        ///                      -> Contract Settings: Contracted Price: $ 150.00 </para>                  
        ///   <para>Task Code Management: New Task Code</para><para>
        ///                      -> Task Code: Project2 </para><para>
        ///                      -> Contract Settings: Contracted Price: $ 100.00 </para>
        ///   <para>Asset Category Management: New Asset Category</para><para>
        ///                      -> Asset Type : Hardware </para><para>
        ///                      -> Asset Category Code : Hardware </para><para>
        ///                      -> Description: Laptop </para>
        ///   <para>Equipment Management: New Equipment</para><para>
        ///                      -> Equipment Code: Laptop </para><para>
        ///                      -> Category: Hardware</para><para>
        ///                      -> Linked Tasks Tab</para><para>
        ///                      --> TASK1: </para><para>
        ///                      ---> Task Code: Project1</para><para>
        ///                      ---> Estimated Time: 8.00</para><para>
        ///                      --> TASK2: </para><para>
        ///                      ---> Task Code: Project2</para><para>
        ///                      ---> Estimated Time: 4.00</para>
        ///    <para>Work Order:</para><para>
        ///                      -> Source Code: WorkOrderCode </para><para>
        ///                      -> Description: WorkOrder </para><para>
        ///                      -> Linked Tasks Tab</para><para>
        ///                      --> FIRST:</para><para>
        ///                      ---> Asset Type: Equipment</para><para>
        ///                      ---> Equipment Code: Laptop</para><para>
        ///                      ---> Task Code: Project1</para><para>
        ///                      --> SECOND:</para><para>
        ///                      ---> Asset Type: Equipment</para><para>
        ///                      ---> Equipment Code: Laptop</para><para>
        ///                      ---> Task Code: Project2</para>
        ///     <para>Work Order Log: Create two logs: </para><para>FIRST:</para><para> 
        ///             -> Work Orders Datagrid: Source Code:  WorkOrderCode
        ///             -> Resources Datagrid: Staff Code: Staff
        ///             -> Log Time: 4.00
        ///             -> Work Order Details Datagrid: Task Code: Project2</para>
        ///     <para>SECOND:</para><para> 
        ///             -> Work Orders Datagrid: Source Code:  WorkOrderCode
        ///             -> Resources Datagrid: Staff Code: Staff
        ///             -> Log Time: 4.00
        ///             -> Work Order Details Datagrid: Task Code: Project1</para>
        ///             
        /// <para></para>
        ///   <para>
        ///     <strong>Test:</strong>
        ///   </para>
        ///   <para>
        ///     Click on Work Order Inquiry and verify the Work Orders datagrid displays and fills with Work Order records.</para><para>
		///     -> Work Orders datagrid displays with Work Order records.</para><para>
        ///     Highlight a Work Order record and click Detail. Verify that the Work Order Update screen opens in inquiry mode and that you can cycle through the tabs using Next / Previous. Close the window using the Windows X widget and verify you are returned to the Work Order Inquiry screen.</para><para>
		///     -> Work Order Update window opens in inquiry mode and can cycle through the various tabs. Closing the window returns the user to the Work Order Inquiry datagrid.</para><para>
        ///     Highlight a Work Order record and click Logs. Verify that the Log Inquiry datagrid opens and displays every Combo Log record linked to that Work Order.</para><para>
	    ///     -> Log Inquiry datagrid displays all Combo Log records linked to the Work Order.</para><para>
        ///     In Log Inquiry datagrid click on Back button and verify you are returned to Work Order Inquiry datagrid.</para><para>
		///     -> Clicking Back returns the user to the Work Order Inquiry datagrid.</para><para></para>
        /// </summary>
        [TestMethod]

        public void WorkOrderInquiry6281245()
        {

            int caseId = 1633;

            string SourceCode = "WorkOrderCode";
            string TaskCode1 = "Project1";
            string TaskCode2 = "Project2";

            DBSetup dbs =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            string dataFolder = "WorkTests\\WorkOrderInquiry6281245";
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            try
            {
                dbs.RunLoadTestData(dataFolder);


                currentSession.RecTracOpenStandard();

                WorkOrderInquiryUIActions woiActions = new WorkOrderInquiryUIActions();
                woiActions.Navigate();
                woiActions.SelectWorkOrder(SourceCode);

                AssertionPoint assertEvent = new AssertionPoint();
                assertEvent.Short = "Work Orders datagrid displays Work Order records.";
                assertEvent.Pass = WorkOrderInquiryPage.Instance.DataTable.Visible;
                assertsAll.Add(assertEvent);

                WorkOrderInquiryPage.Instance.DetailButtonClick();
                woiActions.VerifyWorkOrderUpdateTabs();

                AssertionPoint assertEvent2 = new AssertionPoint();
                assertEvent2.Short =
                    "Work Order Update screen opens in inquiry mode and you can cycle through the tabs.";
                assertEvent2.Pass = WorkOrderInquiryPage.Instance.DataTable.Visible;
                assertsAll.Add(assertEvent2);

                WorkOrderInquiryPage.Instance.LogsButtonClick();
                woiActions.VerifyWorkOrderLogs(new[] {TaskCode1, TaskCode2});

                AssertionPoint assertEvent3 = new AssertionPoint();
                assertEvent3.Short =
                    "Log Inquiry datagrid opens and displays every Combo Log record linked to that Work Order";
                assertEvent3.Pass = WorkOrderInquiryPage.Instance.DataTable.Visible;
                assertsAll.Add(assertEvent3);

                currentSession.RecTracCloseStandard();
                assertsAll.WriteRestultsContext();
                dbs.RunRemoveTestData();

                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass, assertsAll.ToString());
                
            }

            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                // mark test Retest for test exception
                assertsAll.IsBlockedByException = true;
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail();

            }
            
        }

        /// <summary>
        ///   <para>
        ///     <strong>Data</strong>:</para>
        ///   <para>Unit Management: New Unit</para><para>
        ///                      -> Unit Code: Hours </para><para>
        ///                      -> Unit Name: Hours</para><para>
        ///                      -> Type: Time</para><para>
        ///                      -> Conversion To Seconds: 3,600.0000000</para>
        ///   <para>Staff Management: New Staff</para><para>
        ///                      -> Record Code: Staff </para>
        ///   <para>Payroll Code Management: New Payroll Code</para><para>
        ///                      -> Payroll Code: DefaultPayroll </para>                
        ///   <para>Task Code Management: New Task Code</para><para>
        ///                      -> Task Code: Project1 </para><para>
        ///                      -> Contract Settings: Contracted Price: $ 100.00 </para>
        ///   <para>Asset Category Management: New Asset Category</para><para>
        ///                      -> Asset Type : Hardware (Equipment?)</para><para>
        ///                      -> Asset Category Code : Hardware </para><para>
        ///                      -> Description: Laptop </para>
        ///   <para>Equipment Management: New Equipment</para><para>
        ///                      -> Equipment Code: Laptop </para><para>
        ///                      -> Category: Hardware</para><para>
        ///                      -> Linked Tasks Tab: New Task</para><para>
        ///                      ---> Task Code: Project1</para><para>
        ///                      ---> Estimated Time: 8.00</para>
        ///    <para>Work Order:</para><para>
        ///                      -> Source Code: WorkOrderCode </para><para>
        ///                      -> Description: WorkOrder </para><para>
        ///                      -> Linked Tasks Tab: New Task I don't see linked task in work order m</para><para>
        ///                      ---> Asset Type: Equipment</para><para>
        ///                      ---> Equipment Code: Laptop</para><para>
        ///                      ---> Task Code: Project1</para>        
        /// <para></para>
        ///   <para>
        ///     <strong>Test:</strong>
        ///   </para>
        ///   <para>
        ///     Go to Processing > Work Order Log.	</para><para>
        ///     -> Work Orders, Work Order Details, and Staff datagrids display the correct data, records, and everything is formatted correctly.</para><para>
        ///     Select a Work Order from the "Work Orders" datagrid.</para><para>
        ///     -> The Work Order Details datagrid (to the right of the Work Orders datagrid) only displays details records linked to the selected Work Order.If a Staff record is assigned to the Work Order then that record is highlighted and visible in the Staff datagrid.If multiple Staff records are assigned to the Work Order then the Staff datagrid is narrow down to display just those Staff records but nothing is selected by default.		</para><para>		
        ///     Select a Work Order, a Work Order Detail record, a Staff record, enter a Log Time and click Log All. </para><para>
        ///     -> Verify the Log record created is correct.Record created in the Logs datagrid has all of the correct information.</para><para>
        ///     Highlight a Log record and click Change Log. </para><para>
        ///     -> Verify that the record is correctly displayed in the Work Order, Work Order Detail, and Staff datagrids.Also verify that you can make a change, click Log All, and the Log record is correctly updated in the Logs datagrid.Correct records are highlighted and displayed in the Work Order, Work Order Detail, and Staff datagrids.The Log record is correctly updated with any changes made.		</para><para>		
        ///     Highlight a Log record and click History.</para><para>
        ///     -> Verify that the Combo Log History datagrid is displayed with all of the correct history records.	Combo Log History datagrid is displayed with all of the correct history records.	</para><para>			
        ///     Highlight a Log record and click Delete.</para><para>
        ///     -> Verify that the selected Log record is removed from the Logs datagrid.Selected Log record is removed from the Logs datagrid.</para><para></para>
        /// </summary>
        //[TestMethod]

        public void WorkOrderLog6281498()
        {
            int caseId = 1634;

            string WorkOrder_SourceCode = "WorkOrder";
            string WorkOrder_Number = "12";
            string StaffCode = "Laptop";
            string TaskCode = "Project1";
            string AssetCode = "Laptop";
            string LogTime = "8.00";
            string LogTimeChanged = "4";
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            string dataFolder = "WorkTests\\WorkOrderLog6281498";



            try
            {
                dbs.RunLoadTestData(dataFolder);



                currentSession.RecTracOpenStandard();

                WorkOrderLogUIActions wolActions = new WorkOrderLogUIActions();
                wolActions.Navigate();
                AssertionPoint assertEvent1 = new AssertionPoint();
                assertEvent1.Short =
                    "Work Orders, Work Order Details, Resources, and Logs datagrids display the correct data";
                assertEvent1.Pass = wolActions.VerifyDatagrids();
                assertsAll.Add(assertEvent1);

                wolActions.SelectWorkOrder(WorkOrder_SourceCode);
                wolActions.SelectResource(StaffCode);
                wolActions.SetResourceLogTime(LogTime);
                wolActions.SelectWorkOrderDetail(AssetCode);
                wolActions.LogAll();

                AssertionPoint assertEvent2 = new AssertionPoint();
                assertEvent2.Short = "The Log record is correctly updated with any changes made.";

                new ModuleCommon().CloseActiveTabEntire();
                wolActions.Navigate();
                wolActions.SelectWorkOrder(WorkOrder_SourceCode);
                wolActions.SelectLog(AssetCode, StaffCode, TaskCode, LogTime, WorkOrder_Number);
                bool CorrectData =
                    wolActions.ChangeLogAndCheckTheData(AssetCode, StaffCode, TaskCode, LogTime, WorkOrder_Number);
                wolActions.EditLogSetQuantity(LogTimeChanged);
                new ModuleCommon().CloseActiveTabEntire();
                wolActions.Navigate();
                wolActions.SelectWorkOrder(WorkOrder_SourceCode);
                CorrectData = CorrectData &&
                              wolActions.CheckLog(AssetCode, StaffCode, TaskCode, LogTimeChanged, WorkOrder_Number);

                assertEvent2.Pass = CorrectData;
                assertsAll.Add(assertEvent2);
                /* These lines will need to be uncommented when this bug is fixed.
                 * https://vermontsystems.atlassian.net/browse/PM-144879
                AssertionPoint assertEvent3 = new AssertionPoint();
                assertEvent3.Short = "Combo Log History datagrid is displayed with all of the correct history records.";
                WorkOrderLogPage.Instance.LogsDataGrid.SelectRow(1);
                assertEvent3.Pass = (wolActions.CheckLogHistory(AssetCode, StaffCode, TaskCode, LogTime) &&
                                     wolActions.CheckLogHistory(AssetCode, StaffCode, TaskCode, LogTimeChanged));
                assertsAll.Add(assertEvent3);
                */
                AssertionPoint assertEvent4 = new AssertionPoint();
                assertEvent4.Short = "Selected Log record is removed from the Logs datagrid.";
                WorkOrderLogPage.Instance.LogsDataGrid.SelectRow(1);
                WorkOrderLogPage.Instance.DeleteClick();
                new ModuleCommon().CloseActiveTabEntire();
                wolActions.Navigate();
                wolActions.SelectWorkOrder(WorkOrder_SourceCode);
                assertEvent4.Pass = (WorkOrderLogPage.Instance.LogsDataGrid.RowCount == 0);
                assertsAll.Add(assertEvent4);

                currentSession.RecTracCloseStandard();
                assertsAll.WriteRestultsContext();
                dbs.RunRemoveTestData();

                
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass, assertsAll.ToString());
            }

            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                // mark test Retest for test exception
                assertsAll.IsBlockedByException = true;
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail();

            }
            
        }
    }
}
