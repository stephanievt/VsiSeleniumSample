using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resulter;
using RecTracAutoHelpers;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class FeesTests
    {
        public TestContext TestContext { get; set; }

        private Session currentSession;
        private int runId;

        TestConfig testConfig = TestConfigurator.GetConfig;

        [TestInitialize]
        public void InitializeClass()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
            
        }

        [TestMethod]
        public void SecondChildDiscountFeeTest()
        {
            int caseId = 4157;

            string activityCode = "Run Jump and Play";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Stephanie";
            household.PrimaryLastName = "Goulet";
            HouseholdMemberInfo childOne = new HouseholdMemberInfo();
            childOne.FirstName = "Naomi";
            childOne.LastName = "Stowe";
            childOne.HouseholdLevel = HouseholdLevel.Dependant;
            household.HouseholdMembers.Add(childOne);
            HouseholdMemberInfo childTwo = new HouseholdMemberInfo();
            childTwo.FirstName = "Katie";
            childTwo.LastName = "Stowe";
            childTwo.HouseholdLevel = HouseholdLevel.Dependant;
            household.HouseholdMembers.Add(childTwo);

            RecTracCartItems expectedCartItems = new RecTracCartItems();
            RecTracCartItem cartItemOne = new RecTracCartItem();
            cartItemOne.FirstName = childOne.FirstName;
            cartItemOne.TotalAmount = "$ 25.00";
            cartItemOne.TotalDue = "$ 25.00";
            expectedCartItems.Add(cartItemOne);
            RecTracCartItem cartItemTwo = new RecTracCartItem();
            cartItemTwo.FirstName = childTwo.FirstName;
            cartItemTwo.TotalAmount = "$ 22.50";
            cartItemTwo.TotalDue = "$ 22.50";
            expectedCartItems.Add(cartItemTwo);

            InquiryModuleActivityHistory.ActivityHistories activityHistories =
                new InquiryModuleActivityHistory.ActivityHistories();
            InquiryModuleActivityHistory.ActivityHistory
                actHistOne = new InquiryModuleActivityHistory.ActivityHistory();
            actHistOne.ActivityCode = activityCode;
            actHistOne.SectionCode = "Afternoon segment";
            actHistOne.Status = "Enrolled";
            actHistOne.TotalAmount = "$ 22.50";
            activityHistories.Add(actHistOne);
            InquiryModuleActivityHistory.ActivityHistory
                actHistTwo= new InquiryModuleActivityHistory.ActivityHistory();
            actHistTwo.ActivityCode = activityCode;
            actHistTwo.SectionCode = "Afternoon segment";
            actHistTwo.Status = "Enrolled";
            actHistTwo.TotalAmount = "$ 25.00";
            activityHistories.Add(actHistTwo);





            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try { 

            // Pages
            DialogGlobalSalesHouseholdMemberSelectionMatrix dlgSelectionMatrix;
            
            

            // Actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();
            HouseholdInquiryUIActions hsInqAct = new HouseholdInquiryUIActions();

            dbs.RunLoadTestData("FeesTests\\SecondChildDiscountFeeTest");

            currentSession.RecTracOpenStandard();
            gsActions.Navigate();
            gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
            gsActivityActions.AddItemToCart(activityCode);
            
            
            dlgSelectionMatrix = new DialogGlobalSalesHouseholdMemberSelectionMatrix();
            foreach (var member in dlgSelectionMatrix.Members)
            {
                if (member.FullName == childOne.FullName || member.FullName == childTwo.FullName)
                {
                    member.FirstWebTracSelectableForPurchasableItem.Click();
                }
            }
            dlgSelectionMatrix.ContinueButtonClick();
            gsActions.ContinueOnQuestions();
            gsActions.ContinueOnQuestions();

            RecTracCartItems actualCartItems = GlobalSalesCart.Instance.AllCartItems;
            AssertionPoint assertCartIsExpected = new AssertionPoint();
            assertCartIsExpected.Message = "Cart items are correct as expected";
            assertCartIsExpected.Pass = actualCartItems.Equals(expectedCartItems);
            assertsAll.Add(assertCartIsExpected);

            gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
            gsActions.CompleteSale();
            new ModuleCommon().CloseActiveTabEntire();

            hsInqAct.Navigate();
            hsInqAct.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
            hsInqAct.LoadActivityHistory();

            InquiryModuleActivityHistory.ActivityHistories actHist = InquiryModuleActivityHistory.Instance.GetAllActivityHistory();
            AssertionPoint assertActualHistoryMatchesExpected = new AssertionPoint();
            assertActualHistoryMatchesExpected.Message = "Household activity inquiry correct.";
            assertActualHistoryMatchesExpected.Pass = actHist.Equals(activityHistories);
            assertsAll.Add(assertActualHistoryMatchesExpected);

            currentSession.RecTracCloseStandard();
            assertsAll.WriteRestultsContext();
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
        ///     <strong>Pre-req data</strong>: A facility called "DoTheThing with a required fee of $65. Household with last name Else.</para>
        ///   <para>
        ///     <strong>Actions performed:</strong>
        ///   </para>
        ///   <list type="number">
        ///     <item>In global sales, select facility. </item>
        ///     <item>Add to cart. </item>
        ///     <item>Update fees. <font color="#c00000">Assert that ADD checkbox is disabled.</font></item>
        ///     <item>
        ///       <font color="#000000">Set new fee to $20.</font>
        ///     </item>
        ///     <item>
        ///       <font color="#000000">Complete sale.</font>
        ///     </item>
        ///     <item>
        ///       <font color="#000000">In household inquiry / transaction history, </font>
        ///       <font color="#c00000">assert that the new fee was charged. </font>
        ///     </item>
        ///   </list>
        /// </summary>
        [TestMethod]

        public void RequiredFeeBasic()
        {

            // test case id for TestRail
            int caseId = 1530;


            FacilityInfo facility = new FacilityInfo();
            facility.FacilityCode = "DoTheThing";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Else";

            string newFeeAmount = "20";
            string feeAmountHistory = "$ 20.00";

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                dbs.RunLoadTestData("FeesTests\\RequiredFeeBasic");
                currentSession.CurrentUI = Session.UI.Modern;
                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.AddFacilityToCart(facility);

                var AllCartItems = GlobalSalesCart.Instance.AllCartItemsWithBeginDateFromOptions;

                GlobalSalesCartUIActions gsCartActions = new GlobalSalesCartUIActions();
                gsCartActions.UpdateFeesFromCart(AllCartItems[0]);

                UpdatePanelFeeProcessingPrompt feePrompt = new UpdatePanelFeeProcessingPrompt("dialog-screen", "Fees");
                AssertionPoint asssertCheckDisabled = new AssertionPoint();
                asssertCheckDisabled.Short = "Add checkbox is disabled for required fee.";
                asssertCheckDisabled.Pass = feePrompt.FirstAddCheckBox.Enabled == false;
                assertsAll.Add(asssertCheckDisabled);

                feePrompt.SetFirstFeeAmount(newFeeAmount);
                feePrompt.ContinueClick();

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();


                HouseholdInquiryUIActions hsInqAct = new HouseholdInquiryUIActions();
                hsInqAct.Navigate();
                hsInqAct.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqAct.LoadTransactionHistory();
                TransactHistoriesInfo hist = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();
                AssertionPoint assertCorrectFeeCharged = new AssertionPoint();
                assertCorrectFeeCharged.Short = "Correct fee charged.";
                assertCorrectFeeCharged.Pass = hist[0].Fee == feeAmountHistory;
                assertsAll.Add(assertCorrectFeeCharged);


                currentSession.RecTracCloseStandard();
                assertsAll.WriteRestultsContext();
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

        public void NotRequiredFeeBasic()
        {
            int caseId = 1629;

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityCode = "DoTheThing";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Else";

            string feeCharged = "$ 0.00";

            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData("//FeesTests\\NotRequiredFeeBasic");
                Session currentSeeSession = new Session(testConfig);
                currentSeeSession.CurrentUI = Session.UI.Modern;
                currentSeeSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.AddFacilityToCart(facility);

                var AllCartItems = GlobalSalesCart.Instance.AllCartItemsWithBeginDateFromOptions;

                GlobalSalesCartUIActions gsCartActions = new GlobalSalesCartUIActions();
                gsCartActions.UpdateFeesFromCart(AllCartItems[0]);

                UpdatePanelFeeProcessingPrompt feePrompt = new UpdatePanelFeeProcessingPrompt("dialog-screen", "Fees");
                AssertionPoint asssertCheckDisabled = new AssertionPoint();
                asssertCheckDisabled.Short = "Add checkbox is enabled for not required fee.";
                asssertCheckDisabled.Pass = feePrompt.FirstAddCheckBox.Enabled;
                assertsAll.Add(asssertCheckDisabled);

                feePrompt.FirstAddCheckboxClick();
                feePrompt.ContinueClick();

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();


                HouseholdInquiryUIActions hsInqAct = new HouseholdInquiryUIActions();
                hsInqAct.Navigate();
                hsInqAct.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqAct.LoadTransactionHistory();
                TransactHistoriesInfo hist = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();
                AssertionPoint assertNoFee = new AssertionPoint();
                assertNoFee.Short = "History shows no fee charged";
                assertNoFee.Pass = hist[0].Fee == feeCharged;
                assertsAll.Add(assertNoFee);


                currentSeeSession.RecTracCloseStandard();
                assertsAll.WriteRestultsContext();
                dbs.RunRemoveTestData();
                Assert.IsTrue(assertsAll.Pass);
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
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
        ///     <strong>Data Setup:</strong>
        ///   </para>
        ///   <para>In Static Parameters: Configure G/L Post Option to be receivables required for accrual. Add a receivables G/L Code with Use to Track Receivables set to YES.</para>
        ///   <para>Create a facility. This facility should have a basic registration fee. ($10). A facility revenue GL code can be added. An advanced fee is also required. Under Misc Settings, Due Option set to Days Before Begin Date and Due Days equal 2.</para>
        ///   <para>Create a Household for the sale.</para>
        /// </summary>
        [TestMethod]

        public void ChargePendingFees()
        {

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            int caseId = 1536;

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityCode = "Test Da Fees";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "LastName";

            string transactHistoryDesc = "Test Da Fees short (Lap pool:Fantasy Land:Test Da Fees)";
            string feePurchase = "$ 10.00";
            string feeOwed = "$ 40.00";

            DBSetup dbs =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);


            try
            {
                dbs.RunLoadTestData("FeesTests\\ChargePendingFees");

                currentSession = new Session(testConfig);
                currentSession.CurrentUI = Session.UI.Modern;
                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.SelectFacility(facility);


                GlobalSalesFacilityUIActions gsFacilityActions = new GlobalSalesFacilityUIActions();
                gsFacilityActions.BeginDate = DateTime.Today.AddDays(5);
                gsFacilityActions.AddSelectedItemToCart();

                AssertionPoint assertFeeCorrectinCart = new AssertionPoint();
                assertFeeCorrectinCart.Message = "Cart shows only registration fee, not pending fee.";
                assertFeeCorrectinCart.Pass = GlobalSalesCart.Instance.TotalDue == feePurchase;
                assertsAll.Add(assertFeeCorrectinCart);

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                //Clearing all notifications here so the only notification present will be the charge pending fees one
                NotificationActions notify = new NotificationActions();
                notify.ClearAllNotifications();


                //Charge pending fees
                ChargePendingFeesActions chargeFeeAct = new ChargePendingFeesActions();
                chargeFeeAct.Navigate();
                ChargePendingFeesActions.ProcessingDateOption dateOptionSelectionType =
                    ChargePendingFeesActions.ProcessingDateOption.ActualDate;
                chargeFeeAct.DoChargePendingFees(dateOptionSelectionType, DateTime.Today.AddDays(4));
                chargeFeeAct.DoChargePendingFees(dateOptionSelectionType, DateTime.Today.AddDays(4));
                new ModuleCommon().CloseActiveTabEntire();


                // make sure notification is present. Since we cleared, we just need to check for charge pending fee notification.
                PageHome.Instance.ClickNotificationIconAndWaitForNotificationCount();
                NotificationPanel notPan = new NotificationPanel();
                NotificationsInfo allNotifications = notPan.NotificationsOnPanel;
                NotificationInfo desiredNotification = new NotificationInfo();
                desiredNotification.Text = "ChargePendingFees: Process is Complete.";
                if (!allNotifications.ItemExists(desiredNotification))
                {
                    dbs.RunRemoveTestData();
                    currentSession.RecTracCloseStandard();
                    Assert.Fail(
                        "There is no notification that charge pending fees completed. EVENTS IN SYSTEM (RECTRAC) UNDER TEST MAY NOT BE FIRING.");
                }


                HouseholdInquiryUIActions hsInqActions = new HouseholdInquiryUIActions();
                hsInqActions.Navigate();
                hsInqActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqActions.LoadTransactionHistory();



                // get the history for this household inquiry
                TransactionInquiryUIActions transActInq = new TransactionInquiryUIActions();
                TransactHistoriesInfo histories =
                    transActInq.GetTransactionForItemDescription(transactHistoryDesc);

                AssertionPoint assertPayment = new AssertionPoint();
                assertPayment.Short = "Initial payment on purchase present.";
                assertPayment.Pass =
                    histories[0].TransactDate == GeneralHelpers.GetDateStringFromDateTime(DateTime.Today) &&
                    histories[0].Fee == feePurchase &&
                    histories[0].Transaction == "Purchase";
                assertsAll.Add(assertPayment);

                AssertionPoint assertPending = new AssertionPoint();
                assertPending.Short = "Pending fee is present and correct.";
                assertPending.Pass =
                    histories[1].TransactDate == GeneralHelpers.GetDateStringFromDateTime(DateTime.Today) &&
                    histories[1].Fee == feeOwed &&
                    histories[1].Transaction == "Pending Fees";
                assertsAll.Add(assertPending);

                currentSession.RecTracCloseStandard();
                assertsAll.WriteRestultsContext();
                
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
        /// This is a test which is opposite to ChargePendingFees (and uses the same data). When a registration is performed for TODAY, the total fee is charged.</para>
        ///   <para><seealso cref="ChargePendingFees"/></para>
        /// </summary>
        [TestMethod]

        public void DoNotChargePendingFeesForRegistrationToday()
        {
            int caseId = 1539;

            const string totalFee = "$ 50.00";
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityCode = "Test Da Fees";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "LastName";

            string transactHistoryDesc = "Test Da Fees short (Lap pool:Fantasy Land:Test Da Fees)";

            // same data as charge pending fees test
            DBSetup dbs =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);


            try
            {
                dbs.RunLoadTestData("FeesTests\\ChargePendingFees");

                currentSession = new Session(testConfig);
                currentSession.CurrentUI = Session.UI.Modern;
                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.SelectFacility(facility);


                GlobalSalesFacilityUIActions gsFacilityActions = new GlobalSalesFacilityUIActions();
                gsFacilityActions.AddSelectedItemToCart();

                AssertionPoint assertTotalFee = new AssertionPoint();
                assertTotalFee.Short = "Whole fee amount is charged, no pending fee.";
                assertTotalFee.Pass = GlobalSalesCart.Instance.TotalAmount == totalFee;
                assertsAll.Add(assertTotalFee);


                // complete sale
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();



                //Charge pending fees
                ChargePendingFeesActions chargeFeeAct = new ChargePendingFeesActions();
                chargeFeeAct.Navigate();
                ChargePendingFeesActions.ProcessingDateOption dateOptionSelectionType =
                    ChargePendingFeesActions.ProcessingDateOption.ActualDate;
                chargeFeeAct.DoChargePendingFees(dateOptionSelectionType, DateTime.Today.AddDays(4));
                new ModuleCommon().CloseActiveTabEntire();


                HouseholdInquiryUIActions hsInqActions = new HouseholdInquiryUIActions();
                hsInqActions.Navigate();
                hsInqActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqActions.LoadTransactionHistory();

                // At this point, we may need to delay until notification shows completion. But so far, timing has worked out.

                // get the history for this household inquiry
                TransactionInquiryUIActions transActInq = new TransactionInquiryUIActions();
                TransactHistoriesInfo histories =
                    transActInq.GetTransactionForItemDescription(transactHistoryDesc);

                AssertionPoint assertPayment = new AssertionPoint();
                assertPayment.Short = "One total payment present.";
                assertPayment.Pass =
                    histories[0].TransactDate == GeneralHelpers.GetDateStringFromDateTime(DateTime.Today) &&
                    histories[0].Fee == totalFee &&
                    histories[0].Transaction == "Purchase";
                assertsAll.Add(assertPayment);


                currentSession.RecTracCloseStandard();
                assertsAll.WriteRestultsContext();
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
    }
}
