using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;
using RecTracWebTracSeleniumObjects.WebTracActions;
using Resulter;


namespace RecTracWebTracUITests.WebTracTests
{
    [TestClass]
    public class WebTracGolfTests
    {
        public TestContext TestContext { get; set; }

        private int runId;

        TestConfig testConfig = TestConfigurator.GetConfig;

        Session currentSession;
        
        // actions
        WebTracAuthActions authActions;
        WebtracSearchActions searchActions;
        WebtracCheckoutUIActions checkOut;

        // pages
        IWebTracTeeTimeSearchPage teeSearchPage;
        IWebTracPageCommon pageCommon;
        IWebTracTransactionComplete webTransactComplete;

        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestMethod]

        public void WebtracBasicGolfReservationModern()
        {
            int caseId = 1642;
            currentSession.CurrentUI = Session.UI.Modern;
            authActions = new WebTracAuthActions(currentSession);
            searchActions = new WebtracSearchActions(currentSession);
            checkOut = new WebtracCheckoutUIActions(currentSession);

            // pages
            teeSearchPage = new WebTracTeeTimeSearchPageModern();
            pageCommon = new WebTracModernPageCommon();
            webTransactComplete = new WebTracModernTransactionComplete();
            DoBasicGolfReservation(caseId);

        }

        [TestMethod]

        public void WebtracBasicGolfReservationLegacy()
        {
            int caseId = 1643;

            currentSession.CurrentUI = Session.UI.Legacy;
            authActions = new WebTracAuthActions(currentSession);
            searchActions = new WebtracSearchActions(currentSession);
            checkOut = new WebtracCheckoutUIActions(currentSession);

            // pages
            teeSearchPage = new WebTracTeeTimeSearchPage();
            pageCommon = new WebTracPageCommon();
            webTransactComplete = new WebTracTransactionComplete();
            DoBasicGolfReservation(caseId);

        }
        private void DoBasicGolfReservation(int caseId)
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);

            try
            {

                // data info holders
                TeeTimeInfo teeExpected = new TeeTimeInfo();
                teeExpected.GolfCourseCode = "TheCourse";
                teeExpected.Date = DateTime.Today.AddDays(1).ToString("MM/dd/yyyy");
                teeExpected.Time = "11:00 am";
                teeExpected.Holes = "18 (Front)";
                teeExpected.Slots = 4;

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "Stephanie";
                household.PrimaryLastName = "Goulet";
                household.WebTracUserName = "sgoulet";
                household.WebTracPassword = "abc";

                int expectedTransCount = 4;

                dbs.RunLoadTestData("WebTracTests\\WebtracGolfTests\\BasicRegistration");


                currentSession.WebtracOpenStandard();
                authActions.Login(household.WebTracUserName, household.WebTracPassword, false);

                searchActions.LoadTeeTimeSearch();

                TeeTimesInfo teeTimesOnPage = teeSearchPage.GetTeeTimesOnDetailPage();
                AssertionPoint assertTimesPresent = new AssertionPoint();
                assertTimesPresent.Short = "Tee time results exist in search.";
                assertTimesPresent.Pass = teeTimesOnPage.Count > 0;
                assertsAll.Add(assertTimesPresent);
                
                teeTimesOnPage[0].ClickableOnPage.Click();

                pageCommon.ClickContinueButtonOnAnywhere();
                checkOut.CheckOut(false);

                AssertionPoint assertCheckoutConfirmation = new AssertionPoint();
                assertCheckoutConfirmation.Short = "Checkout confirmation displayed.";
                assertCheckoutConfirmation.Pass = webTransactComplete.Visible;
                assertsAll.Add(assertCheckoutConfirmation);

                currentSession.CloseBrowser();

                currentSession.RecTracOpenStandard();
                HouseholdInquiryUIActions houseInqAct = new HouseholdInquiryUIActions();
                houseInqAct.Navigate();
                houseInqAct.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                houseInqAct.LoadTransactionHistory();
                TransactHistoriesInfo hist = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();
                AssertionPoint assertTransCount = new AssertionPoint();
                assertTransCount.Short = "Transaction count for test is correct at " + expectedTransCount.ToString();
                assertTransCount.Message = "Expected count is " + expectedTransCount.ToString() + " Actual count is " +
                                           hist.Count.ToString();
                assertTransCount.Pass = hist.Count == expectedTransCount;
                assertsAll.Add(assertTransCount);

                AssertionPoint assertCourt = new AssertionPoint();
                assertCourt.Short = "Court name is correct on first transaction";
                assertCourt.Pass = hist[0].Description.Contains(teeExpected.GolfCourseCode);
                assertsAll.Add(assertCourt);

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
    }
}
