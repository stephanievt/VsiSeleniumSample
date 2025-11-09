using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracAutoHelpers;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects;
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
    public class WebTracWaiverTests
    {
        public TestContext TestContext { get; set; }

        private TestConfig testConfig;
        private DBSetup dbs;
        private Session currentSession;
        private int runId;

        private string errorMessage = "The name input must match the participant name.";

        [TestInitialize]
        public void TestInit()
        {
            testConfig = TestConfigurator.GetConfig;
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }



        [TestMethod]
        public void WebtracCourtWaiverSignForSelfAdultLegacy()
        {
            int caseId = 2739;

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Smith";
            household.WebTracUserName = "wsmith";
            household.WebTracPassword = "abc";



            currentSession.CurrentUI = Session.UI.Legacy;
            //currentSession.ForceBrowser = Browsers.Chrome;

            // pages
            IWebTracCourtSearch courtSearch = new WebTracCourtSearch();
            IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();
            IWebTracPageCommon webPageCommon = new WebTracPageCommon();

            DoWebtracCourtWaiverSignForSelfAdult(caseId, courtSearch, transComplete, webPageCommon);


        }
        [TestMethod]
        public void WebtracCourtWaiverSignForSelfAdultModern()
        {
            int caseId = 2738;

            

            currentSession.CurrentUI = Session.UI.Modern;
            //currentSession.ForceBrowser = Browsers.Chrome;

            // pages
            IWebTracCourtSearch courtSearch = new WebTracModernCourtSearch();
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();
            IWebTracPageCommon webPageCommon = new WebTracModernPageCommon();

            DoWebtracCourtWaiverSignForSelfAdult(caseId, courtSearch, transComplete, webPageCommon);
            

           
        }

        [TestMethod]
        public void WebTracLockerWaiverSignForMinorModern()
        {

            int caseId = 2712;
            // same data set for all modules
            dbs.RunLoadTestData(
                "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");

            currentSession.CurrentUI = Session.UI.Modern;

            //pages
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();
            IWebTracLockerSearch lockerSearch = new WebTracModernLockerSearch();


            DoLockerWaiverSignForMinor(caseId, lockerSearch, transComplete);

        }

        [TestMethod]
        public void WebTracLockerWaiverSignForMinorLegacy()
        {

            int caseId = 2713;
            // same data set for all modules
            dbs.RunLoadTestData(
                "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");

            currentSession.CurrentUI = Session.UI.Legacy;

            //pages
            IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();
            IWebTracLockerSearch lockerSearch = new WebTracLockerSearchPage();


            DoLockerWaiverSignForMinor(caseId, lockerSearch, transComplete);

        }

        [TestMethod]
        public void WebtracCourtWaiverSignForMinorModern()
        {
            int caseId = 2710;

            // same data set for all modules
            dbs.RunLoadTestData(
                "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");

            currentSession.CurrentUI = Session.UI.Modern;

            // pages
            IWebTracCourtSearch courtSearch = new WebTracModernCourtSearch();
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();
            IWebTracPageCommon webPageCommon = new WebTracModernPageCommon();

            DoCourtWaiverSignForMinor(caseId, courtSearch, webPageCommon,
                transComplete);
        }
        
        [TestMethod]
        public void WebtracCourtWaiverSignForMinorLegacy()
        {
            int caseId = 2711;

            // same data set for all modules
            dbs.RunLoadTestData(
                "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");

            currentSession.CurrentUI = Session.UI.Legacy;

            // pages
            IWebTracCourtSearch courtSearch = new WebTracCourtSearch();
            IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();
            IWebTracPageCommon webPageCommon = new WebTracPageCommon();

            DoCourtWaiverSignForMinor(caseId, courtSearch, webPageCommon,
                transComplete);
        }
        [TestMethod]
        public void WebtracPosWaiverSignForMinorModern()
        {
            int caseId = 2708;

            // same data set for all modules
            dbs.RunLoadTestData(
                "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");

            currentSession.CurrentUI = Session.UI.Modern;
            IWebTracInventorySearch merchSearch = new WebTracModernInventorySearch();
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();
            IWebTracPurchaseOptions purchaseOptions = new WebTracPurchaseOptionsModern();

            DoPosWaiverSignForMinor(caseId, merchSearch, purchaseOptions,
                transComplete);

        }

        [TestMethod]
        public void WebtracPosWaiverSignForMinorLegacy()
        {
            int caseId = 2709;

            // same data set for all modules
            dbs.RunLoadTestData(
                "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");

            currentSession.CurrentUI = Session.UI.Legacy;
            IWebTracInventorySearch merchSearch = new WebTracInventorySearchPage();
            IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();
            IWebTracPurchaseOptions purchaseOptions = new WebTracPurchaseOptions();

            DoPosWaiverSignForMinor(caseId, merchSearch, purchaseOptions,
                transComplete);

        }

        [TestMethod]
        public void WebtracTripWaiverSignForMinorModern()
        {
            int caseId = 2706;
            // same data set for all modules
            dbs.RunLoadTestData(
                "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");

            currentSession.CurrentUI = Session.UI.Modern;

            //pages
            IWebtracTripSearchPage tripSearch = new WebTracModernTripSearchPage();
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();
            IWebTracPurchaseOptions purchaseOptions = new WebTracPurchaseOptionsModern();

            DoTripWaiverSignForMinor(caseId, tripSearch, purchaseOptions,
                transComplete);
        }

        [TestMethod]
        public void WebtracPassRenewWaiverSignForMinorModern()
        {
            int caseId = 2718;
            
            //pages
            IWebTracMembershipSearch webTracMembershipSearch = new WebTracModernMembershipSearch();
            IWebTracTransactionComplete transConplete = new WebTracModernTransactionComplete();
            IWebTracProcessingPromptsandQuestions processingPrompts = new WebTracModernProcessingPromptsandQuestions();
            currentSession.CurrentUI = Session.UI.Modern;
            DoPassRenewalWaiverSignForMinor(caseId, webTracMembershipSearch, processingPrompts, transConplete);
            

        }

        [TestMethod]
        public void WebtracPassRenewWaiverSignForMinorLegacy()
        {
            int caseId = 2719;

            //pages
            IWebTracMembershipSearch webTracMembershipSearch = new WebTracMembershipSearch();
            IWebTracTransactionComplete transConplete = new WebTracTransactionComplete();
            IWebTracProcessingPromptsandQuestions processingPrompts = new WebTracProcessingPromptsandQuestions();

            currentSession.CurrentUI = Session.UI.Legacy;
            DoPassRenewalWaiverSignForMinor(caseId, webTracMembershipSearch, processingPrompts, transConplete);


        }

        [TestMethod]
        public void WebtracTripWaiverSignForMinorLegacy()
        {
            int caseId = 2707;
            // same data set for all modules
            dbs.RunLoadTestData(
                "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");

            currentSession.CurrentUI = Session.UI.Legacy;

            //pages
            IWebtracTripSearchPage tripSearch = new WebtracTripSearchPage();
            IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();
            IWebTracPurchaseOptions purchaseOptions = new WebTracPurchaseOptions();

            DoTripWaiverSignForMinor(caseId, tripSearch, purchaseOptions,
                transComplete);
        }

        [TestMethod]
        public void WebtracRentalWaiverSignForMinorModern()
        {
            
            int caseId = 2704;

            // pages
            IWebTracRentalSearch rentalSearch = new WebTracModernRentalSearch();
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();

            DoRentalWaiverSingForMinot(caseId, rentalSearch, transComplete);
        }

        [TestMethod]
        public void WebtracRentalWaiverSignForMinorLegacy()
        {
            int caseId = 2705;

            currentSession.CurrentUI = Session.UI.Legacy;

            // pages
            IWebTracRentalSearch rentalSearch = new WebTracRentalSearchPage();
            IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();

            DoRentalWaiverSingForMinot(caseId, rentalSearch, transComplete);
        }

        [TestMethod]
        public void WebtracPassWaiverSignForMinorModern()
        {
            int caseId = 2702;

            currentSession.CurrentUI = Session.UI.Modern;
            //pages
            IWebTracMembershipSearch webTracMembershipSearch = new WebTracModernMembershipSearch();
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();


            currentSession.CurrentUI = Session.UI.Modern;

            DoPassWaiverSignForMinor(caseId, webTracMembershipSearch, transComplete);
        }

        [TestMethod]
        public void WebtracPassWaiverSignForMinorLegacy()
        {
            int caseId = 2703;

            //pages
            IWebTracMembershipSearch webTracMembershipSearch = new WebTracMembershipSearch();
            IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();


            currentSession.CurrentUI = Session.UI.Legacy;

            DoPassWaiverSignForMinor(caseId, webTracMembershipSearch, transComplete);
        }
        [TestMethod]
        public void WebtracFacilityWaiverSignForMinorLegacy()
        {
            
                int caseId = 2701;

                // pages
                IWebTracFacilitySearch webTracFacilitySearch = new WebTracFacilitySearch();
                IWebTracPageCommon webPageCommon = new WebTracPageCommon();
                IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();

                currentSession.CurrentUI = Session.UI.Legacy;
                DoFacilityWaiverSignForMinor(caseId, webTracFacilitySearch, webPageCommon,
                    transComplete);

        }

        [TestMethod]
        public void WebtracFacilityWaiverSignForMinorModern()
        {

            int caseId = 2700;

            // pages
            IWebTracFacilitySearch webTracFacilitySearch = new WebTracModernFacilitySearch();
            IWebTracPageCommon webPageCommon = new WebTracModernPageCommon();
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();

            currentSession.CurrentUI = Session.UI.Modern;
            DoFacilityWaiverSignForMinor(caseId, webTracFacilitySearch, webPageCommon,
                transComplete);
            

        }

        [TestMethod]
        public void WebtracTrainerWaiverSignForMinorModern()
        {

            int caseId = 2714;
            IWebTracTrainerSearch trainerSearch = new WebTracModernTrainerSearch();
            IWebTracPageCommon webPageCommon = new WebTracModernPageCommon();
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();
            IWebtracShoppingCartAndCheckout shoppingCart = new WebTracModernShoppingCartAndCheckout();

            currentSession.CurrentUI = Session.UI.Modern;
            DoPersonalTrainerWaiverSignForMinor(caseId, trainerSearch, webPageCommon, transComplete, shoppingCart);
        }

        [TestMethod]
        public void WebtracTrainerWaiverSignForMinorLegacy()
        {

            int caseId = 2715;
            IWebTracTrainerSearch trainerSearch = new WebTracTrainerSearch();
            IWebTracPageCommon webPageCommon = new WebTracPageCommon();
            IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();
            IWebtracShoppingCartAndCheckout shoppingCart = new WebtracShoppingCartAndCheckout();

            currentSession.CurrentUI = Session.UI.Legacy;
            DoPersonalTrainerWaiverSignForMinor(caseId, trainerSearch, webPageCommon, transComplete, shoppingCart);
        }

        [TestMethod]
        public void WebtracLeagueWaiverSignForMinorModern()
        {
            int caseId = 2716;

            // pages
            IWebtracLeagueSearch leagueSearch = new WebTracModernLeagueSearch();
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();

            currentSession.CurrentUI = Session.UI.Modern;
            DoLeagueWaiverSignForMinor(caseId, leagueSearch, transComplete);

        }

        [TestMethod]
        public void WebtracLeagueWaiverSignForMinorLegacy()
        {
            int caseId = 2717;

            // pages
            IWebtracLeagueSearch leagueSearch = new WebTracLeagueSearch();
            IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();
            currentSession.CurrentUI = Session.UI.Legacy;
            DoLeagueWaiverSignForMinor(caseId, leagueSearch, transComplete);

        }

        private void DoLeagueWaiverSignForMinor(int caseId, IWebtracLeagueSearch leagueSearch, IWebTracTransactionComplete transComplete)
        {
            
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {

                dbs.RunLoadTestData("WebTracTests\\WebtracWaiverTests\\WebtracLeagueWaiverSignForMinor");

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Person";
                household.WebTracUserName = "aperson";
                household.WebTracPassword = "abc";

                // actions
                WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);

                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadLeagueSearch();
                leagueSearch.SetBeginDate(DateTime.Today);
                webSearch.DoSearch();

                LeaguesInfo leagues = leagueSearch.GetLeaguesFromPage();

                leagues[0].ClickableOnPage.Click();


                // sign
                checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian, household.PrimaryFirstName + "This Is Bad Text");
                checkout.HomePhone = "8025551212";
                checkout.CheckOut(false);

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "LEAGUE registration with waiver sign - Transaction complete displayed after signing sequence.";
                assertComplete.Pass = transComplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);

                dbs.RunRemoveTestData();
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

        private void DoPassRenewalWaiverSignForMinor(int caseId, IWebTracMembershipSearch webTracMembershipSearch, IWebTracProcessingPromptsandQuestions processingPrompts, IWebTracTransactionComplete transConplete)
        {
            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                dbs.RunLoadTestData("WebTracTests\\WebtracWaiverTests\\WebtracPassRenewWaiverSignForMinor");

                
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "wsmith";
                household.WebTracPassword = "abc";

                MembershipInfo membership = new MembershipInfo();
                membership.LongDesc = "ThisPass long";
                membership.ShortDesc = "ThisPass short";


                // actions
                WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);

                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadMembershipSearch();


                MembershipsInfo memberships = webTracMembershipSearch.GetMembershipsFromList();

                // Add the expected item to the cart
                memberships.GetItem(membership).AddToCartElement.Click();
                Thread.Sleep(GenericConstantHelper.MediumTimeout);

                // renewal issue msg
                AssertionPoint assertRenewal = new AssertionPoint();
                assertRenewal.Message = "Renewal message displayed.";
                assertRenewal.Pass = processingPrompts.IssueMessageText == "Will already has a ThisPass Pass. Do you want to Renew this Pass?";
                assertsAll.Add(assertRenewal);
                processingPrompts.YesClick();

                // sign
                checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian, household.PrimaryFirstName + "This Is Bad Text");


                checkout.HomePhone = "8025551212";
                checkout.CheckOut(false);

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "PASS renewal with waiver sign - Transaction complete displayed after signing sequence.";
                assertComplete.Pass = transConplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);

                dbs.RunRemoveTestData();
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
        private void DoLockerWaiverSignForMinor(int caseId, IWebTracLockerSearch lockerSearch, IWebTracTransactionComplete transComplete)
        {
            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);


            try
            {
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "wsmith";
                household.WebTracPassword = "abc";

                // actions
                WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);

                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadLockerSearch();
                LockersInfo lockers = lockerSearch.GetLockersOnDetailPage();
                lockers[0].ClickableOnPage.Click();


                // sign
                checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian, household.PrimaryFirstName + "This Is Bad Text");
                checkout.HomePhone = "8025551212";
                checkout.CheckOut(false);

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "COURT registration with waiver sign - Transaction complete displayed after signing sequence.";
                assertComplete.Pass = transComplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
                dbs.RunRemoveTestData();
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

                string screenShow = BrowserWindow.GetInstance().ScreenShot();
                if (!string.IsNullOrEmpty(screenShow))
                {
                    TestContext.AddResultFile(screenShow);
                }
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
        private void DoCourtWaiverSignForMinor(int caseId, IWebTracCourtSearch courtSearch, IWebTracPageCommon pageCommon, IWebTracTransactionComplete transComplete)
        {
            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "wsmith";
                household.WebTracPassword = "abc";

                // actions
                WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);
                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);

                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                
                webSearch.LoadCourtSearch();
                FacilitiesInfo courtItems = courtSearch.GetCourtFacilitiesFromDetailPage();
                courtItems[0].ClickableOnPage.Click();
                pageCommon.ClickAddtoCartIfPresent();
                pageCommon.ClickContinueButtonOnAnywhere();

                // sign
                checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian, household.PrimaryFirstName + "This Is Bad Text");
                checkout.HomePhone = "8025551212";
                checkout.CheckOut(false);

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "COURT registration with waiver sign - Transaction complete displayed after signing sequence.";
                assertComplete.Pass = transComplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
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
                string screenShot = BrowserWindow.GetInstance().ScreenShot();
                if (!string.IsNullOrEmpty(screenShot))
                {
                    TestContext.AddResultFile(screenShot);
                }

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
        private void DoPosWaiverSignForMinor(int caseId, IWebTracInventorySearch merchSearch, IWebTracPurchaseOptions purchOptions, IWebTracTransactionComplete transComplete)
        {
            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);



            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Smith";
            household.WebTracUserName = "wsmith";
            household.WebTracPassword = "abc";

            // actions
            WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
            WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);

            currentSession.WebtracOpenStandard();
            webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

            WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
            webSearch.LoadInventorySearch();
            InventoryItemsInfo items = merchSearch.GetInventoryItemsFromList();
            items[0].ClickableOnPage.Click();
            purchOptions.SetQuantity(1);
            purchOptions.ContinueClick();

            // sign
            checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian, household.PrimaryFirstName + "This Is Bad Text");

            checkout.HomePhone = "8025551212";
            checkout.CheckOut(false);

            AssertionPoint assertComplete = new AssertionPoint();
            assertComplete.Message = "POS registration with waiver sign - Transaction complete displayed after signing sequence.";
            assertComplete.Pass = transComplete.Visible;
            assertsAll.Add(assertComplete);
            currentSession.CloseBrowser();
            assertsAll.WriteRestultsContext();
            assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
            Assert.IsTrue(assertsAll.Pass);

        }
        private void DoTripWaiverSignForMinor(int caseId, IWebtracTripSearchPage tripSearchPage, IWebTracPurchaseOptions purchaseOptions, IWebTracTransactionComplete transComplete)
        {
            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "wsmith";
                household.WebTracPassword = "abc";

                DateTime departDates = DateTime.Today.AddDays(8);

                // actions
                WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);

                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadTripSearch();
                tripSearchPage.SetDepartureBeginDate(departDates);
                tripSearchPage.SetDepartureEndDate(departDates);
                webSearch.DoSearch();

                TripsInfo trips = tripSearchPage.GetResultsTripDetailView();
                trips[0].ClickableOnPage.Click();
                // purchase options
                purchaseOptions.SetTripHeadcount(1);
                purchaseOptions.ContinueClick();
                checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian, household.PrimaryFirstName + "This Is Bad Text");


                checkout.HomePhone = "8025551212";
                checkout.CheckOut(false);

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "TRIP registration with waiver sign - Transaction complete displayed after signing sequence.";
                assertComplete.Pass = transComplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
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
        private void DoRentalWaiverSingForMinot(int caseId, IWebTracRentalSearch rentalSearch, IWebTracTransactionComplete transComplete)
        {
            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);

            try { 
                // same data set for all modules
                dbs.RunLoadTestData(
                    "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "wsmith";
                household.WebTracPassword = "abc";


                // actions
                WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);

                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadRentalItemSearch();

                RentalItemsInfo rentalItems = rentalSearch.GetRentalItemsDetailView();
                rentalItems[0].ClickableOnPage.Click();
                
                // sign
                checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian, household.PrimaryFirstName + "This Is Bad Text");
                                
                
                checkout.HomePhone = "8025551212";
                checkout.CheckOut(false);

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "RENTAL registration with waiver sign - Transaction complete displayed after signing sequence.";
                assertComplete.Pass = transComplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);

                dbs.RunRemoveTestData();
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
        private void DoPersonalTrainerWaiverSignForMinor(int caseId, IWebTracTrainerSearch trainerSearch, IWebTracPageCommon webPageCommon, IWebTracTransactionComplete transConplete, IWebtracShoppingCartAndCheckout shoppingCart)
        {
            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                dbs.RunLoadTestData("WebTracTests\\WebtracWaiverTests\\WebtracTrainerWaiverSignForMinorModern");

                HouseholdInfo household = new HouseholdInfo();
                household.WebTracUserName = "person";
                household.WebTracPassword = "abc";

                TrainerInfo trainer = new TrainerInfo();
                trainer.TrainerCode = "TrainerRecord";

                // There is an intermittent problem
                // where the trainer record's waiver letter does not
                // come with the dbsetup load. If this continues to be the case,
                //// Set trainer link in RecTrac to by-pass error in DBSetup
                currentSession.RecTracOpenStandard();
                StaffUIActions staffAct = new StaffUIActions();
                staffAct.Navigate();
                staffAct.IsExists(trainer.TrainerCode);
                ModuleStaffManagement modStaffMgmt = new ModuleStaffManagement();
                modStaffMgmt.DataGrid.Row(1).DoubleClick();
                UpdatePanelStaff updateStaff = new UpdatePanelStaff();
                updateStaff.TrainerLinksTabClick();
                updateStaff.AddTrainerLinkButtonClick();
                UpdatePanelTrainerFacilityPurposeUpdate.Instance.SetFacilityByText("Lap pool_Fantasy Land_Fantasy Land Fitness Pool Two");
                UpdatePanelTrainerFacilityPurposeUpdate.Instance.SetPuroseCodeByText("LiftHeavy");
                UpdatePanelTrainerFacilityPurposeUpdate.Instance.SetTimeBlockByText("TimeBlock");
                UpdatePanelTrainerFacilityPurposeUpdate.Instance.SetWaiverCodeByText("TrainerLetter");
                UpdatePanelTrainerFacilityPurposeUpdate.Instance.SaveButtonClick();
                currentSession.RecTracCloseStandard();
                

                currentSession.DoDelayForTimerPoll();

                // actions
                WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);

                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadTrainerSearch();
                webSearch.DoSearch();

                TrainersInfo actualTrainers = trainerSearch.GetTrainersFromDetailPage();

                actualTrainers[0].ClickableOnPage.Click();
                webPageCommon.ClickAddtoCartIfPresent();
                webPageCommon.ClickContinueButtonOnAnywhere();

                // sign
                checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian, household.PrimaryFirstName + "This Is Bad Text");
                checkout.HomePhone = "8025551212";
                checkout.CheckOut(false);

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "TRAINER registration with waiver sign - Transaction complete displayed after signing sequence.";
                assertComplete.Pass = transConplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
                dbs.RunRemoveTestData();
            }
            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                Console.WriteLine("Assert fail catch block");
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                Console.WriteLine("Runtime error catch block");
                string screenShot = BrowserWindow.GetInstance().ScreenShot();
                if (!string.IsNullOrEmpty(screenShot))
                {
                    TestContext.AddResultFile(screenShot);
                }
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

        private void DoPassWaiverSignForMinor(int caseId, IWebTracMembershipSearch webTracMembershipSearch, IWebTracTransactionComplete transConplete)
        {

            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);
            try { 

                // same data set for all modules
                dbs.RunLoadTestData(
                    "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "wsmith";
                household.WebTracPassword = "abc";

                MembershipInfo membership = new MembershipInfo();
                membership.LongDesc = "ThisPass long";
                membership.ShortDesc = "ThisPass short";


                // actions
                WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);

                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadMembershipSearch();

                // Asset correct Membership Item is displayed
                MembershipsInfo memberships = webTracMembershipSearch.GetMembershipsFromList();

                // Add the expected item to the cart
                memberships.GetItem(membership).AddToCartElement.Click();
                Thread.Sleep(GenericConstantHelper.MediumTimeout);

                // sign
                checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian, household.PrimaryFirstName + "This Is Bad Text");
                
                
                checkout.HomePhone = "8025551212";
                checkout.CheckOut(false);

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "PASS registration with waiver sign - Transaction complete displayed after signing sequence.";
                assertComplete.Pass = transConplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);

                dbs.RunRemoveTestData();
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
        private void DoFacilityWaiverSignForMinor(int caseId, IWebTracFacilitySearch webTracFacilitySearch, IWebTracPageCommon webPageCommon, IWebTracTransactionComplete transConplete)
        {

            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                // same data set for all modules
                dbs.RunLoadTestData(
                    "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");
                // actions
                WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);


                FacilityInfo facility = new FacilityInfo();
                facility.FacilityCode = "ThisFacility";
                facility.Description = "ThisFacility short desc";
                facility.DateMMDDYYY = DateTime.Today.AddDays(1).ToString("MMddyyyy");
                facility.StartTime = "8:00 am";
                facility.EndTime = "8:30 am";

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "wsmith";
                household.WebTracPassword = "abc";

                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadFacilitySearch();


                FacilitiesInfo actualFacilities = webTracFacilitySearch.GetFacilitiesFromList();
                actualFacilities[3].ClickableOnPage.Click();

                webPageCommon.ClickAddtoCartIfPresent();

                // sign
                checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian, household.PrimaryFirstName + "This Is Bad Text");


                checkout.HomePhone = "8025551212";
                checkout.PaymentMethod = PaymentMethods.PaymentMethod.Cash;
                checkout.CheckOut();

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "Facility registration with waiver sign - Transaction complete displayed after signing sequence.";
                assertComplete.Pass = transConplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
                dbs.RunRemoveTestData();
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

        public void WaiverActivitySignForMinorLegacy()
        {
            int caseId = 2273;
            //pages
            IWebtracActivitySearchPage activitySearchPage = new WebTracActivitySearchPage();
            IWebTracPageCommon pageCommon = new WebTracPageCommon();
            IWebTracProcessingPromptsandQuestions processingPrompts = new WebTracProcessingPromptsandQuestions();
            IWebTracTransactionComplete transComplete = new WebTracTransactionComplete();

            currentSession.CurrentUI = Session.UI.Legacy;
            DoWaiverSignForMinor(caseId, activitySearchPage, pageCommon, processingPrompts, transComplete);

        }

        [TestMethod]

        public void WaiverActivitySignForMinorModern()
        {
            int caseId = 2272;
            //pages
            IWebtracActivitySearchPage activitySearchPage = new WebTracModernActivitySearchPage();
            IWebTracPageCommon pageCommon = new WebTracModernPageCommon();
            IWebTracProcessingPromptsandQuestions processingPrompts = new WebTracModernProcessingPromptsandQuestions();
            IWebTracTransactionComplete transComplete = new WebTracModernTransactionComplete();

            currentSession.CurrentUI = Session.UI.Modern;
            DoWaiverSignForMinor(caseId, activitySearchPage, pageCommon, processingPrompts, transComplete);

        }

        private void DoWaiverSignForMinor(int caseId, IWebtracActivitySearchPage activitySearchPage, IWebTracPageCommon pageCommon, IWebTracProcessingPromptsandQuestions processingPrompts, IWebTracTransactionComplete trasnComplete)
        {
            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                ActivityInfo actInfo = new ActivityInfo();
                actInfo.ActivityCode = "ThisActivity";
                ActivitySectionInfo actSectionInfo = new ActivitySectionInfo(actInfo);
                actSectionInfo.SectionCode = "SectionCode";

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "Will";
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "wsmith";
                household.WebTracPassword = "abc";

                dbs.RunLoadTestData("WebTracTests\\WebtracWaiverTests\\WaiverSigningAsSelf");

                // actors
                WebTracAuthActions auth = new WebTracAuthActions(currentSession);
                WebtracSearchActions searchActions = new WebtracSearchActions(currentSession);
                WebtracCheckoutUIActions checkoutActions = new WebtracCheckoutUIActions(currentSession);


                currentSession.WebtracOpenStandard();
                auth.Login(household.WebTracUserName, household.WebTracPassword);
                searchActions.LoadActivitySearch();
                activitySearchPage.SetLocationFilter(DefaultDataValuesConstants.Instance.FacilityLocation);
                searchActions.DoSearch();

                ActivitySectionsInfo actualSections = activitySearchPage.GetResultsActivitySectionsDetailView();
                actualSections[0].AddToCartButton.Click();

                pageCommon.ClickAddtoCartIfPresent();

                // select adult self waiver
                processingPrompts.SelectSigningMethod(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian);
                processingPrompts.SetTypedNameOfAdultSignee(household.PrimaryFirstName + "This Is Bad Text");
                processingPrompts.Sign();
                processingPrompts.ContinueButtonClick();

                // chckout
                checkoutActions.PaymentMethod = PaymentMethods.PaymentMethod.Cash;
                checkoutActions.CheckOut(false);

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "Transaction complete displayed after signing sequence.";
                assertComplete.Pass = trasnComplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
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
                Assert.Fail(e.Message, e.StackTrace);

            }
            
        }

        [TestMethod]

        public void WaiverActivityAdultWithIncorrectNameTextLegacy()
        {
            int caseId = 2270;

            //pages
            IWebtracActivitySearchPage activitySearchPage = new WebTracActivitySearchPage();
            IWebTracPageCommon pageCommon = new WebTracPageCommon();
            IWebTracProcessingPromptsandQuestions processingPrompts = new WebTracProcessingPromptsandQuestions();

            currentSession.CurrentUI = Session.UI.Legacy;
            DoWaiverActivityAdultWithIncorrectNameText(caseId, activitySearchPage, pageCommon, processingPrompts);
        }

        [TestMethod]

        public void WaiverActivityAdultWithIncorrectNameTextModern()
        {
            int caseId = 2271;

            //pages

            //pages
            IWebtracActivitySearchPage activitySearchPage = new WebTracModernActivitySearchPage();
            IWebTracPageCommon pageCommon = new WebTracModernPageCommon();
            IWebTracProcessingPromptsandQuestions processingPrompts = new WebTracModernProcessingPromptsandQuestions();

            currentSession.CurrentUI = Session.UI.Modern;
            DoWaiverActivityAdultWithIncorrectNameText(caseId, activitySearchPage, pageCommon, processingPrompts);
        }

        private void DoWaiverActivityAdultWithIncorrectNameText(int caseId,
            IWebtracActivitySearchPage activitySearchPage, IWebTracPageCommon pageCommon,
            IWebTracProcessingPromptsandQuestions processingPrompts)
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                ActivityInfo actInfo = new ActivityInfo();
                actInfo.ActivityCode = "ThisActivity";
                ActivitySectionInfo actSectionInfo = new ActivitySectionInfo(actInfo);
                actSectionInfo.SectionCode = "SectionCode";

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "Will";
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "wsmith";
                household.WebTracPassword = "abc";

                dbs.RunLoadTestData("WebTracTests\\WebtracWaiverTests\\WaiverSigningAsSelf");

                // actors
                WebTracAuthActions auth = new WebTracAuthActions(currentSession);
                WebtracSearchActions searchActions = new WebtracSearchActions(currentSession);
                

                currentSession.WebtracOpenStandard();
                auth.Login(household.WebTracUserName, household.WebTracPassword);
                searchActions.LoadActivitySearch();
                activitySearchPage.SetLocationFilter(DefaultDataValuesConstants.Instance.FacilityLocation);
                searchActions.DoSearch();

                ActivitySectionsInfo actualSections = activitySearchPage.GetResultsActivitySectionsDetailView();
                actualSections[0].AddToCartButton.Click();

                pageCommon.ClickAddtoCartIfPresent();

                AssertionPoint assertWaiverDisplayed = new AssertionPoint();
                assertWaiverDisplayed.Message = "Waiver segment displayed";
                assertWaiverDisplayed.Pass = processingPrompts.WaiversDisplayed;
                assertsAll.Add(assertWaiverDisplayed);

                // select adult self waiver
                processingPrompts.SelectSigningMethod(WaiverSigningMethod.WaiverSigngingMethod.SelfAdult);
                processingPrompts.SetTypedNameOfAdultSignee(household.PrimaryFirstName + "This Is Bad Text");
                processingPrompts.Sign();
                processingPrompts.ContinueButtonClick();

                AssertionPoint assertErrorMessage = new AssertionPoint(); // error message of bad name displays.
                assertErrorMessage.Message = "Error message that the name is incorrect displays an error message.";
                assertErrorMessage.Pass = processingPrompts.ErrorMessageText == errorMessage;
                assertsAll.Add(assertErrorMessage);

                AssertionPoint assertNameCleared = new AssertionPoint();
                assertNameCleared.Message = "On invalid name entry, name value is cleared.";
                assertNameCleared.Pass = string.IsNullOrEmpty(processingPrompts.AdultSingeeValue);
                assertsAll.Add(assertNameCleared);

                // this message is not displayed in legacy
                if (currentSession.CurrentUI == Session.UI.Modern)
                {
                    processingPrompts.ContinueButtonClick();
                    AssertionPoint assertNameInvalidMessaage = new AssertionPoint();
                    assertNameInvalidMessaage.Message = "Name field required message displayed.";
                    assertNameInvalidMessaage.Pass = processingPrompts.IsSigneeRequiredMessageDisplayed;
                }

                currentSession.CloseBrowser();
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

        public void WaiverSigningAsSelfActivtyRegistrationModern()
        {
            int caseId = 2074;

            //pages
            IWebtracActivitySearchPage activitySearchPage = new WebTracModernActivitySearchPage();
            IWebTracPageCommon pageCommon = new WebTracModernPageCommon();
            IWebTracProcessingPromptsandQuestions processingPrompts = new WebTracModernProcessingPromptsandQuestions();
            IWebTracTransactionComplete trasnComplete = new WebTracModernTransactionComplete();

            currentSession.CurrentUI = Session.UI.Modern;
            DoWaiverSigningAsSelfActivtyRegistration(caseId, activitySearchPage, pageCommon, processingPrompts, trasnComplete);

        }

        [TestMethod]

        public void WaiverSigningAsSelfActivtyRegistrationLegacy()
        {
            int caseId = 2075;

            //pages
            IWebtracActivitySearchPage activitySearchPage = new WebTracActivitySearchPage();
            IWebTracPageCommon pageCommon = new WebTracPageCommon();
            IWebTracProcessingPromptsandQuestions processingPrompts = new WebTracProcessingPromptsandQuestions();
            IWebTracTransactionComplete trasnComplete = new WebTracTransactionComplete();

            currentSession.CurrentUI = Session.UI.Legacy;
            DoWaiverSigningAsSelfActivtyRegistration(caseId, activitySearchPage, pageCommon, processingPrompts, trasnComplete);

        }
        private void DoWaiverSigningAsSelfActivtyRegistration(int caseId, IWebtracActivitySearchPage activitySearchPage, IWebTracPageCommon pageCommon, IWebTracProcessingPromptsandQuestions processingPrompts, IWebTracTransactionComplete trasnComplete)
        {
            


            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                ActivityInfo actInfo = new ActivityInfo();
                actInfo.ActivityCode = "ThisActivity";
                ActivitySectionInfo actSectionInfo = new ActivitySectionInfo(actInfo);
                actSectionInfo.SectionCode = "SectionCode";

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "Will";
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "wsmith";
                household.WebTracPassword = "abc";

                dbs.RunLoadTestData("WebTracTests\\WebtracWaiverTests\\WaiverSigningAsSelf");

                // actors
                WebTracAuthActions auth = new WebTracAuthActions(currentSession);
                WebtracSearchActions searchActions = new WebtracSearchActions(currentSession);
                WebtracCheckoutUIActions checkoutActions = new WebtracCheckoutUIActions(currentSession);

                currentSession.WebtracOpenStandard();
                auth.Login(household.WebTracUserName, household.WebTracPassword);
                searchActions.LoadActivitySearch();
                activitySearchPage.SetLocationFilter(DefaultDataValuesConstants.Instance.FacilityLocation);
                searchActions.DoSearch();

                ActivitySectionsInfo actualSections = activitySearchPage.GetResultsActivitySectionsDetailView();
                actualSections[0].AddToCartButton.Click();

                pageCommon.ClickAddtoCartIfPresent();

                AssertionPoint assertWaiverDisplayed = new AssertionPoint();
                assertWaiverDisplayed.Message = "Waiver segment displayed";
                assertWaiverDisplayed.Pass = processingPrompts.WaiversDisplayed;
                assertsAll.Add(assertWaiverDisplayed);

                // select adult self waiver
                processingPrompts.SelectSigningMethod(WaiverSigningMethod.WaiverSigngingMethod.SelfAdult);
                processingPrompts.SetTypedNameOfAdultSignee(household.PrimaryFullName);
                processingPrompts.Sign();
                processingPrompts.ContinueButtonClick();

                // chckout
                checkoutActions.PaymentMethod = PaymentMethods.PaymentMethod.Cash;
                checkoutActions.CheckOut(false);

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "Transaction complete displayed after signing sequence.";
                assertComplete.Pass = trasnComplete.Visible;
                assertsAll.Add(assertComplete);
                currentSession.CloseBrowser();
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

        private void DoWebtracCourtWaiverSignForSelfAdult(int caseId, IWebTracCourtSearch courtSearch, IWebTracTransactionComplete transComplete, IWebTracPageCommon webPageCommon)
        {
            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Smith";
            household.WebTracUserName = "wsmith";
            household.WebTracPassword = "abc";


            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            // actions
            WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
            WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);
            WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);

            try
            {
                dbs.RunLoadTestData(
                    "WebTracTests\\WebtracWaiverTests\\WaiverESignatureSigningParentOrGuardian");


                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);


                webSearch.LoadCourtSearch();
                FacilitiesInfo courtItems = courtSearch.GetCourtFacilitiesFromDetailPage();
                courtItems[0].ClickableOnPage.Click();
                webPageCommon.ClickAddtoCartIfPresent();
                webPageCommon.ClickContinueButtonOnAnywhere();

                // sign
                checkout.WaiverSign(WaiverSigningMethod.WaiverSigngingMethod.SelfAdult,
                    household.PrimaryFirstName + " " + household.PrimaryLastName);
                checkout.HomePhone = "8025551212";
                checkout.CheckOut(false);


                AssertionPoint assertTransComplete = new AssertionPoint();
                assertTransComplete.Message = "Transaction complete";
                assertTransComplete.Pass = transComplete.Visible;
                assertsAll.Add(assertTransComplete);

                currentSession.CloseBrowser();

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

                string screenShow = BrowserWindow.GetInstance().ScreenShot();
                if (!string.IsNullOrEmpty(screenShow))
                {
                    TestContext.AddResultFile(screenShow);
                }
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
