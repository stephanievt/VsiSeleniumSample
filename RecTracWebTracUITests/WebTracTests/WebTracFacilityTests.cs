using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resulter;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;
using RecTracWebTracSeleniumObjects.WebTracActions;


namespace RecTracWebTracUITests.WebTracTests
{
    [TestClass]
    public class WebTracFacilityTests
    {

        //TestRail run id
        private int runId;

        public TestContext TestContext { get; set; }
        private IWebTracPageCommon webPageCommon;

        private Session currentSession;
        private IWebTracFacilitySearch webTracFacilitySearch;
        private IWebTracTransactionComplete webTracTransactionCompletePage;
        private IWebTracProcessingPromptsandQuestions webTracProcessingPromptsPage;
        private IWebTracCourtSearch courtSearchPage;
        private IWebTracLockerSearch webTracLockerSearch;
        private IWebtracShoppingCartAndCheckout cartAndCheckout;
        private IWebTracTransactionComplete transactionComplete;



        TestConfig testConfig = TestConfigurator.GetConfig;

        [TestInitialize]
        public void ClassInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestMethod]

        public void LockerWebTracBasicReservationModern()
        {
            int caseId = 1640;
            // pages
            webTracLockerSearch = new WebTracModernLockerSearch();
            cartAndCheckout = new WebTracModernShoppingCartAndCheckout();
            transactionComplete = new WebTracModernTransactionComplete();

            currentSession = new Session(testConfig);
            currentSession.CurrentUI = Session.UI.Modern;

            DoLockerWebTracBasicReservation(caseId);

        }


        [TestMethod]

        public void WebtracLockercBasicReservationLegacy()
        {
            int caseId = 1641;
            // pages
            webTracLockerSearch = new WebTracLockerSearchPage();
            cartAndCheckout = new WebtracShoppingCartAndCheckout();
            transactionComplete = new WebTracTransactionComplete();

            currentSession = new Session(testConfig);
            currentSession.CurrentUI = Session.UI.Modern;

            DoLockerWebTracBasicReservation(caseId);

        }
        private void DoLockerWebTracBasicReservation(int caseId)
        {

            //Assertion POints container
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);


