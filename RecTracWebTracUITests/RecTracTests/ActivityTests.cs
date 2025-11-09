using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracAutoHelpers;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using Resulter;
using System;
using System.Collections.Generic;
using System.Threading;

namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class ActivityTests
    {
        private Session currentSession;
        private DBSetup dbs;
        private int runId;
        private readonly TestConfig testConfig = TestConfigurator.GetConfig;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void aaaTestInit()
        {
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestMethod]
        public void PendingActivityWithFacilityReservation()
        {
            int caseId = 2728;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Goulet";
            household.PrimaryFirstName = "Stephanie";

            ActivityInfo activity = new ActivityInfo();
            activity.ActivityCode = "ThisActivity";
            ActivitySectionInfo section = new ActivitySectionInfo(activity);
            section.SectionCode = "ASection";
            section.Status = ActivitySectionInfo.SectionStatus.Pending;
            string facilityCode = "Fantasy Land Fitness Pool Two";
            string rsvpExpected = "Activity";
            string beginDateExpected = DateTime.Today.ToString("MM/dd/yyyy");

            // actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();
            ActivityUIActions activityActions = new ActivityUIActions();

            try
            {
                dbs.RunLoadTestData("ActivityTests\\PendingActivityWithFacilityReservation");

                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                GlobalSalesActivityPage.Instance.SetStatusFilterAll();
                gsActivityActions.AddItemToCart(activity.ActivityCode);

                DialogByTitle conflictDialog = new DialogByTitle("Availability Conflict");
                AssertionPoint assertConflict = new AssertionPoint();
                assertConflict.Short = "Conflict dialog displayed for pending activity.";
                assertConflict.Pass = conflictDialog.Text.Contains("This Activity Section is Pending");
                assertsAll.Add(assertConflict);
                conflictDialog.CancelClick();
                new ModuleCommon().CloseActiveTabEntire();

                activityActions.Navigate();
                activityActions.SelectActivityInGrid(activity.ActivityCode);
                activityActions.ReserveFacilityForSelectedActivity(DialogSystemReservations.ProcessOption.Process);
                new ModuleCommon().CloseActiveTabEntire();

                PageHome.Instance.Navigate("Facility Inquiry");
                InquiryModuleFacility.Instance.SelectFacility(facilityCode);
                InquiryModuleFacility.Instance.AllHistoryButtonClick();

                if (InquiryModuleFacilityHistoryDetail.Instance.DataTable.RowCount == 0)
                {
                    throw new ApplicationException(
                        "Test fails entirely. No history information displayed. Check event timer on server.");
                }

                string rsvpType =
                    InquiryModuleFacilityHistoryDetail.Instance.DataTable.GetValueFromRowColumn(0,
                        "sadetail_reservationtype");
                string beginDate =
                    InquiryModuleFacilityHistoryDetail.Instance.DataTable
                        .GetValueFromRowColumn(0, "sadetail_begindate");
                bool pass = rsvpExpected == rsvpType && beginDate == beginDateExpected;
                AssertionPoint assertValueFound = new AssertionPoint();
                assertValueFound.Message = "Reservation present in history";
                assertValueFound.Pass = pass;
                assertsAll.Add(assertValueFound);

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
        public void BasicActiviyInstallmentBilling()
        {
            int caseId = 2721;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Person";
                string activityCode = "ActivityCode";
                string totalAmount = "$ 35.00";

                // expected bills
                InstallmentBillsInfo expectedBills = InstallmentBillsInfo.CreateStandardMonthlyBillSet(15, "Monthly bill", "Unbilled", "AR", 75, 12);

                dbs.RunLoadTestData("ActivityTests\\BasicActiviyInstallmentBilling");

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();
                HouseholdUIActions hsActions = new HouseholdUIActions();

                currentSession.CurrentUI = Session.UI.Modern;

                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActivityActions.AddItemToCart(activityCode, "Activity short description (ActivityCode-ACTIVITY SECTION)  for This Person (Purchase)");

                AssertionPoint assertTotalAmountInCart = new AssertionPoint();
                assertTotalAmountInCart.Message = "Initiation fee total amount correct in cart.";
                assertTotalAmountInCart.Pass = GlobalSalesCart.Instance.TotalAmount == totalAmount;
                assertsAll.Add(assertTotalAmountInCart);

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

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
                Assert.Fail();

            }
        }

        /// </summary>
        [TestMethod]

        public void ActivityBasicRegistration()
        {
            

            string householdFirstName = "Primary";
            string householdLastName = "Guardian";
            string activityCode = "6825955"; // & "File Link Code 1" from Purchase History
            string totalDue = "$ 5.00";
            int caseId = 39;

            dbs.RunLoadTestData("ActivityTests\\ActivityRegistration6825955");
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                currentSession.RecTracOpenStandard();
                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();
                gsActions.Navigate();


                gsActions.SelectHousehold(householdLastName, HouseholdInfo.LookupType.HouseholdLastName);

                Thread.Sleep(GenericConstantHelper.MediumTimeout);

                string dialogTitle = "Swim Lessons (6825955-A)  for Primary Guardian (Purchase)";
                gsActivityActions.AddItemToCart(activityCode, dialogTitle);

                GlobalSalesPageMain.Cart cart = GlobalSalesPageMain.Instance.GetCartDataFirstRow();
                AssertionPoint assertCartAmountDue = new AssertionPoint();
                assertCartAmountDue.Short = "Total amount due correct in cart.";
                assertCartAmountDue.Pass = (cart.TotalAmount == totalDue);
                assertsAll.Add(assertCartAmountDue);
                AssertionPoint assertName = new AssertionPoint();
                assertName.Short = "First name is correct in cart.";
                assertName.Pass = (cart.FirstName == householdFirstName);
                assertsAll.Add(assertName);

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                // check inquiry
                HouseholdUIActions hhActions = new HouseholdUIActions();
                hhActions.NavigateInquiry();
                hhActions.SelectHousehold(householdLastName);
                HouseholdInquiryUIActions inq = new HouseholdInquiryUIActions();

                inq.LoadActivityHistory();


                AssertionPoint assertHistory = new AssertionPoint();
                assertHistory.Short = "Activity present in household history";
                assertHistory.Pass = (InquiryModuleHousehold.Instance.IsActivityHistoryExistsByAllCodes(activityCode));
                assertsAll.Add(assertHistory);

                
                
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
        public void ActivityCancel()
        {
            //TODO This test takes WAAAAY too long to run, particularly an info dlg somewhere. And something at the end after logoff
            // not sure at end -- failed with Chrome not reachable.
            int caseId = 2278;

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Guardian";
            household.PrimaryFirstName = "Primary";

            TransactHistoryInfo cancelActual = new TransactHistoryInfo();
            cancelActual.Description = "Swim Lessons (6825955:A)";
            cancelActual.Status = "Cancellation";
            cancelActual.TransactDate = DateTime.Today.ToString("MM/dd/yyyy");
            cancelActual.Fee = "$ -5.00";
            cancelActual.Name = "Primary Guardian";


            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            string activityDesc = "Swim Lessons (6825955-A)";

            // actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesPurchaseHistoryUIActions gsPhAct = new GlobalSalesPurchaseHistoryUIActions();
            HouseholdInquiryUIActions hsInqAct = new HouseholdInquiryUIActions();

            try
            {
                dbs.RunLoadTestData("ActivityTests\\ActivityCancel");

                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsPhAct.CancelActivityItemToCart(activityDesc);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();


                hsInqAct.Navigate();
                hsInqAct.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqAct.LoadTransactionHistory();

                TransactHistoriesInfo hist = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();
                AssertionPoint assertCancelInHist = new AssertionPoint();

                assertCancelInHist.Message = "Cancel transaction present in history.";
                assertCancelInHist.Pass = hist.IsIn(cancelActual);
                assertsAll.Add(assertCancelInHist);

                assertsAll.WriteRestultsContext();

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

        /// <summary>
        ///   <para>
        /// Basic activity change transfer test.
        /// </para>
        ///   <para>
        ///     <strong>Data:</strong>
        ///   </para>
        ///   <list type="bullet">
        ///     <item>A basic household with first name (Primary) and last name (Guardian)</item>
        ///     <item>An activity (RunPlay) with a section that can be registered. See activity section object for property details.</item>
        ///     <item>An activity (RunPlayandJump) with a section.</item>
        ///   </list>
        ///   <para>
        ///     <font color="#333333">
        ///       <strong>Steps:</strong>
        ///     </font>
        ///   </para>
        ///   <list type="number">
        ///     <item>Navigate to global sales.</item>
        ///     <item>Select household.</item>
        ///     <item>Perform a change/transfer operation from RunPlay to RunPlayJump to the cart.</item>
        ///     <item>Confirm activity FROM and activity TO are present in the card.</item>
        ///     <item>Complete sale.</item>
        ///     <item>Navigate to household inquiry for activity.</item>
        ///     <item>Confirm that the activity section transferred to is present in section detail inquiry.</item>
        ///   </list>
        /// </summary>
        ///
        [TestMethod]

        public void ActivityChangeTransfer()
        {
            int caseId = 46;
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                string historyItemDesc = "This is a short description (RunPlay-RUNPLAY)";
                



                // Data holder objects
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Guardian";
                household.PrimaryFirstName = "Primary";

                ActivityInfo activity = new ActivityInfo();
                activity.ActivityCode = "RunPlay";
                ActivitySectionInfo activitySection = new ActivitySectionInfo();
                activitySection.ActivityInfo = activity;
                activitySection.SectionCode = activity.ActivityCode;
                activitySection.AllDays = true;
                activitySection.BeginDate = DateTime.Today;
                activitySection.BeginTime = GeneralHelpers.SetTimeFromText("09", "30", GeneralHelpers.AmPm.am);
                activitySection.EndTime = GeneralHelpers.SetTimeFromText("09", "30", GeneralHelpers.AmPm.am);
                activitySection.LongDescription = "This is a long description";
                activitySection.ShortDescription = "This is a short description";
                activitySection.OverallMaxCount = 20;

                ActivityInfo activityTo = new ActivityInfo();
                activityTo.ActivityCode = "RunPlayandJump";
                ActivitySectionInfo activitySectionTransferTo = new ActivitySectionInfo();
                activitySectionTransferTo.ActivityInfo = activityTo;
                activitySectionTransferTo.SectionCode = activityTo.ActivityCode;
                activitySectionTransferTo.AllDays = true;
                activitySectionTransferTo.BeginDate = DateTime.Today.AddDays(1);
                activitySectionTransferTo.BeginTime = GeneralHelpers.SetTimeFromText("09", "30", GeneralHelpers.AmPm.am);
                activitySectionTransferTo.LongDescription = "This is a long description";
                activitySectionTransferTo.ShortDescription = "This is a short description";
                activitySectionTransferTo.OverallMaxCount = 20;

                GlobalSalesPurchaseHistoryUIActions gsPurchaseHistory = new GlobalSalesPurchaseHistoryUIActions();


                dbs.RunLoadTestData("ActivityTests\\ActivityChangeTransfer6281294");



                // Select item from purchase history
                currentSession.RecTracOpenStandard();
                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsPurchaseHistory.ChangeTransferActivityItem(historyItemDesc,
                    activitySectionTransferTo.SectionCode + "_" + activitySectionTransferTo.SectionCode);

                List<GlobalSalesPageMain.Cart> allCart = GlobalSalesPageMain.Instance.GetAllCartData();
                AssertionPoint assertFromActivity = new AssertionPoint();
                assertFromActivity.Short = "Activity transfer FROM in cart.";
                assertFromActivity.Pass = (allCart[0].Description == "This is a short description (RunPlay-RUNPLAY)");
                assertsAll.Add(assertFromActivity);

                AssertionPoint assertToActivity = new AssertionPoint();
                assertToActivity.Short = "Activity transfer TO in cart.";
                assertToActivity.Pass =
                    (allCart[1].Description == "This is a short description (RunPlayandJump-RUNPLAYANDJUMP)");
                assertsAll.Add(assertToActivity);
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                // Household inquiry determine correct activity 
                HouseholdInquiryUIActions householdInq = new HouseholdInquiryUIActions();
                householdInq.Navigate();
                householdInq.LoadActivityHistory();
                AssertionPoint assertHistory = new AssertionPoint();
                assertHistory.Short = "Activity present in household history";
                assertHistory.Pass =
                    (InquiryModuleHousehold.Instance.IsActivityHistoryExistsByAllCodes(activityTo.ActivityCode));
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

        /// <summary>
        ///   <para>
        ///     <strong>Data:</strong>
        ///   </para>
        ///   <list type="bullet">
        ///     <item>A household.</item>
        ///     <item>And activity and section with enroll by day set for enrollment.</item>
        ///   </list>
        ///   <para>
        ///     <font color="#333333">
        ///       <strong>Steps:</strong>
        ///     </font>
        ///   </para>
        ///   <list type="number">
        ///     <item>Navigate to global sales and select household.</item>
        ///     <item>Add activity to cart.</item>
        ///     <item>Confirm calendar display.</item>
        ///     <item>Select for today and continue.</item>
        ///     <item>Confirm household first name present in cart.</item>
        ///     <item>Confirm description is correct in cart.</item>
        ///     <item>Navigate to household inquiry/Activity.</item>
        ///     <item>Confirm section code present.</item>

        ///   </list>
        /// TESTRAIL 
        /// </summary>
        [TestMethod]

        public void ActivityEnrollByDay()
        {

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            int caseId = 44;
            try
            {

                string daySelectionValue = "Click to Select DoIt Short Description (Someone) @  8:00 am (0/10)";

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Else";
                household.PrimaryFirstName = "Someone";

                ActivitySectionInfo actSection = new ActivitySectionInfo();
                actSection.ActivityInfo = new ActivityInfo();
                actSection.ActivityInfo.ActivityCode = "DoIt";
                actSection.SectionCode = "DoItSection";



                dbs.RunLoadTestData("ActivityTests\\ActivityEnrollByDay");


                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();

                currentSession.ForceBrowser = Browsers.Chrome;
                currentSession.RecTracOpenStandard();
                gsActions.Navigate();


                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                Thread.Sleep(GenericConstantHelper.MediumTimeout);

                gsActivityActions.AddItemToCartNoQuestions(actSection.ActivityInfo.ActivityCode);

                UpdateModalProcessingPromptsByDayCalendar processingCal =
                    new UpdateModalProcessingPromptsByDayCalendar("dialog-screen",
                        "Processing Prompts By Day Calendar");
                AssertionPoint assertCalPresent = new AssertionPoint();
                assertCalPresent.Short = "Calendar Display";
                assertCalPresent.Pass = processingCal.Visible;
                assertsAll.Add(assertCalPresent);

                processingCal.SelectDay(daySelectionValue);
                processingCal.ContinueClick();

                gsActions.ContinueOnQuestions();

                GlobalSalesPageMain.Cart cart = GlobalSalesPageMain.Instance.GetCartDataFirstRow();
                AssertionPoint assertName = new AssertionPoint();
                assertName.Short = "First name is correct in cart.";
                assertName.Pass = (cart.FirstName == household.PrimaryFirstName);
                assertsAll.Add(assertName);

                AssertionPoint assertActivity = new AssertionPoint();
                assertActivity.Short = "Description correct in cart.";
                assertActivity.Pass = cart.Description.StartsWith("DoIt Short Description (DoIt-DOITSECTION)");
                assertsAll.Add(assertActivity);

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions hsInqAct = new HouseholdInquiryUIActions();
                hsInqAct.Navigate();
                hsInqAct.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqAct.LoadActivityHistory();

                InquiryModuleActivityHistory.ActivityHistories histories =
                    InquiryModuleActivityHistory.Instance.GetAllActivityHistory();
                AssertionPoint assertHist = new AssertionPoint();
                assertHist.Short = "Activity section in history";
                assertHist.Pass = histories[0].SectionCode == actSection.SectionCode;
                assertsAll.Add(assertHist);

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
        ///   <para>
        ///     <strong>Data:</strong>
        ///   </para>
        ///   <para>Activity with section.</para>
        ///   <para>Household with wait list registration.</para>
        ///   <para>
        ///     <strong>Steps:</strong>
        ///   </para>
        ///   <list type="number">
        ///     <item>Navigate to household/section detail inquiry.</item>
        ///     <item>Confirm section with status Waitlist. This serves as something of a baseline.</item>
        ///     <item>Navigate to global sales and select household.</item>
        ///     <item>Select purchase history tab.</item>
        ///     <item>Select titem/process/enroll from waitlist.</item>
        ///     <item>Confirm change dialog present.</item>
        ///     <item>Continue.</item>
        ///     <item>Confrim 2 items in cart.</item>
        ///     <item>Complete sale.</item>
        ///     <item>Navigate to household inquiry for activities.</item>
        ///     <item>Confirm desired activity is present with enrolled status.</item>

        ///   </list>
        /// TESTRAIL
        /// </summary>
        [TestMethod]

        public void ActivityEnrollFromWaitlist()
        {

            string dataFolder = "ActivityTests\\ActivityEnrollFromWaitlist6281290";
            int caseId = 47;

            dbs.RunLoadTestData(dataFolder);

            string descForWaitlistSelect = "ZZDefault Activity Section (EnrollFromWaitlist-WAITLISTSECTION)";
            string dlgChangeScreenTitle = "ZZDefault Activity Section (EnrollFromWaitlist-WAITLISTSECTION) for Abner Louima";
            string dlgQuestionsDialogTitle =
                "ZZDefault Activity Section (EnrollFromWaitlist-WAITLISTSECTION)  for Abner Louima (Purchase)";
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {


                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Louima";
                household.PrimaryFirstName = "Abner";


                ActivityInfo activity = new ActivityInfo();
                activity.ActivityCode = "EnrollFromWaitlist";
                ActivitySectionInfo activitySection = new ActivitySectionInfo(activity);
                activitySection.SectionCode = "WaitlistSection";

                
                currentSession.RecTracOpenStandard();

                // assertion point for current state with household showing waitlist. 
                HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();
                hsInq.Navigate();
                
                hsInq.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadActivityHistory();
                InquiryModuleActivityHistory.ActivityHistories
                    histories = InquiryModuleActivityHistory.Instance.GetAllActivityHistory();
                AssertionPoint assertWaitlist = new AssertionPoint();
                assertWaitlist.Short = "Starting state enrollment status is waitlist.";
                assertWaitlist.Pass = (histories[0].Status == "WaitList");
                assertsAll.Add(assertWaitlist);
                new ModuleCommon().CloseActiveTabEntire();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                GlobalSalesPurchaseHistoryUIActions gsPurchase = new GlobalSalesPurchaseHistoryUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsPurchase.ProcessEnrollFromWaitlist(descForWaitlistSelect);

                AssertionPoint assertChangeDialog = new AssertionPoint();
                Dialog changeDialog = new Dialog(dlgChangeScreenTitle);
                assertChangeDialog.Short = "Change dialog is present";
                assertChangeDialog.Pass = changeDialog.Displayed;
                assertsAll.Add(assertChangeDialog);

                changeDialog.ContinueButtonClick();
                Dialog dialogQuestions = new Dialog(dlgQuestionsDialogTitle);
                dialogQuestions.ContinueButtonClick();

                List<GlobalSalesPageMain.Cart> actualCart = GlobalSalesPageMain.Instance.GetAllCartData();
                AssertionPoint assertCartCount = new AssertionPoint();
                assertCartCount.Short = "Cart count is correct at 2 (two).";
                assertCartCount.Pass = (actualCart.Count == 2);
                assertsAll.Add(assertCartCount);

                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();


                // assertion point for Now enrolled
                hsInq = new HouseholdInquiryUIActions();
                hsInq.Navigate();
                hsInq.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadActivityHistory();
                histories = InquiryModuleActivityHistory.Instance.GetAllActivityHistory();
                AssertionPoint assertEnrolled = new AssertionPoint();
                assertEnrolled.Short = "History shows activity enrolled";
                assertEnrolled.Pass = (histories[0].Status == "Enrolled");
                assertsAll.Add(assertEnrolled);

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

        public void ActivityRegistrationWithHouseholdAddFromGlobalSales()
        {
            string dialogTitle = "ZZDefault Activity Section (RunJumpPlay-ZZDEFAULTSECTION)  for Someone Else (Purchase)";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Else";
            household.PrimaryFirstName = "Someone";

            ActivityInfo activity = new ActivityInfo();
            activity.ActivityCode = "RunJumpPlay";
            activity.Fee = 35.00;

            TransactHistoryInfo enrollActual = new TransactHistoryInfo();
            enrollActual.Description = "ZZDefault Activity Section (RunJumpPlay:ThisSection)";
            enrollActual.Status = "Enrolled";
            enrollActual.Fee = "$ 35.00";
            enrollActual.TransactDate = DateTime.Today.ToString("MM/dd/yyyy");
            enrollActual.Name = "Someone Else";

            int caseId = 2285;

            dbs.RunLoadTestData("ActivityTests\\ActivityRegistrationWithHouseholdAddFromGlobalSales");
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                currentSession.RecTracOpenStandard();
                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();
                gsActions.Navigate();

                HouseholdUIActions
                    hsActions =
                        new HouseholdUIActions(); // bu virute of the fact that HS screens are re-used, this method can be used.
                hsActions.Add(household);

                gsActivityActions.AddItemToCart(activity.ActivityCode, dialogTitle);

                RecTracCartItems cartItems = GlobalSalesCart.Instance.AllCartItems;
                AssertionPoint assertNameInCart = new AssertionPoint();
                assertNameInCart.Message = "Name in cart is correct.";
                assertNameInCart.Pass = cartItems[0].FirstName == household.PrimaryFirstName;
                assertsAll.Add(assertNameInCart);

                AssertionPoint assertFeeCorrectInCart = new AssertionPoint();
                assertFeeCorrectInCart.Message = "Fee is correct in cart.";
                assertFeeCorrectInCart.Pass = cartItems[0].TotalDue == activity.FeeCartFormat;
                assertsAll.Add(assertFeeCorrectInCart);


                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();
                hsInq.Navigate();
                hsInq.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadTransactionHistory();

                TransactHistoriesInfo hist = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();
                AssertionPoint assertCancelInHist = new AssertionPoint();
                assertCancelInHist.Message = "Enrollment present in history";
                assertCancelInHist.Pass = hist.IsIn(enrollActual);
                assertsAll.Add(assertCancelInHist);

                assertsAll.WriteRestultsContext();
                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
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

        public void ActivityRegSkipHouseholdWorkflow()
        {
            string dialogTitle = "ZZDefault Activity Section (TheActivity-SECTIONONE)  for Stephanie Goulet (Purchase)";
            int caseId = 2689;

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Stephanie";
            household.PrimaryLastName = "Goulet";

            ActivityInfo activity = new ActivityInfo();
            activity.ActivityCode = "TheActivity";
            ActivitySectionInfo actSection = new ActivitySectionInfo(activity);
            actSection.SectionCode = "SectionOne";

            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();
            HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();


            dbs.RunLoadTestData("ActivityTests\\ActivityRegSkipHouseholdWorkflow");
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SkipHouseholdSelect();
                gsActivityActions.AddItemToCart(activity.ActivityCode);

                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                DialogByTitle dlgQuestions = new DialogByTitle(dialogTitle);
                dlgQuestions.ContinueButtonClick();

                AssertionPoint assertNameInCart = new AssertionPoint();
                assertNameInCart.Message = "Name is correct in cart";
                assertNameInCart.Pass =
                    GlobalSalesCart.Instance.AllCartItems[0].FirstName == household.PrimaryFirstName;
                assertsAll.Add(assertNameInCart);

                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                hsInq.Navigate();
                hsInq.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadActivityHistory();

                ActivitySectionsInfo sections = InquiryModuleHouseholdActivitySection.GetSectionsFromGridHousehold();
                AssertionPoint assertSection = new AssertionPoint();
                assertSection.Message = "Activity is present in inquiry";
                assertSection.Pass = sections[0].SectionCode == actSection.SectionCode;
                assertsAll.Add(assertSection);

                assertsAll.WriteRestultsContext();
                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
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

        /// <summary>
        ///   <para>
        ///     <strong>Data</strong>:</para>
        ///   <para>Household: Drew Tanker</para>
        /// <para></para>
        ///   <para>
        ///     <strong>Test:</strong>
        ///   </para><para>
        ///		Click on Activity Section Inquiry and verify the Sections datagrid displays and fills with Activity records. </para><para>
        ///		-> Sections datagrid displays with Activity Section records. </para><para>
        ///		Highlight an Activity Section record and click Detail. Verify that the Activity Section Update screen opens in inquiry mode and that you can cycle through the tabs using Next / Previous. Also verify that you have access to the Class Count button. Close the window using the Windows X widget and verify you are returned to the Activity Section Inquiry screen. </para><para>
        ///		-> Activity Section Update window opens in inquiry mode and can cycle through the various tabs and the Class Count button displays the correct number of sessions. Closing the window returns the user to the Activity Inquiry datagrid. </para><para>	
        ///		Highlight an Activity Section record and click Rosters. Verify that the Detail Records datagrid opens with the button options of Fee and GL, Questions/Answers, Visits, and Back. </para><para>
        ///		-> Section Detail Records datagrid displays with buttons for Fee and GL, Questions/Answers, Visits, and Back. </para><para>
        ///		While in Section Detail Inquiry, highlight a record and click Fee and GL. Verify that the SAFee/GL Distribution Inquiry screen is displayed with a Back button at the bottom. </para><para>
        ///		-> SAFee/GL Distribution Inquiry displays with correct data and a Back button on the bottom of the screen.The Back button returns you to the Section Detail Inquiry screen. </para><para>
        ///		While in Section Detail Inquiry, highlight a record and click Questions/Answers. Verify there are tabs in the Preview Questions screen for All-Cancellation, All-Evaluation, All-Purchase, and All-System ReservationsButton. </para><para>
        ///		-> The Preview Questions screen correctly displays and you can view the questions and answers in all tabs in inquiry mode. The X button in the top right corner brings you back to the Section Detail Inquiry screen.  </para><para>
        ///		While in Section Detail Inquiry, highlight a record and click Visits. Verify that you are brought to an Activity Visits Inquiry screen with data in the Detail Records datagrid and Fee and GL and Back buttons at the bottom of the screen. </para><para>
        ///		-> The Activity Visits Inquiry screen is displayed with records correctly displayed in the Detail Records datagrid. There are Fee and GL and Back buttons on the bottom of the screen.  </para><para>
        ///		While in Activity Visits Inquiry, highlight a record and click Fee and GL. Verify that the SAFee/GL Distribution Inquiry screen is displayed with a Back button at the bottom. </para><para>
        ///		-> SAFee/GL Distribution Inquiry displays with correct data and a Back button on the bottom of the screen.The Back button returns you to the Activity Visits Inquiry screen.  </para><para>
        ///		While in Section Detail Inquiry, click the Back button. Verify that you are returned to Activity Section Inquiry screen. </para><para>
        ///		-> Clicking Back returns the user to the Activity Section Inquiry screen.  </para><para>
        ///		Highlight an Activity Section record and click Class Count. Verify that the Section Meeting Count box appears and correctly displays the number of sessions for the selected session. </para><para>
        ///		-> Section Meeting Count box displays the correct number of sessions for the selected section.  </para><para>
        ///		Highlight an Activity Section record and click Income/Expense. Verify that the Income/Expense Records datagrid is displayed with the correct data and the Back button works. </para><para>
        ///		-> Income/Expense Records datagrid is displayed with the correct data and the Back button works.  </para><para>
        ///		Highlight an Activity Section record, select a Report Template, select an Output Template, and click Print Roster. Verify the roster prints correctly. </para><para>
        ///		-> Activity Roster should print correctly based on selection criteria.  </para><para>
        ///		In Activity Section Inquiry datagrid click on Back button and verify you are returned to Activity Inquiry datagrid. </para><para>
        ///		-> Clicking Back returns the user to the Activity Inquiry datagrid. </para>
        ///   <para></para>
        /// TESTRAIL
        /// </summary>
        [TestMethod]

        public void ActivitySectionInquiry()
        {
            const string classCountText = "There are at least 200 sessions scheduled for this section.";



            string dataFolder = "ActivityTests\\ActivitySectionInquiry6281352";
            dbs.RunLoadTestData(dataFolder);
            int caseId = 45; // testrail id
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "Drew";
                household.PrimaryLastName = "Tanker";

                ActivityInfo activity = new ActivityInfo();
                activity.ActivityCode = "RunJump";

                ActivitySectionInfo activitySectionMorning = new ActivitySectionInfo();
                activitySectionMorning.ActivityInfo = activity;
                activitySectionMorning.SectionCode = "Morning Segment"; // $10 fee
                activitySectionMorning.FeeSingle.FeeAmount = 10;
                activitySectionMorning.FeeSingle.FeePaid = 10;
                activitySectionMorning.FeeSingle.Description = "General";
                activitySectionMorning.FeeSingle.Status = "Charge";


                ActivitySectionInfo activitySectionAfternoon = new ActivitySectionInfo();
                activitySectionAfternoon.ActivityInfo = activity;
                activitySectionAfternoon.SectionCode = "Afternoon Segment"; // $20 fee

                // Visit object
                Visit visitUnderTest = new Visit();
                visitUnderTest.TeamOrLastName = household.PrimaryLastName;
                visitUnderTest.FirstName = household.PrimaryFirstName;
                visitUnderTest.Status = "Swiped In";

                
                currentSession.RecTracOpenStandard();

                // Nav to section inquiry (by way of activity inquiry) and assert that sections are present in grid
                HouseholdActivityInquiryUIActions actInqActions = new HouseholdActivityInquiryUIActions();
                actInqActions.NavigateToSectionInquiry(activity.ActivityCode);


                ActivitySectionsInfo actualSections = InquiryModuleHouseholdActivitySection.GetSectionsFromDataGrid();
                AssertionPoint assertMorningSectionPresent = new AssertionPoint();
                assertMorningSectionPresent.Short = "Expected morning section is present.";
                assertMorningSectionPresent.Pass = actualSections.IsSectionPresentNoAvailabilityCheck(activitySectionMorning);

                AssertionPoint assertAfternoonSectionPresent = new AssertionPoint();
                assertAfternoonSectionPresent.Short = "Expected afternoon section is present.";
                assertAfternoonSectionPresent.Pass = actualSections.IsSectionPresentNoAvailabilityCheck(activitySectionAfternoon);

                // Load detail QAC step 2
                actInqActions.LoadDetailForSection(activitySectionMorning.SectionCode);
                InquiryDetailActivitySection inqDetailActSection = new InquiryDetailActivitySection();
                AssertionPoint assertCycleTabsFees = new AssertionPoint();
                assertCycleTabsFees.Short = "Fees tab is enabled.";
                assertCycleTabsFees.Pass = inqDetailActSection.IsFeesTabEnabled();
                assertsAll.Add(assertCycleTabsFees);
                AssertionPoint assertCycleTabsRules = new AssertionPoint();
                assertCycleTabsRules.Short = "Rules tab is enabled.";
                assertCycleTabsRules.Pass = inqDetailActSection.IsRulesEnabled();
                assertsAll.Add(assertCycleTabsRules);
                AssertionPoint assertCycleTabsQuestions = new AssertionPoint();
                assertCycleTabsQuestions.Short = "Questions tab is enabled.";
                assertCycleTabsQuestions.Pass = inqDetailActSection.IsQuestionsTabEnabled();
                assertsAll.Add(assertCycleTabsQuestions);
                AssertionPoint assertCycleTabsEmailFeatures = new AssertionPoint();
                assertCycleTabsEmailFeatures.Short = "Email Features tab is enabled.";
                assertCycleTabsEmailFeatures.Pass = inqDetailActSection.IsEmailFeaturesTabEnabled();
                assertsAll.Add(assertCycleTabsEmailFeatures);
                AssertionPoint assertCycleTabsComments = new AssertionPoint();
                assertCycleTabsComments.Short = "Comments Features tab is enabled.";
                assertCycleTabsComments.Pass = inqDetailActSection.IsCommentsTabEnabled();
                assertsAll.Add(assertCycleTabsComments);
                AssertionPoint assertCycleTabsInstructors = new AssertionPoint();
                assertCycleTabsInstructors.Short = "Instructors Features tab is enabled.";
                assertCycleTabsInstructors.Pass = inqDetailActSection.IsInstructorsTabEnabled();
                assertsAll.Add(assertCycleTabsInstructors);
                // class count QAC step 2
                AssertionPoint assertClassCount = new AssertionPoint();
                assertClassCount.Short = "The class count dialog has correct text.";
                assertClassCount.Pass = actInqActions.GetClassCountText() == classCountText;
                assertsAll.Add(assertClassCount);
                inqDetailActSection.Close();

                // Navigate to rosters.
                // confirm enrollment and buttons enabled.
                Enrollments enrollments = actInqActions.GetAllEnrollments();
                Enrollment expectedEnrollment = new Enrollment();
                expectedEnrollment.LastName = household.PrimaryLastName;
                expectedEnrollment.FirstName = household.PrimaryFirstName;
                expectedEnrollment.Status = "Enrolled";
                AssertionPoint assertEnrollment = new AssertionPoint();
                assertEnrollment.Short = "Expected enrollment present.";
                assertEnrollment.Pass = enrollments.EnrollmentPresent(expectedEnrollment);
                assertsAll.Add(assertEnrollment);
                AssertionPoint assertButtonsEnabled = new AssertionPoint();
                assertButtonsEnabled.Short = "All expected buttons are enabled.";
                assertButtonsEnabled.Pass = actInqActions.AllRosterButtonsEnabled();
                assertsAll.Add(assertButtonsEnabled);

                //QAC step 4 from section detail inq click fee and gl
                actInqActions.LoadFeeGlFromRoster(household.PrimaryLastName);
                FeesInfo fees = InquiryModuleSAFeeGLDistribution.Instance.GetListedFees();
                AssertionPoint assertFeeCorrect = new AssertionPoint();
                assertFeeCorrect.Short = "Fee is listed correctly";
                assertFeeCorrect.Pass = fees.FeePresent(activitySectionMorning.FeeSingle);
                assertsAll.Add(assertFeeCorrect);
                InquiryModuleSAFeeGLDistribution.Instance.BackButtonClick();

                //QAC Step 5 questions and answers
                actInqActions.LoadQuestionsAndAnswersFromRoster(household.PrimaryLastName);
                Dialog dlgQa = new Dialog("Preview Questions");
                AssertionPoint assertQaDialog = new AssertionPoint();
                assertQaDialog.Short = "QA dialog displayed";
                assertQaDialog.Pass = dlgQa.Displayed;
                assertsAll.Add(assertQaDialog);
                dlgQa.CloseDialogByCloseButton();

                //QAC Step 6 visits
                actInqActions.LoadVisitsFromRoster(household.PrimaryLastName);
                Visits allVisits = actInqActions.GetAllVisits();
                AssertionPoint assertVisitPresent = new AssertionPoint();
                assertVisitPresent.Short = "Desired visit is present";
                assertVisitPresent.Pass = allVisits.VisitPresent(visitUnderTest);
                AssertionPoint assertFeeGlButtonEnabled = new AssertionPoint();
                assertFeeGlButtonEnabled.Short = "Fee and GL button from VISITS is enabled";
                assertFeeGlButtonEnabled.Pass = InquiryModuleActivityVisits.FeeGlButtonEnabled;
                assertsAll.Add(assertFeeGlButtonEnabled);

                //QAC 7 Fee and GL from VISITS 
                InquiryModuleActivityVisits.BackButtonClick();
                // return to activity section listing
                InquiryModuleActivitySectionRosters.BackButtonClick();


                // QAC 10 income expense
                actInqActions.LoadIncomeExpense(activitySectionMorning.SectionCode);
                AssertionPoint assertIncomeGLTable = new AssertionPoint();
                assertIncomeGLTable.Short = "Income and expense data grid present";
                assertIncomeGLTable.Pass = InquiryModuleIncomeExpense.DataGrid.Visible;
                assertsAll.Add(assertIncomeGLTable);
                InquiryModuleIncomeExpense.BackButtonClick();

                assertsAll.WriteRestultsContext();
                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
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

        public void ActivitySectionInquiryRosterDatagridTemplates()
        {
            int caseId = 1553;
            DoRosterDataGridTemplates("ActivityTests\\ActivitySectionInquiryRosterDatagridTemplates", caseId);

        }

        [TestMethod]

        public void ActivityStatuses()
        {
            int caseId = 2293;

            string titleForQuestionsPage =
                "a section short desc (ActiveActivity-A SECTION)  for This Household (Purchase)";
            string titleForDefaultActivity = "Defaulted section short";
            string titleForDeletedActivity = "deleted activity section short";
            string titleforInactiveActivity = "different section short";


            // instance data
            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "This";
            household.PrimaryLastName = "Household";

            ActivityInfo activeActivity = new ActivityInfo();
            activeActivity.ActivityCode = "ActiveActivity";

            ActivityInfo defaultActivity = new ActivityInfo();
            defaultActivity.ActivityCode = "Default activity";
            ActivityInfo deletedActivity = new ActivityInfo();
            deletedActivity.ActivityCode = "Deleted activity";
            ActivityInfo inactiveActivity = new ActivityInfo();
            inactiveActivity.ActivityCode = "Inactive Activity";
            

            // actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData("ActivityTests\\ActivityStatuses");



                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActivityActions.AddItemToCart(activeActivity.ActivityCode, titleForQuestionsPage);
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                AssertionPoint assertActive = new AssertionPoint();
                assertActive.Message =
                    "Active activty sale completed succesfully."; // as evidenced by lack of error. Lame
                assertActive.Pass = true;
                assertsAll.Add(assertActive);

                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActivityActions.AddItemToCartNoQuestions(defaultActivity.ActivityCode);

                DialogGlobalSalesProcessingPrompts dlgDefault =
                    new DialogGlobalSalesProcessingPrompts(titleForDefaultActivity);
                AssertionPoint assertDefault = new AssertionPoint();
                assertDefault.Message = "An activity marked default cannot be added to the cart.";
                assertDefault.Pass = dlgDefault.MessageText.Contains("This Activity is Default.");
                assertsAll.Add(assertDefault);

                dlgDefault.CancelButtonClick();
                RecTracCartItems cartItems = GlobalSalesCart.Instance.AllCartItems;
                AssertionPoint assertEmptyCartDefault = new AssertionPoint();
                assertEmptyCartDefault.Message = "Cart is empty";
                assertEmptyCartDefault.Pass = cartItems.Count == 0;
                assertsAll.Add(assertEmptyCartDefault);
                GlobalSalesActivityPage.Instance.DataTable.DeselectRow(1);

                gsActivityActions.AddItemToCartNoQuestions(deletedActivity.ActivityCode);
                DialogGlobalSalesProcessingPrompts dlgDeleted =
                    new DialogGlobalSalesProcessingPrompts(titleForDeletedActivity);
                AssertionPoint assertDeleted = new AssertionPoint();
                assertDeleted.Message = "Deleted activity cannot be added to cart.";
                assertDeleted.Pass = dlgDeleted.MessageText.Contains("This Activity is Deleted.");
                assertsAll.Add(assertDeleted);
                dlgDeleted.CancelButtonClick();
                cartItems = GlobalSalesCart.Instance.AllCartItems;
                AssertionPoint assertEmptyCartDeleted = new AssertionPoint();
                assertEmptyCartDeleted.Message = "Cart is empty";
                assertEmptyCartDeleted.Pass = cartItems.Count == 0;
                assertsAll.Add(assertEmptyCartDeleted);
                GlobalSalesActivityPage.Instance.DataTable.DeselectRow(1);

                gsActivityActions.AddItemToCartNoQuestions(inactiveActivity.ActivityCode);
                DialogGlobalSalesProcessingPrompts dlgInactive =
                    new DialogGlobalSalesProcessingPrompts(titleforInactiveActivity);
                AssertionPoint assertInactive = new AssertionPoint();
                assertInactive.Message = "Deleted activity cannot be added to cart.";
                assertInactive.Pass = dlgInactive.MessageText.Contains("This Activity is Inactive.");
                assertsAll.Add(assertInactive);
                dlgInactive.CancelButtonClick();
                cartItems = GlobalSalesCart.Instance.AllCartItems;
                AssertionPoint assertEmptyCartInactive= new AssertionPoint();
                assertEmptyCartInactive.Message = "Cart is empty";
                assertEmptyCartInactive.Pass = cartItems.Count == 0;
                assertsAll.Add(assertEmptyCartInactive);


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

        public void ActivitySectionStatuses() 
        {
            int caseId = 2296;

            string titleForQuestions = "ActiveSession short desc";

            // instance data
            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Stephanie";
            household.PrimaryLastName = "Goulet";


            ActivityInfo activity = new ActivityInfo();
            activity.ActivityCode = "ThisActivity";

            ActivitySectionInfo sectionActive = new ActivitySectionInfo(activity);
            sectionActive.SectionCode = "ActiveSession";
            sectionActive.ShortDescription = "ActiveSession short desc";
            sectionActive.Year = "2021";
            sectionActive.BeginDate = DateTime.Today.AddDays(-1);
            sectionActive.SetBeginTimeByText("08", "00", GeneralHelpers.AmPm.am);
            sectionActive.EndDate = sectionActive.BeginDate;
            sectionActive.SetEndTimeByText("09", "00", GeneralHelpers.AmPm.am);
            sectionActive.Status = ActivitySectionInfo.SectionStatus.Active;
            sectionActive.SetAllDays(true);

            ActivitySectionInfo sectionInactive = new ActivitySectionInfo(activity);
            sectionInactive.SectionCode = "InactiveSection";
            sectionInactive.ShortDescription = "InactiveSection short desc";
            sectionInactive.Year = "2021";
            sectionInactive.BeginDate = DateTime.Today.AddDays(-1);
            sectionInactive.SetBeginTimeByText("09", "00", GeneralHelpers.AmPm.am);
            sectionInactive.EndDate = sectionInactive.BeginDate;
            sectionInactive.SetEndTimeByText("10", "00", GeneralHelpers.AmPm.am);
            sectionInactive.Status = ActivitySectionInfo.SectionStatus.Active;
            sectionInactive.SetAllDays(true);

            ActivitySectionInfo sectionDefault = new ActivitySectionInfo(activity);
            sectionDefault.SectionCode = "DefaultSection";
            sectionDefault.ShortDescription = "DefaultSection short desc";
            sectionDefault.Year = "2021";
            sectionDefault.BeginDate = DateTime.Today.AddDays(-1);
            sectionDefault.SetBeginTimeByText("09", "00", GeneralHelpers.AmPm.am);
            sectionDefault.EndDate = sectionDefault.BeginDate;
            sectionDefault.SetEndTimeByText("10", "00", GeneralHelpers.AmPm.am);
            sectionDefault.Status = ActivitySectionInfo.SectionStatus.Active;
            sectionDefault.SetAllDays(true);

            ActivitySectionInfo sectionDeleted = new ActivitySectionInfo(activity);
            sectionDeleted.SectionCode = "DeletedSection";
            sectionDeleted.ShortDescription = "DeletedSection short desc";
            sectionDeleted.Year = "2021";
            sectionDeleted.BeginDate = DateTime.Today.AddDays(-1);
            sectionDeleted.SetBeginTimeByText("09", "00", GeneralHelpers.AmPm.am);
            sectionDeleted.EndDate = sectionDeleted.BeginDate;
            sectionDeleted.SetEndTimeByText("10", "00", GeneralHelpers.AmPm.am);
            sectionDeleted.Status = ActivitySectionInfo.SectionStatus.Active;
            sectionDeleted.SetAllDays(true);

            // actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesActivityUIActions gsActivityAct = new GlobalSalesActivityUIActions();
            
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData("ActivityTests\\ActivitySectionStatuses");
                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActivityAct.AddItemToCart(activity.ActivityCode, sectionActive.SectionCode, titleForQuestions);

                RecTracCartItems cartItems = GlobalSalesCart.Instance.AllCartItems;
                AssertionPoint assertActiveInCart = new AssertionPoint();
                assertActiveInCart.Message = "Active section has been added to the cart.";
                assertActiveInCart.Pass = cartItems.Count == 1;
                assertsAll.Add(assertActiveInCart);
                gsActions.CompleteSale();

                AssertionPoint assertSaleComplete = new AssertionPoint();
                assertSaleComplete.Message = "Sale completed with no errorr.";
                assertSaleComplete.Pass = true;
                assertsAll.Add(assertSaleComplete);
                new ModuleCommon().CloseActiveTabEntire();

                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                AssertionPoint assertInactiveSectionNotPresent = new AssertionPoint();
                assertInactiveSectionNotPresent.Message = "Inactive section not present";
                assertInactiveSectionNotPresent.Pass =
                    !gsActivityAct.SectionExistsInGrid(activity.ActivityCode, sectionInactive.SectionCode);
                assertsAll.Add(assertInactiveSectionNotPresent);

                AssertionPoint assertDefaultNotPresent = new AssertionPoint();
                assertDefaultNotPresent.Message = "Default section not present.";
                assertDefaultNotPresent.Pass =
                    !gsActivityAct.SectionExistsInGrid(activity.ActivityCode, sectionDefault.SectionCode);
                assertsAll.Add(assertDefaultNotPresent);

                AssertionPoint assertDeletedNotPresent = new AssertionPoint();
                assertDeletedNotPresent.Message = "Default section not present.";
                assertDeletedNotPresent.Pass =
                    !gsActivityAct.SectionExistsInGrid(activity.ActivityCode, sectionDeleted.SectionCode);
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

        public void ActivityUpdateFees()
        {
            int caseId = 2283;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            ActivityInfo activity = new ActivityInfo();
            activity.ActivityCode = "TheCode";
            ActivitySectionInfo actSection = new ActivitySectionInfo(activity);
            actSection.SectionCode = "ThisSectionCode";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Stowe";
            household.PrimaryFirstName = "Stephanie";

            string existingFee = "20.00";
            string newFee = "10.00";
            string cartFee = "$ 10.00";

            TransactHistoryInfo transHistoryExpectedPurchase = new TransactHistoryInfo();
            transHistoryExpectedPurchase.Description = "ThisSectionCode short desc (TheCode:ThisSectionCode)";
            transHistoryExpectedPurchase.Status = "Enrolled";
            transHistoryExpectedPurchase.Fee = "$ 20.00";
            transHistoryExpectedPurchase.Name = "Stephanie Stowe";
            transHistoryExpectedPurchase.Transaction = "Purchase";
            transHistoryExpectedPurchase.TransactDate = DateTime.Today.ToString("MM/dd/yyyy");

            TransactHistoryInfo transHistoryExpectedFeeUpdate = new TransactHistoryInfo();
            transHistoryExpectedFeeUpdate.Description = "ThisSectionCode short desc (TheCode:ThisSectionCode)";
            transHistoryExpectedFeeUpdate.Fee = "$ -10.00";
            transHistoryExpectedFeeUpdate.Name = "Stephanie Stowe";
            transHistoryExpectedFeeUpdate.Status = "Enrolled";
            transHistoryExpectedFeeUpdate.TransactDate = DateTime.Today.ToString("MM/dd/yyyy");
            transHistoryExpectedFeeUpdate.Transaction = "Fee Update";


            string purchHistDesc = "ThisSectionCode short desc (TheCode-THISSECTIONCODE)";

            // actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesPurchaseHistoryUIActions gsHist = new GlobalSalesPurchaseHistoryUIActions();
            try
            {
                dbs.RunLoadTestData("ActivityTests\\ActivityUpdateFees");

                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsHist.SeelectItemByDescription(purchHistDesc);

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
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();
                hsInq.Navigate();
                hsInq.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadTransactionHistory();
                TransactHistoriesInfo hist = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();


                AssertionPoint assertInqOne = new AssertionPoint();
                assertInqOne.Message = "First Purchase is correct.";
                assertInqOne.Pass = hist.IsIn(transHistoryExpectedPurchase);
                assertsAll.Add(assertInqOne);

                AssertionPoint assertInqTwo = new AssertionPoint();
                assertInqTwo.Message = "Changed fee is correct";
                assertInqTwo.Pass = hist.IsIn(transHistoryExpectedFeeUpdate);
                assertsAll.Add(assertInqTwo);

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

        private void DoRosterDataGridTemplates(string dataFolder, int caseId)
        {
            string newTemplageName = "MyNewTemplate";
            string newTemplateRetrieved = "MyNewTemplate (zzz)";

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Some";
            household.PrimaryLastName = "Household";

            ActivityInfo activity = new ActivityInfo();
            activity.ActivityCode = "ThisActivity";
            ActivitySectionInfo activitySection = new ActivitySectionInfo(activity);
            activitySection.SectionCode = "ASectionCode";

            // actions
            ActivitySectionInquiryUIActions sectionAction = new ActivitySectionInquiryUIActions();
            try
            {
                dbs.RunLoadTestData(dataFolder);
                currentSession.RecTracOpenStandard();
                sectionAction.Navigate();
                sectionAction.SelectSection(activitySection);
                InquiryModuleHouseholdActivitySection.RostersButtonClick();

                // Set new template
                new ModuleCommon().SelectDataGridOptions(ModuleCommon.DataGridOptions.ShowSettings);
                DialogDataGridSettings dlgGridSettings = new DialogDataGridSettings();
                dlgGridSettings.ClickColumnSettingVisible("Activity");
                dlgGridSettings.SaveNewTemplate(newTemplageName);
                dlgGridSettings.CloseButtonClick();
                new ModuleCommon().CloseActiveTabEntire();

                // verify template is present
                sectionAction.Navigate();
                sectionAction.SelectSection(activitySection);
                InquiryModuleHouseholdActivitySection.RostersButtonClick();
                new ModuleCommon().TemplatesClick();
                string screenShot = BrowserWindow.GetInstance().ScreenShot();
                TestContext.AddResultFile(screenShot);
                List<string> templates = new ModuleCommon().GetAllTemplates();
                AssertionPoint assertTemplatePresent = new AssertionPoint();
                assertTemplatePresent.Message = "New template present in list.";
                foreach (string template in templates)
                {
                    if (template.Equals(newTemplateRetrieved))
                    {
                        assertTemplatePresent.Pass = true;
                        break;
                    }
                }

                assertsAll.Add(assertTemplatePresent);

                assertsAll.WriteRestultsContext();
                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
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
    }
}
