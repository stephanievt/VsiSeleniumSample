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
    public class PassTests
    {
        private DBSetup dbs;
        public TestContext TestContext { get; set; }
        private Session currentSession;
        private int runId;
        readonly TestConfig testConfig = TestConfigurator.GetConfig;
        
        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestMethod]

        public void PassInquiry()
        {
            string passCode = "ThePassForTest";
            string dbPath = "PassTests\\PassInquiry";
            string passInqNav = "Pass Inquiry";
            string feeAmount = "$ 85.00";
            string feeDesc = "Basic fee";
            int caseId = 1888;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData(dbPath);

                currentSession.RecTracOpenStandard();
                PageHome.Instance.Navigate(passInqNav);

                // buttons enabled
                AssertionPoint assertButtonsEnabled = new AssertionPoint();
                assertButtonsEnabled.Message = "Buttons on inquiry module are enabled.";
                assertButtonsEnabled.Pass = InquiryModulePass.Instance.AllButtonsEnabled;
                assertsAll.Add(assertButtonsEnabled);

                //desired pass is present
                AssertionPoint assertPassPresentInGrid = new AssertionPoint();
                assertPassPresentInGrid.Message = "Configured pass is present in inquiry module grid.";
                assertPassPresentInGrid.Pass = InquiryModulePass.Instance.IsExists(passCode);
                assertsAll.Add(assertPassPresentInGrid);

                // detail button click
                InquiryModulePass.Instance.DetailButtonClick();
                // pass code disabled for inquiry
                UpdatePanelPass updtPass = new UpdatePanelPass();
                AssertionPoint assertCodeDisabled = new AssertionPoint();
                assertCodeDisabled.Message = "short description field is disabled on inquiry";
                assertCodeDisabled.Pass = !updtPass.ShortDescriptionEnabled;
                assertsAll.Add(assertCodeDisabled);

                // check fee
                updtPass.FeesTabClick();
                // get fee description
                AssertionPoint assertFeeDesc = new AssertionPoint();
                assertFeeDesc.Message = "Fee description correct.";
                assertFeeDesc.Pass = updtPass.GetFeeDescription(0) == feeDesc;
                assertsAll.Add(assertFeeDesc);
                AssertionPoint assertFeeAmount = new AssertionPoint();
                assertFeeAmount.Message = "Fee amount is correct.";
                assertFeeAmount.Pass = updtPass.GetFeeAmount(0) == feeAmount;
                assertsAll.Add(assertFeeAmount);
                updtPass.CloseButtonClick();

                // check visit
                InquiryModulePass.Instance.AllVisitsButtonClick();
                // check that visits are present. 
                AssertionPoint assertVisitPresent = new AssertionPoint();
                assertVisitPresent.Message = "Visit is present in grid.";
                assertVisitPresent.Pass = InquiryModulePassVisit.Instance.DataGrid.RowCount > 0;
                assertsAll.Add(assertVisitPresent);
                InquiryModulePassVisit.Instance.BackButtonClick();

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                assertsAll.WriteRestultsContext();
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
        public void PassInstallmentBillingBasicTest()
        {
            int caseId = 2720;

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Person";
            household.PrimaryFirstName = "This";
            household.WebTracUserName = "tperson";
            household.WebTracPassword = "abc";

            string passCode = "Gym membership";
            string expectedTotalAmount = "$ 75.00";



            // expected bills
            InstallmentBillsInfo expectedBills = InstallmentBillsInfo.CreateStandardMonthlyBillSet(15, "Monthly bill", "Unbilled", "PM", 35, 11);

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {

                dbs.RunLoadTestData("PassTests\\PassInstallmentBillingBasicTest");


                // actions
                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                HouseholdUIActions hsActions = new HouseholdUIActions();


                currentSession.CurrentUI = Session.UI.Modern;
                currentSession.RecTracOpenStandard();

                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.AddStandardPassToCart(passCode, DateTime.Today, DateTime.Today.AddMonths(11));
                DialogGlobalSalesProcessingPrompts dlgProcessingPrompts = new DialogGlobalSalesProcessingPrompts("Gym membership short description (8) for This Person (Purchase)");
                dlgProcessingPrompts.ContinueButtonClick();
                // assert initiation fee correct
                AssertionPoint assertTotalAmountInCart = new AssertionPoint();
                assertTotalAmountInCart.Message = "Total amount in cart is correct for initiation fee";
                assertTotalAmountInCart.Pass = GlobalSalesCart.Instance.TotalAmount == expectedTotalAmount;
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
            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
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
        ///     <strong>Pre-req data:</strong>
        ///   </para>
        ///   <para>Household with name Buster Cleveland</para>
        ///   <para>Standard pass with code PlayTime and 12 month period.</para>
        ///   <para>
        ///     <strong>Steps:</strong>
        ///   </para>
        ///   <para>Sell pass to household through sale completion.</para>
        ///   <para>Use Household inquiry for PASS to assert that sale is found.</para>
        /// </summary>
        [TestMethod]
        public void GlobalSalesPassSale()
        {

            int caseId = 1623;

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Cleveland";
            household.PrimaryFirstName = "Buster";
            string passCode = "PlayTime";
            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData("PassTests\\GlobalSalesPassSale");

                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.AddStandardPassToCart(passCode);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();
                hsInq.Navigate();
                hsInq.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadPassHistory();

                InquiryModuleHouseholdPasses.Instance.SetPassCodeFilter(passCode);


                AssertionPoint assert = new AssertionPoint();
                assert.Short = "Pass exists in history.";
                assert.Pass = InquiryModuleHouseholdPasses.Instance.DataTable.RowCount == 1;
                assertsAll.Add(assert);

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();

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

        public void PassRenewal6876735()
        {
            int caseId = 1624;
                
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            AssertionPoint assert = new AssertionPoint();
            try
            {
                dbs.RunLoadTestData("PassTests\\PassRenewal6876735");

                HouseholdInfo hs = new HouseholdInfo();
                hs.PrimaryLastName = "Stowe";
                hs.PrimaryFirstName = "Stephanie";

                string passCode = "The Zone";

                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(hs.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                GlobalSalesPurchaseHistoryUIActions gsPurchAct = new GlobalSalesPurchaseHistoryUIActions();
                gsPurchAct.RenewPass(passCode);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions hsInq = new HouseholdInquiryUIActions();
                hsInq.Navigate();
                hsInq.SelectHousehold(hs.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInq.LoadPassHistory();

                InquiryModuleHouseholdPasses.Instance.SetPassCodeFilter(passCode);
                assert.Short = "Two passes exist in the inquiry page.";
                assert.Pass = InquiryModuleHouseholdPasses.Instance.DataTable.RowCount == 2;
                assertsAll.Add(assert);
                
                
                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();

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

        /// <summary>
        ///   <para>
        ///     <strong>Data required for this test:</strong>
        ///   </para>
        ///   <para>Household with First Name Jane and Last Name Doe. No other household data.</para>
        ///   <para>Standard(Membership) Pass (added with ZZDefault Pass Code record as default). Default period 24.
        ///   with the code TheZone and a fee of $30.00 (added with default blank, any revenue gl code and Fee Required checked) .</para>
        /// </summary>

        [TestMethod]

        public void PassCancelationTest6281452()
        {

            int caseId = 1625;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            string passCode = "TheZone";
            string totalDue = "$ 30.00";
            string refundAmount = "$ -30.00";
            string descTransactInHistory = "ZZDefault Pass Code (TheZone)";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Doe";
            household.PrimaryFirstName = "Jane";

            string dataFolder = "PassTests\\PassCancelationTest6281452";
            

            try
            {
                dbs.RunLoadTestData(dataFolder);
                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                GlobalSalesStandardPassUIActions gsStPass = new GlobalSalesStandardPassUIActions();
                gsStPass.AddItemToCart(passCode);
                GlobalSalesPageMain.Cart cart = GlobalSalesPageMain.Instance.GetCartDataFirstRow();
                AssertionPoint assertCartAmountDue = new AssertionPoint();
                assertCartAmountDue.Short = "Total amount due correct in cart.";
                assertCartAmountDue.Pass = (cart.TotalAmount == totalDue);
                assertsAll.Add(assertCartAmountDue);
                AssertionPoint assertName = new AssertionPoint();
                assertName.Short = "First name is correct in cart.";
                assertName.Pass = (cart.FirstName == household.PrimaryFirstName);
                assertsAll.Add(assertName);

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                GlobalSalesPurchaseHistoryUIActions gsPurchase = new GlobalSalesPurchaseHistoryUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsPurchase.CancelPass(passCode);

                GlobalSalesPageMain.Cart actualCart = GlobalSalesPageMain.Instance.GetCartDataFirstRow();
                AssertionPoint assertCartName = new AssertionPoint();
                assertCartName.Short = "Household name is correct.";
                assertCartName.Pass = (household.PrimaryFirstName == actualCart.FirstName);
                assertsAll.Add(assertCartName);
                AssertionPoint assertRefundAmount = new AssertionPoint();
                assertRefundAmount.Short = "Refund amount in cart is correct.";
                assertRefundAmount.Pass = (actualCart.TotalDue == refundAmount);
                assertsAll.Add(assertRefundAmount);

                gsActions.CompleteRefundFromCart();
                new ModuleCommon().CloseActiveTabEntire();

                assertsAll.WriteRestultsContext();
                Assert.IsTrue(assertsAll.Pass, assertsAll.ToString());


                HouseholdInquiryUIActions hsActions = new HouseholdInquiryUIActions();
                TransactionInquiryUIActions transactActions = new TransactionInquiryUIActions();
                hsActions.Navigate();
                hsActions.LoadTransactionHistory();

                TransactHistoriesInfo actualHistories =
                    transactActions.GetTransactionForItemDescription(descTransactInHistory);

                TransactHistoriesInfo expectedHistory =
                    new TransactHistoriesInfo();
                TransactHistoryInfo purchase = new TransactHistoryInfo();
                // I need today in the form mm/dd/yyyy
                purchase.TransactDate = GeneralHelpers.GetDateStringFromDateTime(DateTime.Today);
                purchase.Description = descTransactInHistory;
                purchase.Fee = "$ 30.00";
                purchase.Name = "Jane Doe";
                expectedHistory.Add(purchase);
                TransactHistoryInfo refund = new TransactHistoryInfo();
                refund.TransactDate = GeneralHelpers.GetDateStringFromDateTime(DateTime.Today);
                refund.Description = descTransactInHistory;
                refund.Fee = "$ -30.00";
                refund.Name = "Jane Doe";
                expectedHistory.Add(refund);

                AssertionPoint assertHistoryMatch = new AssertionPoint();
                assertHistoryMatch.Short = "Expected transaction history matches actual expected history";
                assertHistoryMatch.Pass = expectedHistory.Equals(actualHistories);
                assertsAll.Add(assertHistoryMatch);

                currentSession.RecTracCloseStandard();

                assertsAll.WriteRestultsContext();
                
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

        
    }
}