            try
            {

                // Data holders
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "Hershel";
                household.PrimaryLastName = "Walker";
                household.WebTracPassword = "abc";
                household.WebTracUserName = "hwalker";

                LockerInfo expectedLocker = new LockerInfo();
                expectedLocker.LockerRoom = "ThisLockerRoom";
                expectedLocker.LockerCode = "101 Upper";
                expectedLocker.ShortDescription = "ThisLockerRoom short";
                expectedLocker.LongDescription = "ThisLockerRoom long";
                expectedLocker.TotalFees = "$ 45.00";

                //actions
                WebTracAuthActions authActions = new WebTracAuthActions(currentSession);
                WebtracSearchActions searchActions = new WebtracSearchActions(currentSession);
                WebtracCheckoutUIActions webCheck = new WebtracCheckoutUIActions(currentSession);


                dbs.RunLoadTestData("WebTracTests\\WebTracFacilityTests\\WebTracBasicLockerReservation");

                currentSession.WebtracOpenStandard();
                authActions.Login(household.WebTracUserName, household.WebTracPassword, false);

                searchActions.LoadLockerSearch();
                LockersInfo lockersOnPage = webTracLockerSearch.GetLockersOnDetailPage();

                // assert expected locker in list
                AssertionPoint assertLockerPresent = new AssertionPoint();
                assertLockerPresent.Short = "Expected locker is present in search.";
                assertLockerPresent.Pass = lockersOnPage.Exists(expectedLocker);
                assertsAll.Add(assertLockerPresent);


                lockersOnPage[0].ClickableOnPage.Click();

                // assert item in cart
                CartItems cartItems = cartAndCheckout.ItemsOnPage();
                AssertionPoint assertCartCorrect = new AssertionPoint();
                assertCartCorrect.Short = "Locker is correct in cart, including fee.";
                assertCartCorrect.Pass = cartItems[0].Name == household.PrimaryFirstName &&
                                         cartItems[0].Description.Contains(expectedLocker.ShortDescription) &&
                                         cartItems[0].TotalFees == expectedLocker.TotalFees;

                assertsAll.Add(assertCartCorrect);

                // finish transaction
                webCheck.CheckOut(false);


                // assert transaction complete page
                AssertionPoint assertTransactionComplete = new AssertionPoint();
                assertTransactionComplete.Short = "Transaction complete page displayed.";
                assertTransactionComplete.Pass = transactionComplete.Visible;
                assertsAll.Add(assertTransactionComplete);

                // close webtrac
                currentSession.CloseBrowser();

                // Go to househehold inq and confirm locker
                currentSession.RecTracOpenStandard();
                HouseholdInquiryUIActions householdInquiryAction = new HouseholdInquiryUIActions();
                householdInquiryAction.Navigate();
                householdInquiryAction.SelectHousehold(household.PrimaryLastName,
                    HouseholdInfo.LookupType.HouseholdLastName);
                householdInquiryAction.LoadLockerHistory();

                // assert expected locker is present.
                AssertionPoint asserLockerPresentInq = new AssertionPoint();
                asserLockerPresentInq.Short = "Locker registered appears in inq.";
                asserLockerPresentInq.Pass = InquiryModuleHouseholdLocker.Instance.Exists(expectedLocker);
                assertsAll.Add(asserLockerPresentInq);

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

        public void WebtracCourtBasicRegistrationModern()
        {
            int caseId = 1537;
            currentSession.CurrentUI = Session.UI.Modern;

            // pages 
            courtSearchPage = new WebTracModernCourtSearch();
            webPageCommon = new WebTracModernPageCommon();
            webTracTransactionCompletePage = new WebTracModernTransactionComplete();
            DoBasicCourtRegistration(caseId);
        }

        [TestMethod]

        public void WebtracFacilityStatusesModernUI()
        {
            int caseId = 2300;

            currentSession.CurrentUI = Session.UI.Modern;
            // pages
            webPageCommon = new WebTracModernPageCommon();
            webTracFacilitySearch = new WebTracModernFacilitySearch();
            webTracProcessingPromptsPage = new WebTracModernProcessingPromptsandQuestions();
            webTracTransactionCompletePage = new WebTracModernTransactionComplete();

            DoWebtracFacilityStatuses(caseId);

        }

        [TestMethod]

        public void WebtracFacilityStatusesLegacyUI()
        {
            int caseId = 2301;

            currentSession.CurrentUI = Session.UI.Legacy;
            // pages
            webPageCommon = new WebTracPageCommon();
            webTracFacilitySearch = new WebTracFacilitySearch();
            webTracProcessingPromptsPage = new WebTracProcessingPromptsandQuestions();
            webTracTransactionCompletePage = new WebTracTransactionComplete();

            DoWebtracFacilityStatuses(caseId);

        }
        private void DoWebtracFacilityStatuses(int caseId)
        {
            

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            // actions
            WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);

            // instance data
            FacilityInfo facilityActive = new FacilityInfo();
            facilityActive.FacilityCode = "ActiveFacility";
            facilityActive.Description = "ActiveFacility short desc";
            FacilityInfo facilityInactive = new FacilityInfo();
            facilityInactive.FacilityCode = "InactiveFacility";
            facilityInactive.Description = "InactiveActivity short desc";
            FacilityInfo facilityDeleted = new FacilityInfo();
            facilityDeleted.FacilityCode = "FacilityDeleted";
            facilityDeleted.Description = "Deleted facility";
            FacilityInfo facilityDefault = new FacilityInfo();
            facilityDefault.FacilityCode = "FacilityDefault";
            facilityDefault.Description = "Default facility";


            string dataFolder = "FacilityTests\\FacilityStatuses";
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            dbs.RunLoadTestData(dataFolder);
            currentSession.DoDelayForTimerPoll();

            
            currentSession.WebtracOpenStandard();
            webSearch.LoadFacilitySearch();
            FacilitiesInfo actualFacilities = webTracFacilitySearch.GetFacilitiesFromList();

            AssertionPoint assertActivePresent = new AssertionPoint();
            assertActivePresent.Message = "Active facility is present.";
            assertActivePresent.Pass = actualFacilities.FacilityExistsByShortDesc(facilityActive);
            assertsAll.Add(assertActivePresent);

            AssertionPoint assertInactiveNotPresent = new AssertionPoint();
            assertInactiveNotPresent.Message = "Inactive facility is not present.";
            assertInactiveNotPresent.Pass = !actualFacilities.FacilityExistsByShortDesc(facilityInactive);
            assertsAll.Add(assertInactiveNotPresent);

            AssertionPoint assertDefaultNotPresent = new AssertionPoint();
            assertDefaultNotPresent.Message = "Default facility is not present.";
            assertDefaultNotPresent.Pass = !actualFacilities.FacilityExistsByShortDesc(facilityDefault);
            assertsAll.Add(assertDefaultNotPresent);

            AssertionPoint assertDeletedNotPresent = new AssertionPoint();
            assertDeletedNotPresent.Message = "Deleted facility is not present.";
            assertDeletedNotPresent.Pass = !actualFacilities.FacilityExistsByShortDesc(facilityDeleted);
            assertsAll.Add(assertDeletedNotPresent);

            currentSession.CloseBrowser();
            dbs.RunRemoveTestData();
            assertsAll.WriteRestultsContext();

            assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
            Assert.IsTrue(assertsAll.Pass);


        }
        [TestMethod]

