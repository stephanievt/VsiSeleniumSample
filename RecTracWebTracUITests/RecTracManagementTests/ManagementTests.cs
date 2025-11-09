using System;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using Resulter;

namespace RecTracWebTracUITests.RecTracManagementTests
{
    [TestClass]
    public class ManagementTests
    {
        public TestContext TestContext { get; set; }
        public AssertionPoints assertsAll;
        int runId;

        TestConfig testConfig = TestConfigurator.GetConfig;

        private Session currentSession;
        
        

        [TestInitialize]
        public void aaaTestInit()
        {
            assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestMethod]
        public void InstallmentBillingTemplateSetupMonthlyNextBillingCycle()
        {
            int caseId = 2692;
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            try
            {
                InstallmentBillInfo installBillInfo = new InstallmentBillInfo();
                installBillInfo.Code = "InstallBillCode";
                installBillInfo.Description = "This Description";
                installBillInfo.BillFrequence = UpdatePanelInstallmentBillingTemplate.BillingFrequencey.MonthlyOnThisDay;
                installBillInfo.Day = 1;
                installBillInfo.PaymentOptionInstallmentBill = true;
                installBillInfo.DefaultPaymentOption = UpdatePanelInstallmentBillingTemplate.DefaultPayOption.InstallmentBill;

                // actions and pages
                InstallmentBillingTemplateUIActions actions = new InstallmentBillingTemplateUIActions();
                ModuleInstallmentBillingTemplate mod = new ModuleInstallmentBillingTemplate();


                currentSession.RecTracOpenStandard();
                actions.Navigate();
                actions.Add(installBillInfo);

                bool exists = mod.IsExists(installBillInfo.Code);
                AssertionPoint assert = new AssertionPoint();
                assert.Message = "Item exists after add";
                assert.Pass = exists;
                assertsAll.Add(assert);

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();

                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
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

        [TestMethod]

        public void DataGridOptionsClearFilterTest()
        {
            int totalSections = 2;
            int filteredSections = 1;
            int caseId = 1889;

            string folderForData = "ManagementTests\\DataGridOptionsTest";
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                ActivityInfo actInfo = new ActivityInfo();
                actInfo.ActivityCode = "DataGridOptionsTestActivity";
                ActivitySectionInfo activitySectionInfo = new ActivitySectionInfo(actInfo);
                activitySectionInfo.SectionCode = "SectionOne";

                dbs.RunLoadTestData(folderForData);

                currentSession.RecTracOpenStandard();
                ActivitySectionUIActions actSectAct = new ActivitySectionUIActions();
                actSectAct.Navigate();
                ModuleActivitySectionManagement activitySectionManagement = new ModuleActivitySectionManagement();
                // assert 2 (configured and default) sections are present before filter. Assertions build on each other
                AssertionPoint assertBeforeFilter = new AssertionPoint();
                assertBeforeFilter.Message = "Number of sections correct before filter.";
                assertBeforeFilter.Pass = activitySectionManagement.DataGrid.RowCount == totalSections;
                assertsAll.Add(assertBeforeFilter);

                // do filter
                activitySectionManagement.DoPrimaryFilter(activitySectionInfo.SectionCode);
                AssertionPoint assertAfterFilter = new AssertionPoint();
                assertAfterFilter.Message = "Number of sections correct after filter.";
                assertAfterFilter.Pass = activitySectionManagement.DataGrid.RowCount == filteredSections;


                new ModuleCommon().SelectDataGridOptions(ModuleCommon.DataGridOptions.ClearFilters);
                AssertionPoint assertAfterFilterClear = new AssertionPoint();
                assertAfterFilterClear.Message = "Number of sections correct before filter.";
                assertAfterFilterClear.Pass = activitySectionManagement.DataGrid.RowCount == totalSections;
                assertsAll.Add(assertAfterFilterClear);

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
                
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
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
        [TestMethod]

        // this one differs from the others enough to not bother with the crud clone model
        public void CymsSlotCrud()
        {
            int caseId = 1886;
            int totalSlotsChange = 5;

            ModuleSlotManagement modSlot = new ModuleSlotManagement();
            SlotUIActions slotAct = new SlotUIActions();
            UpdatePanelSlotManagement updtSlot = new UpdatePanelSlotManagement();

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);

            try
            {
                // since this test has no unique code, it may be interesting to run remove test data before the test.
                // I am making the assumption that the only data for this test is the added data here.
                dbs.RunRemoveTestData();
                currentSession.RecTracOpenStandard();

                slotAct.Navigate();

                AssertionPoint assertStartEmptyGrid = new AssertionPoint();
                assertStartEmptyGrid.Message = "No items exist in grid demonstrating later that add succeeded.";
                assertStartEmptyGrid.Pass = modSlot.DataGrid.RowCount == 0;
                assertsAll.Add(assertStartEmptyGrid);

                slotAct.AddDefaults();

                AssertionPoint assertItemAdded = new AssertionPoint();
                assertItemAdded.Message = "Item added successfully";
                assertItemAdded.Pass = modSlot.DataGrid.RowCount == 1;
                assertsAll.Add(assertItemAdded);

                //select item and change the total number
                new ModuleCommon().ChangeButtonClick();
                updtSlot.SetTotalSlots(totalSlotsChange);
                updtSlot.SaveButtonClick();
                AssertionPoint assertChange = new AssertionPoint();
                assertChange.Message = "Total slot change displayed in Data Grid";
                assertChange.Pass = modSlot.TotalSlotsNum == totalSlotsChange;
                assertsAll.Add(assertChange);


                new ModuleCommon().ClickMoreButton();
                new ModuleCommon().DeleteButtonClick();
                DialogInformation dlg = new DialogInformation();
                dlg.YesButtonClick();

                AssertionPoint assertDelete = new AssertionPoint();
                assertDelete.Message = "Delete successful.";
                assertDelete.Pass = modSlot.DataGrid.RowCount == 0;
                assertsAll.Add(assertDelete);

                currentSession.RecTracCloseStandard();

                dbs.RunRemoveTestData();

                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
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
        //TODO: Ensure the file is found in deployment or some manner other than hard coded like this.
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.CSV",
             "\\Dev\\seleniumtests\\RecTracWebTracUITests\\RecTracManagementTests\\CrudCloneDriver.csv", "CrudCloneDriver#csv", DataAccessMethod.Sequential), TestMethod]

        public void CrudCloneDDT()
        {
            string RunFlag = TestContext.DataRow["RunFlag"].ToString().ToUpper();
            string Item = TestContext.DataRow["Item"].ToString();
            string updatePanelName = TestContext.DataRow["UpdatePanel"].ToString();
            string moduleName = TestContext.DataRow["Module"].ToString();
            string actionsName = TestContext.DataRow["Actions"].ToString();
            int caseId = Convert.ToInt32(TestContext.DataRow["TestRailID"].ToString());

            AssertionPoint assertCurrentItem = new AssertionPoint();
            assertCurrentItem.Short = "Item started: " + Item;
            assertCurrentItem.Pass = true;
            assertsAll.Add(assertCurrentItem, false);

            if (RunFlag.Equals("N"))
            {
                TestContext.WriteLine("Run flag set to N");
                return;
            }

            try
            {
                DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
                dbs.RunRemoveTestData();
                currentSession.RecTracOpenStandard();



                // The way this works is to create each object from its name which requires
                // identifying the namespace and assembly for finding and creating it.
                // This is part of what allows all CrudClone items to be tested
                // with this single test.
                string pageNamespace = "RecTracWebTracSeleniumObjects.RecWebPOM.";
                string actionNamespace = "RecTracWebTracSeleniumObjects.RecTracActions."; 
                string assemblyName = "RecTracWebTracSeleniumObjects";
                Assembly a = Assembly.Load(assemblyName);
                Type type = a.GetType(pageNamespace + updatePanelName);

                IUpdatePanel updatePanel = (IUpdatePanel) Activator.CreateInstance(type ?? throw new InvalidOperationException());
                type = a.GetType(pageNamespace + moduleName);
                IModule module = (IModule) Activator.CreateInstance(type ?? throw new InvalidOperationException());
                type = a.GetType(actionNamespace + actionsName);
                IManagementActor actor = (IManagementActor) Activator.CreateInstance(type ?? throw new InvalidOperationException());

                CrudandCloneItem item = new CrudandCloneItem(Item, updatePanel, module, actor);
                item.Navigate();
                AssertionPoint assertNavComplete = new AssertionPoint();
                assertNavComplete.Message = "Navigation complete.";
                assertNavComplete.Pass = true;
                assertsAll.Add(assertNavComplete);
                item.Add();
                AssertionPoint assertAddComplete = new AssertionPoint();
                assertAddComplete.Message = "Add complete.";
                assertAddComplete.Pass = true;
                assertsAll.Add(assertAddComplete);
                item.Pass = item.CheckExists();
                AssertionPoint assertCheckExistsAfterAdd = new AssertionPoint();
                assertCheckExistsAfterAdd.Message = "Check after add successful. Item exists.";
                assertCheckExistsAfterAdd.Pass = item.Pass;
                assertsAll.Add(assertCheckExistsAfterAdd);
                item.Change();
                AssertionPoint assertChangeComplete = new AssertionPoint();
                assertChangeComplete.Message = "Change item complete.";
                assertChangeComplete.Pass = true;
                assertsAll.Add(assertChangeComplete);

                item.Pass = item.CheckChange();
                AssertionPoint assertCheckChange = new AssertionPoint();
                assertCheckChange.Message = "Item change successful. Changed values persists.";
                assertCheckChange.Pass = item.Pass;
                assertsAll.Add(assertCheckChange);

                if (item.IsClonable)
                {
                    item.Clone();
                    AssertionPoint assertCloneComplete = new AssertionPoint();
                    assertCloneComplete.Message = "Clone action complete.";
                    assertCloneComplete.Pass = true;
                    assertsAll.Add(assertCloneComplete);

                    item.Pass = item.CheckClone();
                    AssertionPoint assertCloneSucceed = new AssertionPoint();
                    assertCloneSucceed.Message = "Clone successful. New item present.";
                    assertCloneSucceed.Pass = item.Pass;
                    assertsAll.Add(assertCloneSucceed);

                    item.CleanupClone();
                }

                item.Delete();
                AssertionPoint assertItemDelete = new AssertionPoint();
                assertItemDelete.Message = "Delete completed.";
                assertItemDelete.Pass = true;
                assertsAll.Add(assertItemDelete);

                item.Pass = !item.CheckExists();
                AssertionPoint assertDeleteSucceed = new AssertionPoint();
                assertDeleteSucceed.Message = "Delete successful. Item not present.";
                assertDeleteSucceed.Pass = item.Pass;
                assertsAll.Add(assertDeleteSucceed);

                item.CloseActiveTab();
                currentSession.RecTracCloseStandard();
                
               
                RunResult result = new RunResult(runId, caseId, testConfig.IsDebug);
                result.Comment = assertCurrentItem.ToString();
                result.AddResultToCase();
                assertsAll.WriteRestultsContext();
                Assert.IsTrue(item.Pass);

                


            }
            catch (Exception e)
            {
                currentSession.RecTracCloseStandard();

                assertsAll.WriteRestultsContext();
                TestContext.WriteLine(Item);
                
                TestContext.WriteLine(e.Message);
                TestContext.WriteLine(e.StackTrace);
                Assert.Fail("Error in test.");

            }
        }
        
        
    }
}

