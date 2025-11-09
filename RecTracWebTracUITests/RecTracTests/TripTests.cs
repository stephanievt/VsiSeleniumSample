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
    public class TripTests
    {
        readonly TestConfig testConfig = TestConfigurator.GetConfig;
        private DBSetup dbs;
        private int runId;
        private Session currentSession;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void TestInit()
        {
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestMethod]

        public void TripBookingOverrideWaitlist()
        {
            int caseId = 2276;
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Household";
            household.PrimaryLastName = "Four";

            string tripCode = "TripTest";
            string waitListMessage = "Do you want to override the Max ENROLLMENT Count";

            // actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();

            try
            {
                dbs.RunLoadTestData("TripTests\\TripBookingWaitlist");

                currentSession.RecTracOpenStandard();

                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.AddTripToCart(tripCode);

                DialogGlobaleSalesWaitlist dlgWait = new DialogGlobaleSalesWaitlist();


                AssertionPoint assertWaitListDlg = new AssertionPoint();
                assertWaitListDlg.Message = "Waitlist dialog displayed.";
                assertWaitListDlg.Pass = dlgWait.Displayed;
                assertsAll.Add(assertWaitListDlg);

                AssertionPoint assertMessageText = new AssertionPoint();
                assertMessageText.Message = "Dialog displays waitlist message.";
                assertMessageText.Pass = dlgWait.MessageText.StartsWith(waitListMessage);
                assertsAll.Add(assertMessageText);

                dlgWait.YesButtonClick();

                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                // on trip inquiry ensure max count and enroll are equal
                PageHome.Instance.Navigate("Trip Inquiry");
                InquiryModuleTrip.Instance.SetTripCodeFilter(tripCode);
                AssertionPoint assertMaxEnrollEqual = new AssertionPoint();
                assertMaxEnrollEqual.Message = "Enroll count is max count plus 1.";
                assertMaxEnrollEqual.Pass =
                    InquiryModuleTrip.Instance.FirstEnrollCount == InquiryModuleTrip.Instance.FirstMaxCount + 1;
                assertsAll.Add(assertMaxEnrollEqual);
                dbs.RunRemoveTestData();
                currentSession.RecTracCloseStandard();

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
                Assert.Fail(e.Message);

            }
            
        }

        [TestMethod]

        public void TripBookingToMaxEnrollment()
        {
            //Launch Global Sales, pick a HH, and book a trip. Give it a headcount that would put you at, but not over, the max headcount for the trip. Finish the transaction.
            //"	"Should finish without any issues.The Enrolled and Max Count for that trip should now be the same.
            int caseId = 2275;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Somebody";
            household.PrimaryLastName = "Mc'Donald";

            string tripCode = "TripTest";

            try
            {

                // actions
                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();

                dbs.RunLoadTestData("TripTests\\TripBookingToMaxEnrollment");


                //navigate GS and select trip
                currentSession.RecTracOpenStandard();


                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.AddTripToCart(tripCode);
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                // on trip inquiry ensure max count and enroll are equal
                PageHome.Instance.Navigate("Trip Inquiry");
                InquiryModuleTrip.Instance.SetTripCodeFilter(tripCode);
                AssertionPoint assertMaxEnrollEqual = new AssertionPoint();
                assertMaxEnrollEqual.Message = "Max and enroll counts are equal.";
                assertMaxEnrollEqual.Pass =
                    InquiryModuleTrip.Instance.FirstEnrollCount == InquiryModuleTrip.Instance.FirstMaxCount;
                assertsAll.Add(assertMaxEnrollEqual);
                dbs.RunRemoveTestData();
                currentSession.RecTracCloseStandard();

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
                Assert.Fail(e.Message);

            }
            
        }
        [TestMethod]

        public void CancelTripBooking()
        {
            int caseId = 2274;


            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Somebody";
            household.PrimaryLastName = "Mc'Donald";

            string tripCode = "TripTest";
            string enrollCode = "Enrolled";
            string cancelCode = "Cancelled";

            // actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesPurchaseHistoryUIActions purch = new GlobalSalesPurchaseHistoryUIActions();
            HouseholdInquiryUIActions hsUiActions = new HouseholdInquiryUIActions();
            try
            {
                dbs.RunLoadTestData("TripTests\\CancelTripBooking");

                //navigate GS and select trip
                currentSession.RecTracOpenStandard();


                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                
                purch.CancelTripBookingIntoCart(tripCode);

                RecTracCartItems cart = GlobalSalesCart.Instance.AllCartItems;
                AssertionPoint assertCartCorrect = new AssertionPoint();
                assertCartCorrect.Message = "Item in cart is correct.";
                assertCartCorrect.Pass = cart[0].FirstName == household.PrimaryFirstName &&
                                         cart[0].Description.StartsWith(tripCode);
                assertsAll.Add(assertCartCorrect);
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();


                hsUiActions.Navigate();
                hsUiActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsUiActions.LoadTransactionHistory();

                TransactHistoriesInfo hist = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();

                AssertionPoint assertCount = new AssertionPoint();
                assertCount.Message = "Count of history is correct.";
                assertCount.Pass = hist.Count == 2;
                assertsAll.Add(assertCount);

                AssertionPoint assertFirstEnrolled = new AssertionPoint();
                assertFirstEnrolled.Message = "Enrollment entry is present.";
                assertFirstEnrolled.Pass = hist.IsStatusPresent(enrollCode);
                assertsAll.Add(assertFirstEnrolled);

                AssertionPoint assertSecondCancelled = new AssertionPoint();
                assertSecondCancelled.Message = "Cancelled entry is present.";
                assertSecondCancelled.Pass = hist.IsStatusPresent(cancelCode);
                assertsAll.Add(assertSecondCancelled);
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
                Assert.Fail(e.Message);

            }
            
        }
    }
}
