using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using Resulter;


namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class HouseholdManagementTests
    {
        private Session currentSession;
        private int runId;

        TestConfig testConfig = TestConfigurator.GetConfig;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestMethod]
        public void InstallmentBillingUpdatedatagrid()
        {
            int caseId = 1892;
            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Person";
            double billAmount = 75.00;
            string billTotal = "$ 900.00";


            HouseholdUIActions hsActions = new HouseholdUIActions();
            ModuleHouseholdManagement modHousehold = new ModuleHouseholdManagement();

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
                dbs.RunLoadTestData("HouseholdTests\\InstallmentBillingUpdatedatagrid");


                currentSession.RecTracOpenStandard();

                hsActions.Navigate();
                hsActions.SelectHousehold(household.PrimaryLastName);

                modHousehold.InstallmentBillingUpdateClick();
                InstallmentBillsInfo bills = ModuleInstallmentBillingUpdate.Instance.GetInstallmentBillsFromPage();
                DateTime firstDate = bills[0].BillDate;
                // ReSharper disable once CompareOfFloatsByEqualityOperator
                bool amountPass = bills[0].BillAmount == billAmount;
                bool billDatePass = false;
                for (int i = 1; i < bills.Count - 1; i++)
                {
                    amountPass = bills[i].BillAmount == billAmount;
                    if (i == 1)
                    {

                        billDatePass = bills[i].BillDate > firstDate;
                    }
                    else
                    {
                        billDatePass = bills[i].BillDate > bills[i - 1].BillDate;
                    }
                    if (billDatePass == false)
                    {
                        break;
                    }

                }



                AssertionPoint assertDateSort = new AssertionPoint();
                assertDateSort.Message = "Grid sorted by date";
                assertDateSort.Pass = billDatePass;
                assertsAll.Add(assertDateSort);

                AssertionPoint assertAmount = new AssertionPoint();
                assertAmount.Message = "All amounts are correct";
                assertAmount.Pass = amountPass;
                assertsAll.Add(assertAmount);

                AssertionPoint assertTotal = new AssertionPoint();
                assertTotal.Message = "Total amount is correct";
                assertTotal.Pass = ModuleInstallmentBillingUpdate.Instance.BillAmountTotal == billTotal;
                assertsAll.Add(assertTotal);


                currentSession.RecTracCloseStandard();
                assertsAll.WriteRestultsContext();

                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
                dbs.RunRemoveTestData();

            }
            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                // mark test Retest for test exception
                assertsAll.IsBlockedByException = true;
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail();

            }
        }
        /// <summary>
        /// Defines the test method HouseholdMergeWithSpecialCharacters. https://vermontsystems.atlassian.net/browse/RT31-14618514824
        /// </summary>
        /// <exception cref="ApplicationException">An intermittent error in RecTrac is NOT ADDING household, so it does not appear in grid.
        /// This error is handled (kinda) in code though the workaround was found. I turned off duplicate checking of all types in
        /// household profile per suggestion from Dave Ball.</exception>
        [TestMethod]
        [TestCategory("TestRailEnabled"), TestCategory("Versions08")]
        public void HouseholdMergeWithSpecialCharacters()
        {
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            dbs.RunRemoveTestData();

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            int caseId = 1552;
            char[] charsToTest = new[] {'"', '%', '\'', ';', '<', '`'};
            string householdMergeNav = "Household Transfer/Merge";
            try
            {
                currentSession.RecTracOpenStandard();
                for (int i = 0; i < charsToTest.Length; i++)
                {
                    

                    AssertionPoint assertCharacterToTest = new AssertionPoint();
                    assertCharacterToTest.Message = "Character under test is " + charsToTest[i];
                    assertCharacterToTest.Pass = true;
                    assertsAll.Add(assertCharacterToTest);

                    HouseholdInfo household = new HouseholdInfo();
                    household.PrimaryFirstName = "Jane";
                    household.PrimaryLastName = "LastPartOne " + charsToTest[i] + " LastPartTwo";


                    // ADd household with character
                    HouseholdUIActions hsActions = new HouseholdUIActions();
                    hsActions.Navigate();
                    hsActions.Add(household);
                    // Get Household Num
                    ModuleHouseholdManagement houseMod = new ModuleHouseholdManagement();
                    int householdNum = houseMod.GetHouseholdNum(household.PrimaryLastName, household.PrimaryFirstName);
                    if (householdNum == -1)
                    {
                        throw new ApplicationException(
                            "An intermittent error in RecTrac is NOT ADDING household, so it does not appear in grid.");
                    }
                    new ModuleCommon().CloseActiveTabEntire();

                    PageHome.Instance.Navigate(householdMergeNav);

                    HouseholdTransferMergePages mergePage = new HouseholdTransferMergePages();
                    mergePage.SetFromHouseholdNum(householdNum.ToString());
                    mergePage.SetToHouseholdNum(householdNum.ToString());
                    mergePage.BeginTransferMergeButtonClick();

                    Table fromDataGrid = mergePage.HouseholdFromDataGrid;
                    AssertionPoint assertFromTableVisible = new AssertionPoint();
                    assertFromTableVisible.Message = "Table in FROM pane is visible.";
                    assertFromTableVisible.Pass = fromDataGrid.Visible;
                    assertsAll.Add(assertFromTableVisible);

                    AssertionPoint assertLastName = new AssertionPoint();
                    assertLastName.Message = "Household last name matches expected result.";
                    assertLastName.Pass = mergePage.LastNameFirstRow.Equals(household.PrimaryLastName);
                    assertsAll.Add(assertLastName);

                    new ModuleCommon().CloseActiveTabEntire();
                    

                }

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
                
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
            }

            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                // mark test Retest for test exception
                assertsAll.IsBlockedByException = true;
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail();

            }
            

        }
    }
}
