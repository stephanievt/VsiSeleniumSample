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
    public class WebTracPersonalTrainerTests
    {
        DBSetup dbs;
        public TestContext TestContext { get; set; }

        private Session currentSession;
        private WebTracAuthActions webtracAuthActions;
        private WebtracSearchActions webTracSearchActions;
        private WebtracCheckoutUIActions checkoutActions;

        //pages
        private IWebTracTrainerSearch trainerSearchPage;
        private IWebtracShoppingCartAndCheckout cartAndCheckoutPage;
        private IWebTracPageCommon pageCommon;
        private IWebTracTransactionComplete transactionCompletePage;


        TestConfig testConfig = TestConfigurator.GetConfig;
        private int runId;

        [TestInitialize]
        public void TestInit()
        {
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestMethod]

        public void PersonalTrainerBasicRegistrationModern()
        {
            int caseId = 1651;

            //pages
            trainerSearchPage = new WebTracModernTrainerSearch();
            cartAndCheckoutPage = new WebTracModernShoppingCartAndCheckout();
            pageCommon = new WebTracModernPageCommon();
            transactionCompletePage = new WebTracModernTransactionComplete();

            // actions
            currentSession.CurrentUI = Session.UI.Modern;
            webtracAuthActions = new WebTracAuthActions(currentSession);
            webTracSearchActions = new WebtracSearchActions(currentSession);
            checkoutActions = new WebtracCheckoutUIActions(currentSession);


            DoWebTracBasicPersonalTrainerRegistration(caseId);
        }

        [TestMethod]

        public void PersonalTrainerBasicRegistrationLegacy()
        {
            int caseId = 1650;
            //pages
            trainerSearchPage = new WebTracTrainerSearch();
            cartAndCheckoutPage = new WebtracShoppingCartAndCheckout();
            pageCommon = new WebTracPageCommon();
            transactionCompletePage = new WebTracTransactionComplete();

            // actions
            currentSession.CurrentUI = Session.UI.Legacy;
            webtracAuthActions = new WebTracAuthActions(currentSession);
            webTracSearchActions = new WebtracSearchActions(currentSession);
            checkoutActions = new WebtracCheckoutUIActions(currentSession);


            DoWebTracBasicPersonalTrainerRegistration(caseId);

        }

        private void DoWebTracBasicPersonalTrainerRegistration(int caseId)
        {

            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {

                dbs.RunLoadTestData(
                    "WebTracTests\\WebtracPersonalTrainerTests\\WebTracBasicPersonalTrainerRegistration");


                // instance data
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "This";
                household.PrimaryLastName = "Person";
                household.WebTracUserName = "person";
                household.WebTracPassword = "abc";

                CartItem expectedInCart = new CartItem();
                expectedInCart.Description =
                    "The Trainer @ Pool 2 at Fantasy Land Fitness"; // using a starts with compare
                expectedInCart.TotalFees = "$ 45.00";
                expectedInCart.Name = "This";


                string trainer = "TrainerRecord";




                currentSession.WebtracOpenStandard();
                webtracAuthActions.Login(household.WebTracUserName, household.WebTracPassword, false);

                webTracSearchActions.LoadTrainerSearch();

                TrainersInfo trainers = trainerSearchPage.GetTrainersFromDetailPage();

                trainers[0].ClickableOnPage.Click();
                pageCommon.ClickAddtoCartIfPresent();
                pageCommon.ClickContinueButtonOnAnywhere();


                AssertionPoint assertCart = new AssertionPoint();
                assertCart.Short = "Trainer correct in cart including fee.";
                assertCart.Pass = cartAndCheckoutPage.ItemOnPage(expectedInCart);
                assertsAll.Add(assertCart);

                checkoutActions.CheckOut(false);

                AssertionPoint assertTransactionComplete = new AssertionPoint();
                assertTransactionComplete.Short = "Transaction Complete page displayed.";
                assertTransactionComplete.Pass = transactionCompletePage.Visible;
                assertsAll.Add(assertTransactionComplete);

                currentSession.CloseBrowser();

                // open rectrac and do household inquiry
                currentSession.RecTracOpenStandard();
                HouseholdInquiryUIActions householdInquiryAction = new HouseholdInquiryUIActions();
                householdInquiryAction.Navigate();
                householdInquiryAction.SelectHousehold(household.PrimaryLastName,
                    HouseholdInfo.LookupType.HouseholdLastName);
                householdInquiryAction.LoadTrainerHistory();

                InquiryModuleHouseholdTrainers.Instance.SetTrainerCodeFilter(trainer);
                AssertionPoint assertTrainerInInq = new AssertionPoint();
                assertTrainerInInq.Short = "Trainer record in history.";
                assertTrainerInInq.Pass = InquiryModuleHouseholdTrainers.Instance.DataTable.RowCount == 1;
                assertsAll.Add(assertTrainerInInq);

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
