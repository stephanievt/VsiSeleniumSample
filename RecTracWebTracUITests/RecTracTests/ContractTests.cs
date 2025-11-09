using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using RecTracAutoHelpers;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using Resulter;

namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class ContractTests
    {
        private Session currentSession;
        private DBSetup dbs;
        private int runId;
        private readonly TestConfig testConfig = TestConfigurator.GetConfig;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void TestInit()
        {
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;

        }

        [TestMethod]
        public void CancelContract()
        {
            int caseId = 1550;


            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);



            // instance data
            HouseholdInfo hsInfo = new HouseholdInfo();
            hsInfo.PrimaryLastName = "Else";
            hsInfo.PrimaryFirstName = "Someone";

            string contractCode = "ThisContract";
            string activityCode = "ThisActivity";
            string passCode = "ThisPass";


            FacilityInfo facility = new FacilityInfo();
            facility.FacilityCode = "ThisFacility";

            TransactHistoryInfo expectedActivityEnrolled = new TransactHistoryInfo();
            expectedActivityEnrolled.Description = "ZZDefault Activity Section (ThisActivity:ThisActivitySection)";
            expectedActivityEnrolled.TransactDate = DateTime.Today.ToString("MM/dd/yyyy");
            expectedActivityEnrolled.Fee = "$ 0.00";
            expectedActivityEnrolled.Name = "Else";

            TransactHistoryInfo expectedCancelledActivity = new TransactHistoryInfo();
            expectedCancelledActivity.Description = "ZZDefault Activity Section (ThisActivity:ThisActivitySection)";
            expectedCancelledActivity.Fee =  "$ 0.00";
            expectedCancelledActivity.Name = "Else";



            // Actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesActivityUIActions gsActivityActivityActions = new GlobalSalesActivityUIActions();
            GlobalSalesFacilityUIActions gsFacilityActions = new GlobalSalesFacilityUIActions();
            GlobalSalesContractsActions gsContracts = new GlobalSalesContractsActions();
            HouseholdInquiryUIActions hsInqAct = new HouseholdInquiryUIActions();

            try
            {
                dbs.RunLoadTestData("ContractTests\\AddContractFromCart");

                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SelectHousehold(hsInfo.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                
                gsContracts.SelectContract(contractCode);

                gsActivityActivityActions.AddItemToCart(activityCode);
                gsFacilityActions.AddFacilityToCart(facility);
                gsActions.AddPunchPassToCart(passCode);

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();

                gsActions.SelectHousehold(hsInfo.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                GlobalSalesPageMain.Instance.ContractsTabClick();
                gsContracts.SelectContract(contractCode);
                AssertionPoint assertElementsOne = new AssertionPoint();
                assertElementsOne.Message = "Contract count correct.";
                assertElementsOne.Pass = GlobalSalesContractsPage.Instance.DataTable.RowCount == 3;
                assertsAll.Add(assertElementsOne);

                GlobalSalesContractsPage.Instance.SelectItem(1);
                GlobalSalesContractsPage.Instance.SelectItem(2);

                gsContracts.CancelSelected();
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();
                gsActions.Navigate();
                gsActions.SelectHousehold(hsInfo.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                GlobalSalesPageMain.Instance.ContractsTabClick();
                gsContracts.SelectContract(contractCode);
                AssertionPoint assertElementsTwo = new AssertionPoint();
                assertElementsTwo.Message = "Contract count correct.";
                assertElementsTwo.Pass = GlobalSalesContractsPage.Instance.DataTable.RowCount == 1;
                assertsAll.Add(assertElementsTwo);

                GlobalSalesContractsPage.Instance.SelectItem(1);
                gsContracts.CancelSelected();
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                hsInqAct.Navigate();
                hsInqAct.SelectHousehold(hsInfo.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqAct.LoadTransactionHistory();
                TransactHistoriesInfo history = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();
                AssertionPoint assertActivityPresent = new AssertionPoint();
                assertActivityPresent.Message = "Enrolled activity present in history";
                assertActivityPresent.Pass = history.IsIn(expectedActivityEnrolled);
                assertsAll.Add(assertActivityPresent);
                AssertionPoint assertActivityCancelled = new AssertionPoint();
                assertActivityCancelled.Message = "Cancelled activity present in history";
                assertActivityCancelled.Pass = history.IsIn(expectedCancelledActivity);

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
                TestContext.WriteLine(assertsAll.ToString());
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                // mark test Retest for test exception
                string shot = BrowserWindow.GetInstance().ScreenShot();
                TestContext.AddResultFile(shot);
                assertsAll.IsBlockedByException = true;
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                TestContext.WriteLine(assertsAll.ToString());
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail(e.Message);

            }
            
        }

        [TestMethod]
        public void SetContractFromCart()
        {

            int caseId = 1531;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);



            // instance data
            HouseholdInfo hsInfo = new HouseholdInfo();
            hsInfo.PrimaryLastName = "Else";
            hsInfo.PrimaryFirstName = "Someone";

            string contractCode = "ThisContract";
            string activityCode = "ThisActivity";
            string passCode = "ThisPass";
            string serviceItemCode = "ThisServiceItem";
            string ticketItem = "ThisTicket";
            string rentalItem = "ThisRentalItem";

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityCode = "ThisFacility";

            

            // Actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesActivityUIActions gsActivityActivityActions = new GlobalSalesActivityUIActions();
            GlobalSalesFacilityUIActions gsFacilityActions = new GlobalSalesFacilityUIActions();
            GlobalSalesContractsActions gsContracts = new GlobalSalesContractsActions();

            try
            {
                dbs.RunLoadTestData("ContractTests\\AddContractFromCart");

                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SelectHousehold(hsInfo.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                gsContracts.SelectContract(contractCode);

                AssertionPoint assertHeaderCorrect = new AssertionPoint();
                assertHeaderCorrect.Message = "Left hand header text is correct for selected household.";
                assertHeaderCorrect.Pass =
                    GlobalSalesPageMain.Instance.LeftHandPageHeaderHousehold.Contains(hsInfo.PrimaryLastName);
                assertsAll.Add(assertHeaderCorrect);

                AssertionPoint assertContractHeaderPortion = new AssertionPoint();
                assertContractHeaderPortion.Message = "Contract Text correct in header.";
                assertContractHeaderPortion.Pass = GlobalSalesPageMain.Instance.RightHandPageHeaderContract ==
                                                   "Contract: " + contractCode;
                assertsAll.Add(assertContractHeaderPortion);


                gsActivityActivityActions.AddItemToCart(activityCode);
                gsFacilityActions.AddFacilityToCart(facility);
                gsActions.AddPunchPassToCart(passCode);
                gsActions.AddPosServiceItemToCart(serviceItemCode);
                gsActions.AddRentalItemToCart(rentalItem);
                gsActions.AddPosTicketItemToCart(ticketItem);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();

                // nav to contracts and assert
                gsActions.SelectHousehold(hsInfo.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                GlobalSalesPageMain.Instance.ContractsTabClick();
                gsContracts.SelectContract(contractCode);
                AssertionPoint assertSixElements = new AssertionPoint();
                assertSixElements.Message = "Contract count correct.";
                assertSixElements.Pass = GlobalSalesContractsPage.Instance.DataTable.RowCount == 6;
                assertsAll.Add(assertSixElements);
                // check that the desired mods are present
                string[] allModsOnPage = GlobalSalesContractsPage.Instance.ModuleCodes;
                bool allModsReflected = GeneralHelpers.StringInArray("AR", allModsOnPage) &&
                                        GeneralHelpers.StringInArray("FR", allModsOnPage) &&
                                        GeneralHelpers.StringInArray("PM", allModsOnPage) &&
                                        GeneralHelpers.StringInArray("PSS", allModsOnPage) &&
                                        GeneralHelpers.StringInArray("PST", allModsOnPage) &&
                                        GeneralHelpers.StringInArray("RN", allModsOnPage);
                AssertionPoint assertAllModsReflected = new AssertionPoint();
                assertAllModsReflected.Message = "All modules are present on page.";
                assertAllModsReflected.Pass = allModsReflected;
                assertsAll.Add(assertAllModsReflected);

                currentSession.RecTracCloseStandard();
                dbs.RunRestore("");

                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
            }

            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                dbs.RunRestore("");
                currentSession.CloseBrowser();
                TestContext.WriteLine(assertsAll.ToString());
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                // mark test Retest for test exception
                assertsAll.IsBlockedByException = true;
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                dbs.RunRestore("");
                currentSession.CloseBrowser();
                TestContext.WriteLine(assertsAll.ToString());
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail(e.Message);

            }
            
        }

    }
}