        public void WebtracCourtBasicRegistrationLegacy()
        {
            int caseId = 1538;
            currentSession.CurrentUI = Session.UI.Legacy;

            // pages 
            courtSearchPage = new WebTracCourtSearch();
            webPageCommon = new WebTracPageCommon();
            webTracTransactionCompletePage = new WebTracTransactionComplete();
            DoBasicCourtRegistration(caseId);

        }
        private void DoBasicCourtRegistration(int caseId)
        {

            
            // actions
            WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
            WebtracCheckoutUIActions webCheck = new WebtracCheckoutUIActions(currentSession);
            WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);


            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            DBSetup dbs =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            

            try
            {
                dbs.RunLoadTestData("WebTracTests\\WebTracFacilityTests\\BasicCourtRegistration");

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "This";
                household.PrimaryLastName = "Person";
                household.WebTracUserName = "tperson";
                household.WebTracPassword = "abc";


                FacilityInfo facilityCourt = new FacilityInfo();
                facilityCourt.FacilityCode = "TheCourt";
                facilityCourt.StartTime = "8:00 am";
                facilityCourt.EndTime = "8:30 am";
                facilityCourt.Description = "TheCourt short";
                facilityCourt.DateMMDDYYY = DateTime.Today.AddDays(1).ToString("MMddyyyy");

                FacilityInfo facilityBase = new FacilityInfo(); // all default values

                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword, false);


                webSearch.LoadCourtSearch();


                // assert that the expected court is present
                FacilitiesInfo actualCourtFacilitiesOnPage = courtSearchPage.GetCourtFacilitiesFromDetailPage();
                AssertionPoint assertCourtPresent = new AssertionPoint();
                assertCourtPresent.Short = "Expected court present on page.";
                assertCourtPresent.Pass = actualCourtFacilitiesOnPage.FacilityExists(facilityCourt);
                assertsAll.Add(assertCourtPresent);

                // assert that the non-court facility is not present
                AssertionPoint assertBaseFacilityNotPresent = new AssertionPoint();
                assertBaseFacilityNotPresent.Short = "Default/base (non-court) facility not present in search";
                assertBaseFacilityNotPresent.Pass = !actualCourtFacilitiesOnPage.FacilityExists(facilityBase);
                assertsAll.Add(assertBaseFacilityNotPresent);

                // do registration
                actualCourtFacilitiesOnPage[0].ClickableOnPage.Click();
                webPageCommon.ClickAddtoCartIfPresent();

                // court member selection
                webPageCommon.ClickContinueButtonOnAnywhere();

                webCheck.PaymentMethod = PaymentMethods.PaymentMethod.Cash;
                webCheck.CheckOut(false);

                AssertionPoint assertTransactComplete = new AssertionPoint();
                assertTransactComplete.Short = "Transaction complete page displayed.";
                assertTransactComplete.Pass = webTracTransactionCompletePage.Visible;
                assertsAll.Add(assertTransactComplete);


                // Close WebTrac and Open RecTrac confirm with inquiry
                currentSession.CloseBrowser();
                currentSession.RecTracOpenStandard();
                // Open Household Inquiry and load Pass Inquiry
                HouseholdInquiryUIActions householdInquiryAction = new HouseholdInquiryUIActions();
                householdInquiryAction.Navigate();
                householdInquiryAction.SelectHousehold(household.PrimaryLastName,
                    HouseholdInfo.LookupType.HouseholdLastName);
                householdInquiryAction.LoadCourtHistory();


                AssertionPoint assertInquiry = new AssertionPoint();
                assertInquiry.Short = "Court in household inquiry after purchase.";
                assertInquiry.Pass = InquiryModuleHouseholdCourt.Instance.IsExists(facilityCourt);
                assertsAll.Add(assertInquiry);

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

