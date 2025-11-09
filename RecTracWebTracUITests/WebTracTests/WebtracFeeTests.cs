using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracAutoHelpers;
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
    public class WebtracFeeTests
    {
        public TestContext TestContext { get; set; }

        TestConfig testConfig = TestConfigurator.GetConfig;
        private int runId;
        private Session currentSession;

        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
            }

        [TestMethod]

        public void ChargePendingFeesModernUI()
        {
            currentSession.CurrentUI = Session.UI.Modern;

            //pages 
            IWebTracFacilitySearch facilitySearchPage = new WebTracModernFacilitySearch();
            IWebTracPageCommon pageCommon = new WebTracModernPageCommon();
            IWebTracProcessingPromptsandQuestions webTracProcessingPromptsPage = new WebTracModernProcessingPromptsandQuestions();

            DoChargePendingFees(facilitySearchPage, pageCommon, webTracProcessingPromptsPage);
        }

        [TestMethod]

        public void ChargePendingFeesLegacyUI()
        {
            currentSession.CurrentUI = Session.UI.Legacy;

            //pages 
            IWebTracFacilitySearch facilitySearchPage = new WebTracFacilitySearch();
            IWebTracPageCommon pageCommon = new WebTracPageCommon();
            IWebTracProcessingPromptsandQuestions webTracProcessingPromptsPage = new WebTracProcessingPromptsandQuestions();
            DoChargePendingFees(facilitySearchPage, pageCommon, webTracProcessingPromptsPage);
        }
        private void DoChargePendingFees(IWebTracFacilitySearch facilitySearchPage, IWebTracPageCommon pageCommon, IWebTracProcessingPromptsandQuestions webTracProcessingPromptsPage)
        {
            int caseId = 1899;
            DateTime dateForSale = DateTime.Today.AddDays(5);
            string feePurchase = "$ 10.00";
            string feeOwed = "$ 40.00";

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityCode = "Test Da Fees";
            facility.Description = "Test Da Fees short @";

            HouseholdInfo household = new HouseholdInfo();
            household.WebTracUserName = "498";
            household.WebTracPassword = "abc";
            household.PrimaryLastName = "LastName";

            
            

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            try
            {
                //same data as charge pending fees test in RecTrac
                dbs.RunLoadTestData("FeesTests\\ChargePendingFees");


                //actions
                WebTracAuthActions authActions = new WebTracAuthActions(currentSession);
                WebtracSearchActions searchActions = new WebtracSearchActions(currentSession);


                currentSession.WebtracOpenStandard();
                authActions.Login(household.WebTracUserName, household.WebTracPassword);

                searchActions.LoadFacilitySearch();
                facilitySearchPage.SetSearchDate(dateForSale);
                string dateSearchEvidence = BrowserWindow.GetInstance().ScreenShot();
                TestContext.AddResultFile(dateSearchEvidence);
                facilitySearchPage.SelectFacility(facility.Description);
                searchActions.DoSearch();
                FacilitiesInfo facilityInfo = facilitySearchPage.GetFacilitiesFromList();
                facilityInfo[0].ClickableOnPage.Click();


                pageCommon.ClickAddtoCartIfPresent();

                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);
                webTracProcessingPromptsPage.ContinueButtonClick();
                checkout.HomePhone = "8025551212";
                checkout.PaymentMethod = PaymentMethods.PaymentMethod.Cash;
                checkout.CheckOut();
                currentSession.CloseBrowser();


                currentSession.RecTracOpenStandard();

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
                //TransactHistoriesInfo histories = transActInq.GetTransactionForItemDescription(transactHistoryDesc);
                TransactHistoriesInfo histories = transActInq.GetTransactionsFromPage();
                string hist = BrowserWindow.GetInstance().ScreenShot();
                TestContext.AddResultFile(hist);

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
                    histories[2].TransactDate == GeneralHelpers.GetDateStringFromDateTime(DateTime.Today) &&
                    histories[2].Fee == feeOwed &&
                    histories[2].Transaction == "Pending Fees";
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
                string sImage = BrowserWindow.GetInstance().ScreenShot();
                TestContext.AddResultFile(sImage);
                currentSession.CloseBrowser();
                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail(e.Message, e.StackTrace);

            }
            
        }

    }
}
