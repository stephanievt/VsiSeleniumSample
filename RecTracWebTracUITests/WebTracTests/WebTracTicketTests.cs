using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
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
    public class WebTracTicketTests
    {
        public TestContext TestContext { get; set; }
        private int runId;

        readonly TestConfig testConfig = TestConfigurator.GetConfig;

        private Session currentSession;
        private IWebtracShoppingCartAndCheckout webtracCartAndCheckout;
        private IWebTracTransactionComplete webTransactComplete;

        private IWebtracTicketSearchPage webTracTicketSearchPage;
        private IWebTracPurchaseOptions webTracPurchaseOptionsPage;


        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;

        }


        [TestMethod]

        public void TicketPurchaseBasicModernUI()
        {
            int caseId = 1652; 
            currentSession.CurrentUI = Session.UI.Modern;
            webTracTicketSearchPage = new WebtracTicketSearchPageModern();
            webTracPurchaseOptionsPage = new WebTracPurchaseOptionsModern();
            webtracCartAndCheckout = new WebTracModernShoppingCartAndCheckout();
            webTransactComplete = new WebTracModernTransactionComplete();
            DoTicketPurchaseBasic(caseId);
        }

        [TestMethod]

        public void TicketPurchaseBasicLegacyUi()
        {
            int caseId = 1653;
            currentSession.CurrentUI = Session.UI.Legacy;
            webTracTicketSearchPage = new WebtracTicketSearchPage();
            webTracPurchaseOptionsPage = new WebTracPurchaseOptions();
            webtracCartAndCheckout = new WebtracShoppingCartAndCheckout();
            webTransactComplete = new WebTracTransactionComplete();
            DoTicketPurchaseBasic(caseId);
        }

        private void DoTicketPurchaseBasic(int caseId)
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            try
            {
                WebTracAuthActions webtracAuthActions = new WebTracAuthActions(currentSession);

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Strokes";
                household.PrimaryFirstName = "Different";
                household.WebTracUserName = "strokes";
                household.WebTracPassword = "abc";

                TicketInfo ticketExpected = new TicketInfo();
                ticketExpected.EventDate = DateTime.Today.AddDays(1).ToString("MM/dd/yyyy");
                ticketExpected.Code = "TheTicket";
                ticketExpected.TotalAmount = "$ 35.00";
                ticketExpected.TotalPaid = "35.00";

                dbs.RunLoadTestData("WebTracTests\\WebTracTicketTests\\TicketPurchaseBasic");
                currentSession.DoDelayForTimerPoll();

                currentSession.WebtracOpenStandard();
                webtracAuthActions.Login(household.WebTracUserName, household.WebTracPassword, false);



                WebtracSearchActions webtracSearchActions = new WebtracSearchActions(currentSession);
                webtracSearchActions.LoadTicketSearch();

                TicketsInfo tickets = webTracTicketSearchPage.GetTicketsFromDetailView();
                tickets[0].AddToCart.Click();
                webTracPurchaseOptionsPage.ContinueClick();

                webtracCartAndCheckout.ClickProceedToCheckout();
                webtracCartAndCheckout.ClickContinueCheckout();

                AssertionPoint assertCheckoutConfirmation = new AssertionPoint();
                assertCheckoutConfirmation.Pass = webTransactComplete.Visible;
                assertCheckoutConfirmation.Short = "Checkout confirmation page displayed.";
                assertsAll.Add(assertCheckoutConfirmation);

                currentSession.CloseBrowser();

                // household inquiry tickets
                currentSession.RecTracOpenStandard();
                HouseholdInquiryUIActions houseInqAct = new HouseholdInquiryUIActions();
                houseInqAct.Navigate();
                houseInqAct.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                houseInqAct.LoadTicketHistory();
                InquiryModuleHouseholdTicket.Instance.SetTicketCodeFilter(ticketExpected.Code);
                TicketInfo ticketActual = InquiryModuleHouseholdTicket.Instance.FirstTicket;

                AssertionPoint assertTicketMatch = new AssertionPoint();
                assertTicketMatch.Short = "Expected ticket found in inquiry.";
                assertTicketMatch.Pass = ticketActual.Equals(ticketExpected);
                assertsAll.Add(assertTicketMatch);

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