        /// <summary>
        /// Perform the basic facility reservation test in the modern WebTrac UI for a Card Connect payment. <see cref="WebTracBasicFacilityReservationsDoTest"/>
        /// </summary>
        [TestMethod]

        public void WebTracFacilityReservationModernWithCardConnect()
        {

            int caseId = 1542;

            currentSession.CurrentUI = Session.UI.Modern;
            webPageCommon = new WebTracModernPageCommon();
            webTracFacilitySearch = new WebTracModernFacilitySearch();
            webTracProcessingPromptsPage = new WebTracModernProcessingPromptsandQuestions();
            webTracTransactionCompletePage = new WebTracModernTransactionComplete();
            WebTracBasicFacilityReservationsDoTest(PaymentMethods.PaymentMethod.CreditCard, PaymentMethods.CreditCardType.CardConnect,  caseId);
        }

        /// Perform the basic facility reservation test in the legacy WebTrac UI for a Card Connect payment. <see cref="WebTracBasicFacilityReservationsDoTest"/>
        [TestMethod]

        public void WebtracFacilityReservationWebTracLegacyWithCardConnect()
        {
            int caseId = 1543;

            currentSession.CurrentUI = Session.UI.Legacy;
            webPageCommon = new WebTracPageCommon();
            webTracFacilitySearch = new WebTracFacilitySearch();
            webTracProcessingPromptsPage = new WebTracProcessingPromptsandQuestions();
            webTracTransactionCompletePage = new WebTracTransactionComplete();
            WebTracBasicFacilityReservationsDoTest(PaymentMethods.PaymentMethod.CreditCard, PaymentMethods.CreditCardType.CardConnect, caseId);
        }

        /// Perform the basic facility reservation test in the legacy WebTrac UI for a cash payment. <see cref="WebTracBasicFacilityReservationsDoTest"/>
        [TestMethod]

        public void WebtracFacilityBasicReservationsLegacy()
        {

            int caseId = 1540;

            currentSession.CurrentUI = Session.UI.Legacy;
            webPageCommon = new WebTracPageCommon();
            webTracFacilitySearch = new WebTracFacilitySearch();
            webTracTransactionCompletePage = new WebTracTransactionComplete();
            webTracProcessingPromptsPage = new WebTracProcessingPromptsandQuestions();

            WebTracBasicFacilityReservationsDoTest(PaymentMethods.PaymentMethod.Cash, PaymentMethods.CreditCardType.None, caseId);
        }


        /// Perform the basic facility reservation test in the modern WebTrac UI for a PayTrac payment. <see cref="WebTracBasicFacilityReservationsDoTest"/>
        [TestMethod]

        public void WebtracFacilityRegistrationcModernWithPayTrac()
        {
            int caseId = 1545;
            currentSession.CurrentUI = Session.UI.Modern;
            webPageCommon = new WebTracModernPageCommon();
            webTracFacilitySearch = new WebTracModernFacilitySearch();
            webTracProcessingPromptsPage = new WebTracModernProcessingPromptsandQuestions();
            webTracTransactionCompletePage = new WebTracModernTransactionComplete();
            WebTracBasicFacilityReservationsDoTest(PaymentMethods.PaymentMethod.CreditCard, PaymentMethods.CreditCardType.PayTrac, caseId);

        }

        /// Perform the basic facility reservation test in the legacy WebTrac UI for a PayTrac payment. <see cref="WebTracBasicFacilityReservationsDoTest"/>
        [TestMethod]

        public void WebtracFacilityRegistrationLegacyWithPayTrac()
        {
            int caseId = 1544;

            currentSession.CurrentUI = Session.UI.Legacy;
            webPageCommon = new WebTracPageCommon();
            webTracFacilitySearch = new WebTracFacilitySearch();
            webTracProcessingPromptsPage = new WebTracProcessingPromptsandQuestions();
            webTracTransactionCompletePage = new WebTracTransactionComplete();
            WebTracBasicFacilityReservationsDoTest(PaymentMethods.PaymentMethod.CreditCard, PaymentMethods.CreditCardType.PayTrac, caseId);

        }

        /// Perform the basic facility reservation test in the modern WebTrac UI for a cash payment. <see cref="WebTracBasicFacilityReservationsDoTest"/>
        [TestMethod]

        public void WebtracFacilityBasicReservationsModern()
        {
            int caseId = 1541;

            currentSession.CurrentUI = Session.UI.Modern;
            webPageCommon = new WebTracModernPageCommon();
            webTracFacilitySearch = new WebTracModernFacilitySearch();
            webTracProcessingPromptsPage = new WebTracModernProcessingPromptsandQuestions();
            webTracTransactionCompletePage = new WebTracModernTransactionComplete();
            WebTracBasicFacilityReservationsDoTest(PaymentMethods.PaymentMethod.Cash, PaymentMethods.CreditCardType.None, caseId);
        }

