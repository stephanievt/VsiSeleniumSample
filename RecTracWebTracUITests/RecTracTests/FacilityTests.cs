using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracAutoHelpers;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.WebTracActions;
using Resulter;
using System;
using System.Collections.Generic;
using System.Globalization;
using RecTracWebTracSeleniumObjects;

namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class FacilityTests
    {
        private Session currentSession;
        private int runId;
        readonly TestConfig testConfig = TestConfigurator.GetConfig;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestMethod]
        public void BasicCourtRegistration()
        {

            int caseId = 4151;

            // data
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

            string profile = "Default Super Grid Court";

            // actions
            SuperGridUIActions superGridActions = new SuperGridUIActions();
            HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {


                dbs.RunLoadTestData("FacilityTests\\BasicCourtRegistration");

                currentSession.RecTracOpenStandard();
                superGridActions.Navigate();

                superGridActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                superGridActions.SelectProfile(profile);
                SuperGridPage.Instance.CreateEvent();

                SuperGridPage.Instance.EventDetailsSetStartDate(DateTime.Today.AddDays(1));
                SuperGridPage.Instance.EventDetailsStartTime("08:00 am");
                SuperGridPage.Instance.EventDetailsSetEndDate(DateTime.Today.AddDays(1));
                SuperGridPage.Instance.EventDetailsEndTime("09:00 am");
                SuperGridPage.Instance.AddToCartButtonClick();
                SuperGridPage.Instance.SetMemberDetails(household, true);
                SuperGridPage.Instance.MemberDetailsProcessandFinishClick();
                new ModuleCommon().CloseActiveTabEntire();


                hsInq.Navigate();
                hsInq.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadCourtHistory();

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

        [TestMethod]
        public void GlobalSalesContracttabdisplaysDescription()
        {
            int caseId = 1890;

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Smith";
            household.PrimaryFirstName = "Sondra";

            string billText = "ThisInstallmentBillingCode Description";

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);

            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesContractsActions gsContractsActions = new GlobalSalesContractsActions();

            dbs.RunLoadTestData("FacilityTests\\FacilityPatternInstallmentBilling");

            currentSession.RecTracOpenStandard();
            gsActions.Navigate();
            gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
            gsContractsActions.SelectContract("ThisContract");


            AssertionPoint assertTextCorrect = new AssertionPoint();
            assertTextCorrect.Message = "The text is correct in the billing template field";
            assertTextCorrect.Pass = GlobalSalesContractsPage.Instance.BillingTemplateText == billText;
            assertsAll.Add(assertTextCorrect);

            currentSession.RecTracCloseStandard();
            dbs.RunRemoveTestData();
            assertsAll.WriteRestultsContext();
            assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
            Assert.IsTrue(assertsAll.Pass, assertsAll.ToString());
        }

        [TestMethod]
        public void FacilityPatternInstallmentBilling()
        {
            int caseId = 1614;

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Smith";
            household.PrimaryFirstName = "Sondra";

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityCode = "LargeGym";

            DateTime beginDate = new DateTime(2031, 5, 1);
            DateTime endDate = new DateTime(2031, 7, 29);
            string weekDay = "Thursday";

            string contractCode = "ThisContract";

            int cartCount = 13;

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesContractsActions gsContractsActions = new GlobalSalesContractsActions();
            GlobalSalesFacilityUIActions gsFacilityActions = new GlobalSalesFacilityUIActions();
            

            dbs.RunLoadTestData("FacilityTests\\FacilityPatternInstallmentBilling");

            currentSession.RecTracOpenStandard();
            gsActions.Navigate();
            gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
            gsContractsActions.SelectContract(contractCode);
            
            gsFacilityActions.SelectItem(facility.FacilityCode);
            gsFacilityActions.AddWeeklyPatternItemToCart(weekDay, beginDate, endDate);


            RecTracCartItems cartItems = GlobalSalesCart.Instance.AllCartItems;
            AssertionPoint assertCartCount = new AssertionPoint();
            assertCartCount.Message = "The number of items in the cart is correct.";
            assertCartCount.Pass = cartItems.Count == cartCount;
            assertsAll.Add(assertCartCount);


            DialogInformation dlgInfo = new DialogInformation();
            if (dlgInfo.Displayed)
            {
                dlgInfo.CloseDialogByCloseButton();
            }

            gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
            gsActions.CompleteSale();
            
            gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
            gsContractsActions.SelectContract(contractCode);

            AssertionPoint assertContractTabCount = new AssertionPoint();
            assertContractTabCount.Message = "Count is correct on contracts tab";
            assertContractTabCount.Pass = GlobalSalesContractsPage.Instance.DataTableBody.RowCount == cartCount;
            assertsAll.Add(assertContractTabCount);

            currentSession.RecTracCloseStandard();
            dbs.RunRemoveTestData();
            assertsAll.WriteRestultsContext();
            assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
            Assert.IsTrue(assertsAll.Pass, assertsAll.ToString());
        }

        [TestMethod]
        public void LockerInstallmentBilling()
        {
            int caseId = 2725;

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
            expectedLocker.TotalFees = "$ 35.00";

            // expected bills
            InstallmentBillsInfo expectedBills = InstallmentBillsInfo.CreateStandardMonthlyBillSet(15, "monthly fee", "Unbilled", "LK", 75, 12);


            //actions
            WebTracAuthActions authActions = new WebTracAuthActions(currentSession);
            WebtracSearchActions searchActions = new WebtracSearchActions(currentSession);
            WebtracCheckoutUIActions webCheck = new WebtracCheckoutUIActions(currentSession);
            HouseholdUIActions hsActions = new HouseholdUIActions();

            //pages
            WebTracModernLockerSearch webTracLockerSearch = new WebTracModernLockerSearch();
            WebTracModernShoppingCartAndCheckout cartAndCheckout = new WebTracModernShoppingCartAndCheckout();
            WebTracModernPageCommon webtracPageCommon = new WebTracModernPageCommon();

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);

            try
            {
                dbs.RunLoadTestData("FacilityTests\\LockerInstallmentBilling");

                //this test uses WebTrac to perform the sale and checks installment billing in RecTrac
                currentSession.CurrentUI = Session.UI.Modern;
                currentSession.WebtracOpenStandard();
                authActions.Login(household.WebTracUserName, household.WebTracPassword, false);

                searchActions.LoadLockerSearch();
                LockersInfo lockersOnPage = webTracLockerSearch.GetLockersOnDetailPage();

                lockersOnPage[0].ClickableOnPage.Click();
                webtracPageCommon.ClickContinueButtonOnAnywhere();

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
                currentSession.CloseBrowser();

                currentSession.RecTracOpenStandard();
                hsActions.Navigate();
                hsActions.SelectHousehold(household.PrimaryLastName);
                ModuleHouseholdManagement modHousehold = new ModuleHouseholdManagement();
                modHousehold.InstallmentBillingUpdateClick();

                AssertionPoint assertCount = new AssertionPoint();
                assertCount.Message = "Bill count is correct";
                assertCount.Pass = ModuleInstallmentBillingUpdate.Instance.DataTable.RowCount == 12;
                assertsAll.Add(assertCount);

                InstallmentBillsInfo bills = ModuleInstallmentBillingUpdate.Instance.GetInstallmentBillsFromPage();

                AssertionPoint assertEqual = new AssertionPoint();
                assertEqual.Message = "Bills match expected result";
                assertEqual.Pass = bills.Equals(expectedBills);
                assertsAll.Add(assertEqual);

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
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
                Assert.Fail(e.Message);

            }
        }

        [TestMethod]
        public void FacilityBasicInstallmentBilling()
        {
            int caseId = 2723;

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityCode = "ThisFacility";
            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Smith";
            string expectedTotalAmount = "$ 75.00";

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            dbs.RunLoadTestData("FacilityTests\\FacilityBasicInstallmentBilling");

            // expected bills
            InstallmentBillsInfo expectedBills = InstallmentBillsInfo.CreateStandardMonthlyBillSet(15, "Monthly Fee", "Unbilled", "FR", 35, 11);

            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesFacilityUIActions gsFacility = new GlobalSalesFacilityUIActions();
            HouseholdUIActions hsActions = new HouseholdUIActions();

            currentSession.CurrentUI = Session.UI.Modern;

            currentSession.RecTracOpenStandard();
            gsActions.Navigate();
            gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
            gsFacility.AddFacilityToCart(facility.FacilityCode, DateTime.Today, DateTime.Today.AddMonths(11), "08:00 am", "09:00 am", 1);

            AssertionPoint assertFee = new AssertionPoint();
            assertFee.Message = "Initiation fee is correct in cart.";
            assertFee.Pass = GlobalSalesCart.Instance.TotalAmount == expectedTotalAmount;
            assertsAll.Add(assertFee);

            gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
            gsActions.CompleteSale();
            new ModuleCommon().CloseActiveTabEntire();

            hsActions.Navigate();
            hsActions.SelectHousehold(household.PrimaryLastName);
            ModuleHouseholdManagement modHousehold = new ModuleHouseholdManagement();
            modHousehold.InstallmentBillingUpdateClick();

            AssertionPoint assertCount = new AssertionPoint();
            assertCount.Message = "Bill count is correct";
            assertCount.Pass = ModuleInstallmentBillingUpdate.Instance.DataTable.RowCount == 11;
            assertsAll.Add(assertCount);

            InstallmentBillsInfo bills = ModuleInstallmentBillingUpdate.Instance.GetInstallmentBillsFromPage();

            AssertionPoint assertEqual = new AssertionPoint();
            assertEqual.Message = "Bills match expected result";
            assertEqual.Pass = bills.Equals(expectedBills);
            assertsAll.Add(assertEqual);
            currentSession.RecTracCloseStandard();
            dbs.RunRemoveTestData();
            assertsAll.WriteRestultsContext();
            assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
            Assert.IsTrue(assertsAll.Pass, assertsAll.ToString());
        }

        [TestMethod]
        public void FacilityStatuses()
        {
            int caseId = 2299;

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "This";
            household.PrimaryLastName = "Household";

            FacilityInfo facilityActive = new FacilityInfo();
            facilityActive.FacilityCode = "ActiveFacility";
            FacilityInfo facilityInactive = new FacilityInfo();
            facilityInactive.FacilityCode = "InactiveFacility";
            FacilityInfo facilityDeleted = new FacilityInfo();
            facilityDeleted.FacilityCode = "FacilityDeleted";
            FacilityInfo facilityDefault = new FacilityInfo();
            facilityDefault.FacilityCode = "FacilityDefault";

            string dataFolder = "FacilityTests\\FacilityStatuses";
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            
            
            // actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesFacilityUIActions gsFacilityActions = new GlobalSalesFacilityUIActions();

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData(dataFolder);
                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsFacilityActions.SelectItem(facilityActive.FacilityCode);
                gsFacilityActions.AddSelectedItemToCart();
                RecTracCartItems allCartItems = GlobalSalesCart.Instance.AllCartItems;
                AssertionPoint assertInCart = new AssertionPoint();
                assertInCart.Message = "Facility is in cart.";
                assertInCart.Pass = allCartItems[0].Description.StartsWith("ActiveFacility short desc on");
                assertsAll.Add(assertInCart);
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                AssertionPoint assertInactiveNotPresent = new AssertionPoint();
                assertInactiveNotPresent.Message = "Inactive facility not present.";
                assertInactiveNotPresent.Pass = !gsFacilityActions.FacilityExists(facilityInactive);
                assertsAll.Add(assertInactiveNotPresent);

                AssertionPoint assertDeletedNotPresent = new AssertionPoint();
                assertDeletedNotPresent.Message = "Deleted facility not present.";
                assertDeletedNotPresent.Pass = !gsFacilityActions.FacilityExists(facilityDeleted);
                assertsAll.Add(assertDeletedNotPresent);

                AssertionPoint assertDefaultNotPresent = new AssertionPoint();
                assertDefaultNotPresent.Message = "Default facility not present.";
                assertDefaultNotPresent.Pass = !gsFacilityActions.FacilityExists(facilityDefault);
                assertsAll.Add(assertDeletedNotPresent);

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


        [TestMethod]

        public void BasicFacilityReservationGlobalSalesFacility()
        {
            int caseId = 88;
            // household 
            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Goulet";
            household.PrimaryFirstName = "Robert";

            FacilityInfo facility = new FacilityInfo(); // default values from existing db

            AssertionPoint assertion = new AssertionPoint();

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            string dataFolder = "FacilityTests\\BasicFacilityReservationGlobalSalesFacility6826038";
            dbs.RunLoadTestData(dataFolder);
            // only one assertion point but use collection for test rail integrator
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {

                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                
                gsActions.AddFacilityToCart(facility);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions hsInqActions = new HouseholdInquiryUIActions();
                hsInqActions.Navigate();
                hsInqActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqActions.LoadFacilityHistory();

                
                assertion.Short = "Reserved facility found in inquiry.";
                assertion.Message = assertion.Short;
                assertion.Pass = InquiryModuleHouseholdFacility.Instance.IsExists(facility);


                TestContext.WriteLine(assertion.Message + ": " + assertion.Pass.ToString());
                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();


                
                assertsAll.Add(assertion);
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

        //TESTRAIL C84
        public void FacilityBasicFees()
        {
            int caseId = 84;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            try
            {
                
                dbs.RunLoadTestData("FacilityTests\\FacilityBasicFees");

                

                string totalAmountExpectedValue = "$ 10.00";

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "One";

                FacilityInfo facility = new FacilityInfo();


                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.AddFacilityToCart(facility);

                // assert total amount and total due
                AssertionPoint assertTotalAmountInCart = new AssertionPoint();
                assertTotalAmountInCart.Short = "Total amount in cart is correct.";
                assertTotalAmountInCart.Pass = GlobalSalesCart.Instance.TotalAmount == totalAmountExpectedValue;
                assertsAll.Add(assertTotalAmountInCart);
                AssertionPoint assertTotalDueInCart = new AssertionPoint();
                assertTotalDueInCart.Short = "Total due in cart is correct.";
                assertTotalDueInCart.Pass = GlobalSalesCart.Instance.TotalAmount == totalAmountExpectedValue;
                assertsAll.Add(assertTotalDueInCart);

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions hsInqAction = new HouseholdInquiryUIActions();
                hsInqAction.Navigate();
                hsInqAction.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqAction.LoadFacilityHistory();

                AssertionPoint assertFee = new AssertionPoint();
                assertFee.Short = "Fee in inquiry is correct.";
                assertFee.Pass = InquiryModuleFacility.Instance.GetFirstFee() == totalAmountExpectedValue;
                assertsAll.Add(assertFee);

                dbs.RunRemoveTestData();
                currentSession.RecTracCloseStandard();
                assertsAll.WriteRestultsContext();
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

        [TestMethod]

        public void FacilityInquiry()
        {
            int caseId = 2281;
            string navString = "Facility Inquiry";

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Someone";
            household.PrimaryLastName = "Else";

            try
            {
                dbs.RunLoadTestData("FacilityTests\\FacilityInquiry");

                currentSession.RecTracOpenStandard();
                PageHome.Instance.Navigate(navString);

                // Facility exists in grid
                AssertionPoint assertDefaultFacPresent = new AssertionPoint();
                assertDefaultFacPresent.Message = "Facility is present in inquiry grid";
                assertDefaultFacPresent.Pass =
                    InquiryModuleFacility.Instance.Exists(DefaultDataValuesConstants.Instance.FacilityCode);
                assertsAll.Add(assertDefaultFacPresent);

                // check detail
                InquiryModuleFacility.Instance.DataTable.SelectRow(1);
                new ModuleCommon().DetailButtonClick();
                ModalPanel modUpdateFacility =
                    new ModalPanel("dialog-screen-frfacilityinquiry_buttonview", "Facility Update", true);
                
                AssertionPoint assertUpdateDisplayed = new AssertionPoint();
                assertUpdateDisplayed.Message = "Update panel displayed.";
                assertUpdateDisplayed.Pass = modUpdateFacility.Visible;
                assertsAll.Add(assertUpdateDisplayed);
                modUpdateFacility.CloseButtonClick();

                // check history
                InquiryModuleFacility.Instance.HistoryButtonClick();
                InquiryModuleFacilityHistoryDetail.Instance.SetFirstNameFilter(household.PrimaryFirstName);
                InquiryModuleFacilityHistoryDetail.Instance.SetLastNameFilter(household.PrimaryLastName);
                AssertionPoint assertHistory = new AssertionPoint();
                assertHistory.Message = "Expected history record found.";
                assertHistory.Pass = InquiryModuleFacilityHistoryDetail.Instance.DataTable.RowCount > 0;
                assertsAll.Add(assertHistory);
                new ModuleCommon().BackButtonClick();


                // check all history
                InquiryModuleFacility.Instance.AllHistoryButtonClick();
                InquiryModuleFacilityHistoryDetail.Instance.SetFirstNameFilter(household.PrimaryFirstName);
                InquiryModuleFacilityHistoryDetail.Instance.SetLastNameFilter(household.PrimaryLastName);
                AssertionPoint assertAllHistory = new AssertionPoint();
                assertAllHistory.Message = "Expected history record found.";
                assertAllHistory.Pass = InquiryModuleFacilityHistoryDetail.Instance.DataTable.RowCount > 0;
                assertsAll.Add(assertAllHistory);
                new ModuleCommon().BackButtonClick();

                // check income expense button enabled.
                AssertionPoint assetInc = new AssertionPoint();
                assetInc.Message = "Income expense button enabled.";
                assetInc.Pass = InquiryModuleFacility.Instance.IncomeExpenseButtonEnabled;
                assertsAll.Add(assetInc);

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();


                assertsAll.WriteRestultsContext();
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
                Assert.Fail(e.Message);

            }
            
        }

        // TEST DATA: This is where we would document the data:
        // All data is that is necessary for this test is present in the BASE database
        // no dbsetup run is necessary
        //TESTRAIL C89
        [TestMethod]

        public void FacilityLocationInquiryBasic()
        {
            string locCode = "Fantasy Land";
            string message = "Required row(s) not selected!";
            int caseId = 89;
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            UpdatePanelFacilityLocation panelFacilityLocation = new UpdatePanelFacilityLocation();

            try
            {
                
                currentSession.RecTracOpenStandard();

                FacilityLocationUIActions facLoc = new FacilityLocationUIActions();
                facLoc.NavigateInquiry();
                
                InquiryModuleFacilityLocation.Instance.SelectLocationByFacCode(locCode);
                InquiryModuleFacilityLocation.Instance.DetailButtonClick();

                
                AssertionPoint assertFeesTabEnabled = new AssertionPoint();
                assertFeesTabEnabled.Short = "Fee tab is enabled.";
                assertFeesTabEnabled.Pass = panelFacilityLocation.FeesTabEnabled;
                assertsAll.Add(assertFeesTabEnabled);

                AssertionPoint assertRulesTabEnabled = new AssertionPoint();
                assertRulesTabEnabled.Short = "Rules tab is enabled.";
                assertRulesTabEnabled.Pass = panelFacilityLocation.RulesTabEnabled;
                assertsAll.Add(assertRulesTabEnabled);


                AssertionPoint assertQuestionsTabEnabled = new AssertionPoint();
                assertQuestionsTabEnabled.Short = "Questions tab is enabled.";
                assertQuestionsTabEnabled.Pass = panelFacilityLocation.QuestionsTabEnabled;
                assertsAll.Add(assertQuestionsTabEnabled);

                AssertionPoint assertEmailFeaturesTabEnabled = new AssertionPoint();
                assertEmailFeaturesTabEnabled.Short = "Email features tab enabled.";
                assertEmailFeaturesTabEnabled.Pass = panelFacilityLocation.EmailFeaturesTabEnabled;
                assertsAll.Add(assertEmailFeaturesTabEnabled);

                AssertionPoint assertCoreTabEnabled = new AssertionPoint();
                assertCoreTabEnabled.Short = "Core Tab Enabled.";
                assertCoreTabEnabled.Pass = panelFacilityLocation.CoreTabEnabled;
                assertsAll.Add(assertCoreTabEnabled);

                panelFacilityLocation.CloseButtonClick();

                InquiryModuleFacilityLocation.Instance.ReservationButtonClick();

                AssertionPoint assertFeeGlEnabled = new AssertionPoint();
                assertFeeGlEnabled.Short = "Fee and GL button enabled.";
                assertFeeGlEnabled.Pass = InquiryModuleFacilityLocationReservations.Instance.FeeandGlButtonEnabled;
                assertsAll.Add(assertFeeGlEnabled);

                InquiryModuleFacilityLocationReservations.Instance.FeeAndGLButtonClick();
                InquiryModuleFacilityLocationReservations.Instance.CloseMessage(message);
                InquiryModuleFacilityLocationReservations.Instance.QuestionsAnswersButtonClick();
                InquiryModuleFacilityLocationReservations.Instance.CloseMessage(message);
                InquiryModuleFacilityLocationReservations.Instance.BackButtonClick();

                currentSession.RecTracCloseStandard();

                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(true, assertsAll.ToString());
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
        ///   <para>
        /// This is a basic test of reserving a facility with setup minutes and clean up minutes. The test ensures that the time cannot then be booked for the period of the setup minutes.</para>
        ///   <para>
        ///     <strong>Pre-req Data</strong>
        ///   </para>
        ///   <para>
        /// Two households: Someone Else and Person Two</para>
        ///   <para>A facility with code DoIt with a setup minute of 15 and a clean up minute of 10.</para>
        ///   <para>
        ///     <strong>Steps</strong>
        ///   </para>
        ///   <para>Navigate to Global Sales and Select Facility. <font color="#c00000">Assert that setup minutes and clean up mininutes are present in the text boxes of the facility reservation pane.</font></para>
        ///   <para>
        ///     <font color="#000000">Complete reservation.</font>
        ///   </para>
        ///   <para>
        ///     <font color="#000000">Navigate to Global Sales and attempt to reserve for the second household in the time where setup minutes applies. </font>
        ///     <font color="#c00000">Assert that the availability conflict dialog displays.</font>
        ///   </para>
        /// TESTRAIL C85
        /// </summary>
        [TestMethod]

        public void FacilityReservationSetupandCleanupMinutes()
        {
            int caseId = 85;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            try
            {
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "Someone";
                household.PrimaryLastName = "Else";

                HouseholdInfo household2 = new HouseholdInfo();
                household2.PrimaryFirstName = "Person";
                household2.PrimaryLastName = "Two";

                FacilityInfo facility = new FacilityInfo();
                facility.FacilityCode = "DoIt";
                facility.SetupMinutes = 15;
                facility.CleanupMinutes = 10;
                facility.StartTime = "08:00 am";
                facility.EndTime = "10:00am";

                dbs.RunLoadTestData("FacilityTests\\FacilityReservationSetupandCleanupMinutes");

                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsAction = new GlobalSalesUIActions();
                gsAction.Navigate();
                gsAction.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                gsAction.SelectFacility(facility);
                AssertionPoint assertSetupTime = new AssertionPoint();
                assertSetupTime.Short = "Setup time is correct.";
                assertSetupTime.Pass = facility.SetupMinutes == GlobalSalesFacilityPage.Instance.GetSetupMinutes();
                assertsAll.Add(assertSetupTime);
                AssertionPoint assertCleanupTime = new AssertionPoint();
                assertCleanupTime.Short = "Cleanup time is correct.";
                assertCleanupTime.Pass =
                    facility.CleanupMinutes == GlobalSalesFacilityPage.Instance.GetCleanupMinutes();
                assertsAll.Add(assertCleanupTime);

                gsAction.AddFacilityToCart(facility);
                gsAction.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                // register with time = 7:30 - 8:00 which should overlap and not be allowed.
                facility.StartTime = "07:30 am";
                facility.EndTime = "08:00 am";
                gsAction = new GlobalSalesUIActions();
                gsAction.Navigate();
                gsAction.SelectHousehold(household2.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsAction.AddFacilityToCart(facility);

                DialogByTitle conflictDialog = new DialogByTitle("Availability Conflict");
                AssertionPoint assertConflict = new AssertionPoint();
                assertConflict.Short = "Conflict dialog displayed for registration during setup time.";
                assertConflict.Pass = conflictDialog.Exists;
                assertsAll.Add(assertConflict);
                conflictDialog.CancelClick();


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
        public void FacilityReservationTransfer6825962()
        {
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            string dataFolder = "FacilityTests\\FacilityReservationTransfer6825962";
            dbs.RunLoadTestData(dataFolder);
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            int caseId = 1527;

            try
            {
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Stowe";
                household.PrimaryFirstName = "Allie";

                const string facilityDesc = "Pool 2 at Fantasy Land Fitness";
                const string transactHistoryDesc = "Pool 2 at Fantasy Land Fitness (Lap pool:Fantasy Land:TestMe)";

                FacilityInfo facilityTransferTo = new FacilityInfo(); // default class and location 
                facilityTransferTo.FacilityCode = "TestMe";


                
                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                GlobalSalesPurchaseHistoryUIActions gsPurchaseHistory = new GlobalSalesPurchaseHistoryUIActions();
                gsPurchaseHistory.ChangeTransferFacilityItem(facilityDesc, facilityTransferTo);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Message = "Complete sale no error.";
                assertComplete.Pass = true;
                assertsAll.Add(assertComplete);
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();
                hsInq.Navigate();
                hsInq.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                TransactionInquiryUIActions transActInq = new TransactionInquiryUIActions();
                hsInq.LoadTransactionHistory();
                TransactHistoriesInfo histories =
                    transActInq.GetTransactionForItemDescription(transactHistoryDesc);
                AssertionPoint assert = new AssertionPoint();
                assert.Short = "Transfered facility in history.";
                assert.Message = "Transfered facility appears in history.";
                assert.Pass = histories.Histories[0].Description == transactHistoryDesc;
                assertsAll.Add(assert);
                TestContext.WriteLine(assert.Message + " : " + assert.Pass.ToString());
                
                currentSession.RecTracCloseStandard();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assert.Pass, assert.Short);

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
        public void FacilityReservationWithInternalHousehold()
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            dbs.RunRemoveTestData(); // no test data is needed except base. If another test's remove does not work, the facility may not be available

            int caseId = 2288;

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityClassification = "Lap pool";
            facility.FacilityLocation = "Fantasy Land";
            facility.FacilityCode = "Fantasy Land Fitness Pool Two";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Internal";
            household.PrimaryLastName = "ZZZInternalHousehold";

            try
            {

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();


                currentSession.RecTracOpenStandard();
                gsActions.Navigate();

                GlobalSalesPageMain.Instance.SetInternalHousehold();
                gsActions.AddFacilityToCart(facility);

                RecTracCartItems cartActual = GlobalSalesCart.Instance.AllCartItems;
                AssertionPoint assertCartName = new AssertionPoint();
                assertCartName.Message = "Name is correct in cart";
                assertCartName.Pass = cartActual[0].FirstName == household.PrimaryFirstName;
                assertsAll.Add(assertCartName);

                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                PageHome.Instance.Navigate("Facility Inquiry");
                InquiryModuleFacility.Instance.SelectFacility(facility.FacilityCode);
                InquiryModuleFacility.Instance.HistoryButtonClick();
                InquiryModuleFacilityHistoryDetail.Instance.SetFirstNameFilter(household.PrimaryFirstName);
                InquiryModuleFacilityHistoryDetail.Instance.SetLastNameFilter(household.PrimaryLastName);
                AssertionPoint assertInHistory = new AssertionPoint();
                assertInHistory.Message = "Item correct in history";
                assertInHistory.Pass = InquiryModuleFacilityHistoryDetail.Instance.DataTable.RowCount == 1;
                assertsAll.Add(assertInHistory);

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass, assertsAll.ToString());
            }

            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                Assert.Fail(assertsAll.ToString());
            }catch (Exception e)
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

        //TESTRAIL C86
        public void FacilityTransferBasic()
        {
            int caseId = 86;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            try
            {
                string facilityDesc = "Pool 2 at Fantasy Land Fitness";
                HouseholdInfo hs = new HouseholdInfo();
                hs.PrimaryLastName = "Stowe";

                FacilityInfo facFormer = new FacilityInfo();

                FacilityInfo facNew = new FacilityInfo();
                facNew.FacilityCode = "FacilityXFerTest";

                
                dbs.RunLoadTestData("FacilityTests\\FacilityTransfer6281345");

                currentSession.RecTracOpenStandard();
                HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();
                hsInq.Navigate();
                hsInq.SelectHousehold(hs.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadFacilityHistory();
                AssertionPoint assertTransferFrom = new AssertionPoint();
                assertTransferFrom.Short = "Facility reservation to transfer FROM exists in inquiry";
                assertTransferFrom.Pass = InquiryModuleHouseholdFacility.Instance.IsExists(facFormer);
                assertsAll.Add(assertTransferFrom);
                new ModuleCommon().CloseActiveTabEntire();


                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(hs.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                GlobalSalesPurchaseHistoryUIActions gsPurch = new GlobalSalesPurchaseHistoryUIActions();
                gsPurch.ChangeTransferFacilityItem(facilityDesc, facNew);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteRefundFromCart();
                new ModuleCommon().CloseActiveTabEntire();

                hsInq.Navigate();
                hsInq.SelectHousehold(hs.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadFacilityHistory();
                AssertionPoint assertTransferTo = new AssertionPoint();
                assertTransferTo.Short = "Facility reservation to transfer TO exists in inquiry";
                assertTransferTo.Pass = InquiryModuleHouseholdFacility.Instance.IsExists(facNew);
                assertsAll.Add(assertTransferTo);
                AssertionPoint assertFormerNotPresent = new AssertionPoint();
                assertFormerNotPresent.Short = "Transfered FROM not in inquiry list.";
                assertFormerNotPresent.Pass = !InquiryModuleHouseholdFacility.Instance.IsExists(facFormer);
                if (!assertFormerNotPresent.Pass)
                {
                    string shot = BrowserWindow.GetInstance().ScreenShot();
                    TestContext.AddResultFile(shot);
                }
                assertsAll.Add(assertFormerNotPresent);

                assertsAll.Add(assertTransferTo);
                new ModuleCommon().CloseActiveTabEntire();
                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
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

        [TestMethod]

        public void FacilityUpdateFeesDecreaseAmount()
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityClassification = "Lap pool";
            facility.FacilityLocation = "Fantasy Land";
            facility.FacilityCode = "TestMe";
            facility.Description = "TestMe short";

            string existingFee = "25.00";
            string newFee = "20.00";
            string cartFee = "$ 20.00";
            string cartDue = "$ -5.00";
            string historyExistingFee = "$ 25.00";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Else";
            household.PrimaryFirstName = "Someone";

            int caseId = 1620;

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            try
            {

                dbs.RunLoadTestData("FacilityTests\\FacilityUpdateFeesIncreaseAmount"); // same data as increase fee

                // navigate to global sales
                currentSession.RecTracOpenStandard();
                GlobalSalesUIActions gs = new GlobalSalesUIActions();
                gs.Navigate();
                gs.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                GlobalSalesPurchaseHistoryUIActions gsHist = new GlobalSalesPurchaseHistoryUIActions();
                gsHist.SeelectItemByDescription(facility.Description);
                gsHist.UpdateFees();

                UpdatePanelFeeProcessingPrompt feePrompt = new UpdatePanelFeeProcessingPrompt("dialog-screen", "Fees");
                AssertionPoint assertFeeInPrompt = new AssertionPoint();
                assertFeeInPrompt.Message = "Fee in prompt is correct before change.";
                assertFeeInPrompt.Pass = feePrompt.FirstFeeValue == existingFee;
                assertsAll.Add(assertFeeInPrompt);

                feePrompt.SetFirstFeeAmount(newFee);
                feePrompt.ContinueClick();
                AssertionPoint assertTotalAmountInCart = new AssertionPoint();
                assertTotalAmountInCart.Message = "Total amount in cart is correct. Where cart amount is " + GlobalSalesCart.Instance.TotalAmount;
                assertTotalAmountInCart.Pass = GlobalSalesCart.Instance.TotalAmount == cartFee;
                assertsAll.Add(assertTotalAmountInCart);

                AssertionPoint assertTotalDue = new AssertionPoint();
                assertTotalDue.Message = "Total Due in cart is correct. Where amount is " + GlobalSalesCart.Instance.TotalDue;
                assertTotalDue.Pass = GlobalSalesCart.Instance.TotalDue == cartDue;
                assertsAll.Add(assertTotalDue);
                gs.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gs.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();
                hsInq.Navigate();
                hsInq.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadTransactionHistory();
                TransactHistoriesInfo hist = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();

                AssertionPoint assertInqOne = new AssertionPoint();
                assertInqOne.Message = "First Purchase is correct.";
                assertInqOne.Pass = hist[0].Transaction == "Purchase" && hist[0].Fee == historyExistingFee;
                assertsAll.Add(assertInqOne);

                AssertionPoint assertInqTwo = new AssertionPoint();
                assertInqTwo.Message = "Changed fee is correct";
                assertInqTwo.Pass = hist[2].Transaction == "Fee Update" && hist[2].Fee == cartDue;
                assertsAll.Add(assertInqTwo);

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                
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

        public void FacilityUpdateFeesIncreaseAmount()
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityClassification = "Lap pool";
            facility.FacilityLocation = "Fantasy Land";
            facility.FacilityCode = "TestMe";
            facility.Description = "TestMe short";

            string existingFee = "25.00";
            string newFee = "30.00";
            string cartFee = "$ 30.00";
            string cartDue = "$ 5.00";
            string historyExistingFee = "$ 25.00";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Else";
            household.PrimaryFirstName = "Someone";

            int caseId = 1619;

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            dbs.RunLoadTestData("FacilityTests\\FacilityUpdateFeesIncreaseAmount");
            try
            {
                // navigate to global sales
                currentSession.RecTracOpenStandard();
                GlobalSalesUIActions gs = new GlobalSalesUIActions();
                gs.Navigate();
                gs.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                GlobalSalesPurchaseHistoryUIActions gsHist = new GlobalSalesPurchaseHistoryUIActions();
                gsHist.SeelectItemByDescription(facility.Description);
                gsHist.UpdateFees();

                UpdatePanelFeeProcessingPrompt feePrompt = new UpdatePanelFeeProcessingPrompt("dialog-screen", "Fees");
                AssertionPoint assertFeeInPrompt = new AssertionPoint();
                assertFeeInPrompt.Message = "Fee in prompt is correct before change.";
                assertFeeInPrompt.Pass = feePrompt.FirstFeeValue == existingFee;
                assertsAll.Add(assertFeeInPrompt);

                feePrompt.SetFirstFeeAmount(newFee);
                feePrompt.ContinueClick();

                AssertionPoint assertTotalAmountInCart = new AssertionPoint();
                assertTotalAmountInCart.Message = "Total amount in cart is correct.";
                assertTotalAmountInCart.Pass = GlobalSalesCart.Instance.TotalAmount == cartFee;
                assertsAll.Add(assertTotalAmountInCart);

                AssertionPoint assertTotalDue = new AssertionPoint();
                assertTotalDue.Message = "Total Due in cart is correct.";
                assertTotalDue.Pass = GlobalSalesCart.Instance.TotalDue == cartDue;
                assertsAll.Add(assertTotalDue);
                gs.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gs.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();
                hsInq.Navigate();
                hsInq.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadTransactionHistory();
                TransactHistoriesInfo hist = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();

                AssertionPoint assertInqOne = new AssertionPoint();
                assertInqOne.Message = "First Purchase is correct.";
                assertInqOne.Pass = hist[0].Transaction == "Purchase" && hist[0].Fee == historyExistingFee;
                assertsAll.Add(assertInqOne);

                AssertionPoint assertInqTwo = new AssertionPoint();
                assertInqTwo.Message = "Changed fee is correct";
                assertInqTwo.Pass = hist[2].Transaction == "Fee Update" && hist[2].Fee == cartDue;
                assertsAll.Add(assertInqTwo);

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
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
        ///   <para>
        ///     <strong>Data</strong>:</para>
        ///   <para>Household: Jane Doe</para>
        ///   <para>
        ///     <strong>Test:</strong>
        ///   </para>
        ///   <para>Create a weekly facility pattern reservation from global sales and check if the application is doing the right thing.</para>
        ///   <para></para>
        /// </summary>
        [TestMethod]

        public void WeeklyFacilityPatternReservation6281346()
        {
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            string dataFolder = "FacilityTests\\WeeklyFacilityPatternReservation6281346";
            dbs.RunLoadTestData(dataFolder);
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            int caseId = 1896;

            try
            {
                

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Doe";
                household.PrimaryFirstName = "Jane";

                DateTime beginDate = DateTime.Today;
                DateTime endDate = DateTime.Today.AddDays(21);
                string weekday = DateTime.Today.DayOfWeek.ToString();
                const string facilityDesc = "Fantasy Land Fitness Pool Two";
                List<DateTime> expectedDates = new List<DateTime>();
                for (int i = 0; i < 22; i++)
                {
                    if (DateTime.Today.AddDays(i).DayOfWeek.ToString() == weekday)
                    {
                        expectedDates.Add(DateTime.Today.AddDays(i));
                    }
                }

                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                GlobalSalesFacilityUIActions gsFacility = new GlobalSalesFacilityUIActions();
                gsFacility.SelectItem(facilityDesc);
                gsFacility.AddWeeklyPatternItemToCart(weekday, beginDate, endDate);

                RecTracCartItems actualInCart = GlobalSalesCart.Instance.AllCartItemsWithBeginDateFromOptions;
                bool itemDatesMatch = true;
                for (int i = 0; i < expectedDates.Count; i++)
                {
                    if (expectedDates[i] != actualInCart[i].BeginDate)
                    {
                        itemDatesMatch = false;
                    }
                }

                AssertionPoint assertEvent = new AssertionPoint();
                assertEvent.Short = "The reservations were created for every " + weekday + ", from date " +
                                    beginDate.ToString("d", DateTimeFormatInfo.InvariantInfo) + " to date " +
                                    endDate.ToString("d", DateTimeFormatInfo.InvariantInfo) + ".";
                assertEvent.Pass = itemDatesMatch;
                assertsAll.Add(assertEvent);

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
                GlobalSalesPurchaseHistoryUIActions gsPurchaseHistory = new GlobalSalesPurchaseHistoryUIActions();
                bool correct = true;
                if (GlobalSalesPurchaseHistoryPage.Instance.DataTable.RowCount == expectedDates.Count)
                {
                    for (int i = 0; i < expectedDates.Count; i++)
                    {
                        if (!gsPurchaseHistory.ExistItemInGrid_BeginDateFilter(expectedDates[i]))
                        {
                            correct = false;
                            break;
                        }
                    }
                }
                else correct = false;

                AssertionPoint assertEvent2 = new AssertionPoint();
                assertEvent2.Short = "The reservations were made correctly.";
                assertEvent2.Pass = correct;
                assertsAll.Add(assertEvent2);

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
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
