using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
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
    public class RentalItemTests
    {
        private DBSetup dbs;
        private Session currentSession;

        TestConfig testConfig = TestConfigurator.GetConfig;

        private int runId;
        private int caseId;

        // pages 
        /// <summary> This is the variable that holds the instance of IWebRentalSearch which is declared with the correct implementation by the test method in question.</summary>
        private IWebTracRentalSearch webRentalSearchPage;
        /// <summary> This is the variable that holds the instance of IWebTracTransactionComplete which is declared with the correct implementation by the test method in question.</summary>
        private IWebTracTransactionComplete webTransactComplete;
        /// <summary> This is the variable that holds the instance of IWebtracShoppingCartAndCheckout which is declared with the correct implementation by the test method in question.</summary>
        private IWebtracShoppingCartAndCheckout webtracCartandCheck;

        /// <summary>
        /// Gets or sets the test context. This is used to write evidence to the test output pane.
        /// </summary>
        /// <value>The test context.</value>
        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void TestInit()
        {
            dbs =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        
        [TestMethod]
        [TestCategory("TestRailEnabled"), TestCategory("Release Candidate")]
        public void WebTracRentalSameDayReservationsModern()
        {
            caseId = 1031;
            currentSession.CurrentUI = Session.UI.Modern;
            webRentalSearchPage = new WebTracModernRentalSearch();
            webTransactComplete = new WebTracModernTransactionComplete();
            webtracCartandCheck = new WebTracModernShoppingCartAndCheckout();
            DoRentalSameDayReservations(caseId);

        }
        [TestMethod]
        [TestCategory("TestRailEnabled"), TestCategory("Release Candidate")]
        public void WebtracRentalSameDayReservationsLegacy()
        {
            caseId = 1551;
            currentSession.CurrentUI = Session.UI.Legacy;
            webRentalSearchPage = new WebTracRentalSearchPage();
            webTransactComplete = new WebTracTransactionComplete();
            webtracCartandCheck = new WebtracShoppingCartAndCheckout();
            DoRentalSameDayReservations(caseId);
        }

        private void DoRentalSameDayReservations(int caseId)
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, testConfig.TestRailUser, testConfig.TestRailPassword);

            RentalClassInfo rentalClass = new RentalClassInfo();
            rentalClass.Code = "ThisRentalClass";
            rentalClass.DefaultRentalDays = 1;
            // use time blocks of NONE is specified in test. This is the DEFAULT value for this field, and is not set specifically.
            // Timeblock already defaults to 60.
            TimeSpan defaultEndTimes = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(1));
            TimeSpan onePm = new TimeSpan(13, 0, 0);
            rentalClass.SetAllBeginTimes(onePm);
            rentalClass.SetAllEndTimes(defaultEndTimes);

            // This test requires a dynamic entry on setup of data. Instead of using DBSetup, the preconditions 
            // will be entered into RecTrac
            RentalItemInfo rentalItem = new RentalItemInfo();
            rentalItem.Code = "ThisIsARentalItem";
            rentalItem.Quantity = 10;
            rentalItem.LongDesc = rentalItem.Code + " Long Description";
            rentalItem.ShortDesc = rentalItem.Code + " Short Description";
            rentalItem.RentalClass = rentalClass;


            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "John";
            household.PrimaryLastName = "Doe";
            household.WebTracUserName = "doe";
            household.WebTracPassword = "abc";


            #region Add Prereq data
            // I am not adding the rental information with DBSetup because there are date 
            // specific things I need to control. But the household is added with DBSetup
            DBSetup dbSetup =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            dbSetup.RunLoadTestData("WebTracTests\\WebtracRentalItemTests\\WebTracRentalSameDayReservations");

            currentSession.RecTracOpenStandard();

            RentalClassUIActions rentClassAct = new RentalClassUIActions();
            rentClassAct.Navigate();
            rentClassAct.Add(rentalClass);
            ModuleCommon.CloseActiveTabEntire();

            RentalItemUIActions rentItemAct = new RentalItemUIActions();
            rentItemAct.Navigate();
            rentItemAct.Add(rentalItem);
            ModuleCommon.CloseActiveTabEntire();
            currentSession.RecTracCloseStandard();
            currentSession.DoDelayForTimerPoll();
            #endregion


            currentSession.WebtracOpenStandard();

            WebtracSearchActions searchAct = new WebtracSearchActions(currentSession);
            searchAct.LoadRentalItemSearch();
            // Set begin Date
            webRentalSearchPage.SetBeginDate(DateTime.Today);
            searchAct.DoSearch();

            // assert that the rental item page is displayed
            AssertionPoint assertItemSearchPage = new AssertionPoint();
            assertItemSearchPage.Short = "Rental item search results page displayed";
            assertItemSearchPage.Pass = webRentalSearchPage.Displayed;
            assertsAll.Add(assertItemSearchPage);

            RentalItemsInfo itemsOnPage = webRentalSearchPage.GetRentalItemsDetailView();
            AssertionPoint assertItemPresent = new AssertionPoint();
            assertItemPresent.Message = "Expected rental item is present in results.";
            assertItemPresent.Pass = itemsOnPage[0].ShortDesc.Equals(rentalItem.ShortDesc);
            assertsAll.Add(assertItemPresent);

            AssertionPoint assertAvailable = new AssertionPoint();
            assertAvailable.Message = "Desired item is available";
            assertAvailable.Pass = itemsOnPage[0].AvailabilityStatus == RentalItemInfo.Availability.Available;
            assertsAll.Add(assertAvailable);

            currentSession.CloseBrowser();

            // change class times
            currentSession.RecTracOpenStandard();
            rentClassAct.Navigate();
            defaultEndTimes = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(-2));
            rentalClass.SetAllEndTimes(defaultEndTimes);
            rentClassAct.Edit(rentalClass);
            currentSession.RecTracCloseStandard();
            currentSession.DoDelayForTimerPoll();

            currentSession.WebtracOpenStandard();
            searchAct.LoadRentalItemSearch();
            // Set begin Date
            webRentalSearchPage.SetBeginDate(DateTime.Today);
            searchAct.DoSearch();
            itemsOnPage = webRentalSearchPage.GetRentalItemsDetailView();
            AssertionPoint assertAvailableTwo = new AssertionPoint();
            assertAvailableTwo.Message = "Desired item is available";
            assertAvailableTwo.Pass = itemsOnPage[0].AvailabilityStatus == RentalItemInfo.Availability.Available;
            assertsAll.Add(assertAvailableTwo);

            currentSession.CloseBrowser();


            Assert.IsTrue(assertsAll.Pass);
            TestContext.WriteLine(assertsAll.ToString());
            assertsAll.AddResultsToTestRail(runId, caseId);
            //Clean up test data
            dbSetup.RunRemoveTestData();

        }

        /// <summary>
        /// Basic rental item registration test for legacy UI. <see cref="DoRentalItemRegistrationBasic"/>
        /// </summary>
        [TestMethod]
        [TestCategory("TestRailEnabled"), TestCategory("Release Candidate")]
        public void WebTracRentalItemRegistrationBasicLegacy()
        {
            webRentalSearchPage = new WebTracRentalSearchPage();
            webTransactComplete = new WebTracTransactionComplete();
            webtracCartandCheck = new WebtracShoppingCartAndCheckout();
            currentSession.CurrentUI = Session.UI.Legacy;
            caseId = 1526;
            DoRentalItemRegistrationBasic();
        }
        /// <summary>
        /// Basic rental item registration test for modern UI. <see cref="DoRentalItemRegistrationBasic"/>
        /// </summary>
        [TestMethod]
        [TestCategory("TestRailEnabled"), TestCategory("Release Candidate")]
        public void WebTracRentalItemRegistrationBasicModern()
        {
            // pages
            webRentalSearchPage = new WebTracModernRentalSearch();
            webTransactComplete = new WebTracModernTransactionComplete();
            webtracCartandCheck = new WebTracModernShoppingCartAndCheckout();
            caseId = 12;

            // configure session
            currentSession.CurrentUI = Session.UI.Modern;
            DoRentalItemRegistrationBasic();
        }
        /// <summary>
        ///   <para>
        /// This is the work  method for both the modern and legacy UI basic rental item registration.
        /// </para>
        ///   <para>
        ///     <strong>Data:</strong>
        ///   </para>
        ///   <para>A single member household for performing the registration.</para>
        ///   <para>A rental item to reserve.</para>
        ///   <para>
        ///     <strong>Steps:</strong>
        ///   </para>
        ///   <list type="number">
        ///     <item>Load WebTrac</item>
        ///     <item>Do rental item search.</item>
        ///     <item>Confirm that the rental item search page is displayed.</item>
        ///     <item>Confirm rental item is displayed in results.</item>
        ///     <item>Add item to cart.</item>
        ///     <item>Confirm item is present in cart with correct fee.</item>
        ///     <item>Complete transaction.</item>
        ///     <item>Confirm transaction complete page displayed.</item>
        ///     <item>Close WebTrac.</item>
        ///     <item>Load RecTrac.</item>
        ///     <item>Navigate to household inquiry for this household then rental history.</item>
        ///     <item>Confirm item is present in history.</item>

        ///   </list>
        /// </summary>
        private void DoRentalItemRegistrationBasic()
        {
            

            // set up test instance data
            dbs.RunLoadTestData("WebTracTests\\WebtracRentalItemTests\\WebTracRentalItemRegistrationBasic");    
            currentSession.DoDelayForTimerPoll();

            // instance data for comparisons and selections.
            RentalItemInfo rentalItemExpected = new RentalItemInfo();
            rentalItemExpected.Code = "Kayak";
            rentalItemExpected.LongDesc = "Kayak long desc";
            rentalItemExpected.ShortDesc = "Kayak short desc";
            rentalItemExpected.Fee = "$ 49.99";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Stephanie";
            household.PrimaryLastName = "Stowe";
            household.WebTracUserName = "sstowe";
            household.WebTracPassword = "abc";

            // collection of assertion points
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, testConfig.TestRailUser, testConfig.TestRailPassword);

            currentSession.WebtracOpenStandard();
            WebtracSearchActions searchAct = new WebtracSearchActions(currentSession);
            searchAct.LoadRentalItemSearch();
            searchAct.DoSearch();


            // assert that the rental item page is displayed
            AssertionPoint assertItemSearchPage = new AssertionPoint();
            assertItemSearchPage.Short = "Rental item search results page displayed";
            assertItemSearchPage.Pass = webRentalSearchPage.Displayed;
            assertsAll.Add(assertItemSearchPage);

            // assert that my kayak is shown in the list.
            AssertionPoint assertKayakPresent = new AssertionPoint();
            assertKayakPresent.Short = "Kayak is present in list.";
            RentalItemsInfo itemsOnPage = webRentalSearchPage.GetRentalItemsDetailView();
            assertKayakPresent.Pass = itemsOnPage.IsItemPresent(rentalItemExpected);
            assertsAll.Add(assertKayakPresent);


            // Add to cart and checkout
            itemsOnPage[0].ClickableOnPage.Highlight();
            itemsOnPage[0].ClickableOnPage.DoubleClick();
            WebTracAuthActions authAct = new WebTracAuthActions(currentSession);
            authAct.Login(household.WebTracUserName, household.WebTracPassword);
            

            // assert cart details
            CartItems items = webtracCartandCheck.ItemsOnPage();
            AssertionPoint assertCart = new AssertionPoint();
            assertCart.Short = "Item in cart with correct fee.";
            assertCart.Pass = items[0].Description.StartsWith(rentalItemExpected.ShortDesc) && items[0].Name ==
                household.PrimaryFirstName && items[0].TotalFees == rentalItemExpected.Fee;
            assertsAll.Add(assertCart);
            WebtracCheckoutUIActions checkAct = new WebtracCheckoutUIActions(currentSession);
            checkAct.CheckOut();

            AssertionPoint assertTransactComplete = new AssertionPoint();
            assertTransactComplete.Short = "Transaction complete.";
            assertTransactComplete.Pass = webTransactComplete.Visible;
            assertsAll.Add(assertTransactComplete);


            currentSession.CloseBrowser();

            // Go to RecTrac
            // Household inquiry to demonstrate 
            currentSession.RecTracOpenStandard();
            HouseholdInquiryUIActions houseInqAct = new HouseholdInquiryUIActions();
            houseInqAct.Navigate();
            houseInqAct.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
            houseInqAct.LoadRentalsHistory();

            // assert presence of item
            InquiryModuleRentalItem.Instance.RentalItemFilter.SetText(rentalItemExpected.Code);
            By byCellToSearch = By.XPath("//td[@data-property='sadetail_filelinkcode2']");
            AssertionPoint assertPresent = new AssertionPoint();
            assertPresent.Short = "Reserved item present in inquiry";
            assertPresent.Pass =
                InquiryModuleRentalItem.Instance.DataTable.IsItemExists(byCellToSearch, rentalItemExpected.Code);
            assertsAll.Add(assertPresent);
            currentSession.RecTracCloseStandard();

            TestContext.WriteLine(assertsAll.ToString());
            assertsAll.AddResultsToTestRail(runId, caseId);
            dbs.RunRemoveTestData();
            Assert.IsTrue(assertsAll.Pass);
        }
    }
}