        /// <summary>
        ///   <para>
        /// This is the  basic facility test workhorse which is called from other tests. In the standard WebTrac framework fashion, the modern or legacy UI
        /// is set in the test by the Session object. The payment method <see cref="T:RecTracWebTracUITests.InstanceDataModel.PaymentMethods.PaymentMethod"/> is passed in as is the Credit Card type
        /// <see cref="T:RecTracWebTracUITests.InstanceDataModel.PaymentMethods.CreditCardType"/> for credit card payments.
        /// </para>
        ///   <para>
        ///     <strong>Data</strong>
        ///   </para>
        ///   <para>A household is created by DBSetup. The default facility in the base data is used. </para>
        ///   <para>
        ///     <strong>Steps</strong>
        ///   </para>
        ///   <list type="number">
        /// <item>Open WebTrac with the correct Credit Card type interface parameter.</item>
        /// <item>Login with household.</item>
        /// <item>Load facility search.</item>
        /// <item>Confirm desired facility exists in results.</item>
        /// <item>Add desired facility to the cart.</item>
        /// <item>Set phone number (to complete sale), payment method and credit card type.</item>
        /// <item>Checkout and complete sale.</item>
        /// <item>Confirm transaction complete page displayed.</item>
        /// <item>Confirm that the email confirmation label is present and visible.</item>
        ///   </list>
        /// </summary>
        /// <param name="paymentMethod">The payment method. <see cref="T:RecTracWebTracUITests.InstanceDataModel.PaymentMethods.PaymentMethod"/></param>
        /// <param name="cardType">Type of the card.<see cref="T:RecTracWebTracUITests.InstanceDataModel.PaymentMethods.CreditCardType"/></param>
        /// <param name="caseId">Case Id for Test Rail</param>
        private void WebTracBasicFacilityReservationsDoTest(PaymentMethods.PaymentMethod paymentMethod,
            PaymentMethods.CreditCardType cardType, int caseId)
        {


            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);
            
            try
            {
                
               dbs.RunLoadTestData("WebTracTests\\WebTracFacilityTests\\WebTracBasicFacilityReservations6453271");

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Doe";
                household.WebTracUserName = "jdoe";
                household.WebTracPassword = "abc";

                FacilityInfo expectedFacility = new FacilityInfo();
                // date = today
                DateTime today = DateTime.Today.AddDays(1);
                String todayString = today.ToString("MMddyyyy");


                expectedFacility.DateMMDDYYY = todayString;
                expectedFacility.Description = "Pool 2 at Fantasy Land Fitness";
                expectedFacility.FacilityCode = "Fantasy Land Fitness Pool Two";
                expectedFacility.StartTime = "8:00 am";
                expectedFacility.EndTime = "8:30 am";

                BrowserWindow.GetInstance().TestConfig = testConfig;
                if (cardType == PaymentMethods.CreditCardType.CardConnect)
                {
                    currentSession.WebTracOpenCardConnect();
                }
                else
                {
                    currentSession.WebtracOpenStandard();
                }

                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadFacilitySearch();


                FacilitiesInfo actualFacilities = webTracFacilitySearch.GetFacilitiesFromList();
                AssertionPoint assertFacility = new AssertionPoint();
                assertFacility.Short = "Desired facility exists.";
                assertFacility.Pass = expectedFacility.Equals(actualFacilities[0]);
                assertsAll.Add(assertFacility);

                actualFacilities[0].ClickableOnPage.Click();

                webPageCommon.ClickAddtoCartIfPresent();
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);
                webTracProcessingPromptsPage.ContinueButtonClick();
                checkout.HomePhone = "8025551212";
                checkout.PaymentMethod = paymentMethod;
                checkout.CreditCardType = cardType;
                checkout.CheckOut();

                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Short = "Transaction complete page displayed";
                assertComplete.Pass = webTracTransactionCompletePage.Visible;
                assertsAll.Add(assertComplete);

                AssertionPoint assertEmailConfirm = new AssertionPoint();
                assertEmailConfirm.Short = "Email confirmation label present and visible.";
                assertEmailConfirm.Pass = webTracTransactionCompletePage.EmailConfirmationLableVisible;
                assertsAll.Add(assertEmailConfirm);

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

    }


}
