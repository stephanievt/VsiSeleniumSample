using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using Resulter;


namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class RentalItemTests
    {
        readonly TestConfig testConfig = TestConfigurator.GetConfig;
        private DBSetup dbs;
        private int runId;
        private Session currentSession;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void TestInit()
        {
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }
        [TestMethod]
        public void RentalDepostRefundCash()
        {
            int caseId = 4152;
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                
                dbs.RunLoadTestData("RentalTests\\RentalDepositRefund");

                //data
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Doe";
                household.PrimaryFirstName = "Jane";

                // expected data to compare to actual
                TransactHistoryInfo originalFeeTrans = new TransactHistoryInfo();
                originalFeeTrans.Fee = "$ 180.00";
                originalFeeTrans.TransactDate = DateTime.Today.ToString("MM/dd/yyyy");
                originalFeeTrans.Description = "Canoe1 short desc (Canoe1)";
                originalFeeTrans.Name = "Jane Doe";

                TransactHistoryInfo refundTrans = new TransactHistoryInfo();
                refundTrans.Fee = "$ -120.00";
                refundTrans.TransactDate = DateTime.Today.ToString("MM/dd/yyyy");
                refundTrans.Description = "Canoe1 short desc (Canoe1)";
                refundTrans.Name = "Jane Doe";


                string itemDescriptionStart = "Canoe1 short desc";
                string feeAmount = "0"; // zero fee triggers refund process

                // actions
                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                GlobalSalesPurchaseHistoryUIActions gsPurchAct = new GlobalSalesPurchaseHistoryUIActions();
                HouseholdInquiryUIActions hsInqAct = new HouseholdInquiryUIActions();

                currentSession.CurrentUI = Session.UI.Modern;
                currentSession.RecTracOpenStandard();

                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsPurchAct.DepositRefundInitiate(itemDescriptionStart);
                GlobalSalesFeeDialog feeDlg = new GlobalSalesFeeDialog();
                feeDlg.SetFeeAmount(1, feeAmount);
                feeDlg.CountinueButtonClick();

                GlobalSalesPageMain.Instance.PaymentButtonClick();
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteRefundFromPaymentPage();
                new ModuleCommon().CloseActiveTabEntire();

                hsInqAct.Navigate();
                hsInqAct.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqAct.LoadTransactionHistory();

                TransactHistoriesInfo hist = InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();

                AssertionPoint assertOriginalFee = new AssertionPoint();
                assertOriginalFee.Message = "Original rental with deposit is correct";
                assertOriginalFee.Pass = hist.IsIn(originalFeeTrans);
                assertsAll.Add(assertOriginalFee);

                AssertionPoint assertRefund = new AssertionPoint();
                assertRefund.Message = "Refund is correct";
                assertRefund.Pass = hist.IsIn(refundTrans);
                assertsAll.Add(assertRefund);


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
        public void RentalItemInstallmentBilling()
        {
            int caseId = 2724;

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Person";
            household.PrimaryFirstName = "This";
            household.WebTracUserName = "tperson";
            household.WebTracPassword = "abc";

            string rentalItemCode = "Kayak";
            DateTime beginDate = DateTime.Today;
            DateTime endDate = DateTime.Today.AddMonths(11);
            string beginTime = "08:00 am";
            string endTime = "09:00 am";

            // expected bills
            InstallmentBillsInfo expectedBills = InstallmentBillsInfo.CreateStandardMonthlyBillSet(15, "monthly fee", "Unbilled", "RN", 75, 11);

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData("RentalTests\\RentalItemInstallmentBilling");

                // actions
                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                HouseholdUIActions hsActions = new HouseholdUIActions();
                GlobalSalesRentalItemUIActions gsRental = new GlobalSalesRentalItemUIActions();


                currentSession.CurrentUI = Session.UI.Modern;
                currentSession.RecTracOpenStandard();

                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsRental.AddItemToCart(rentalItemCode, beginDate, endDate, beginTime, endTime);
                DialogGlobalSalesProcessingPrompts dlg = new DialogGlobalSalesProcessingPrompts("kayak short from 09/16/2021 at  8:00 am to 08/16/2022 at  9:00 am for This Person (Rental Start)");
                dlg.ContinueButtonClick();
                AssertionPoint assertFeeCorrect = new AssertionPoint();
                assertFeeCorrect.Message = "Fee is correct in cart";
                assertFeeCorrect.Pass = GlobalSalesCart.Instance.TotalAmount == "$ 35.00";
                assertsAll.Add(assertFeeCorrect);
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
        public void RentalItemBasicRegistration()
        {
            int caseId = 1632;

            currentSession.CurrentUI = Session.UI.Modern;
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                // set up test instance data
                // This uses the same data set as the corresponding WebTrac test whose name is in the path
                dbs.RunLoadTestData("WebTracTests\\WebtracRentalItemTests\\WebTracRentalItemRegistrationBasic");

                // instance data for comparisons and selections.
                RentalItemInfo rentalItemExpected = new RentalItemInfo();
                rentalItemExpected.Code = "Kayak";
                rentalItemExpected.LongDesc = "Kayak long desc";
                rentalItemExpected.ShortDesc = "Kayak short desc";
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "Stephanie";
                household.PrimaryLastName = "Stowe";
                household.WebTracUserName = "sstowe";
                household.WebTracPassword = "abc";

                // Open RecTrac and perform transaction
                currentSession.RecTracOpenStandard();
                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.AddRentalItemToCart(rentalItemExpected.Code);
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                // Household inquiry to demonstrate 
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
                dbs.RunRemoveTestData();
                TestContext.WriteLine(assertPresent.Short);
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertPresent.Pass);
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
