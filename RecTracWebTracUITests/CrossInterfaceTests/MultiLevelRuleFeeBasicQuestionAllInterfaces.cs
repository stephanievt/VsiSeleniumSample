using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;
using RecTracWebTracSeleniumObjects.WebTracActions;
using Resulter;

namespace RecTracWebTracUITests.CrossInterfaceTests
{
    [TestClass]
    public class MultiLevelRuleFeeBasicQuestionAllInterfaces
    {
        private Session currentSession;
        private DBSetup dbs;
        private int runId;
        private readonly TestConfig testConfig = TestConfigurator.GetConfig;

        //Pages
        private IWebtracActivitySearchPage webActivitySearchPage;
        private IWebTracPageCommon webTracPageCommon;
        private IWebTracFamilyMemberSelectionOnCheckout webTracFamilyMemberSelection;
        private IWebTracProcessingPromptsandQuestions webTracQuestions;
        private IWebtracShoppingCartAndCheckout webtracShoppingCartAndCheckout;
        

        // common actions
        //TODO: Decide if these should be local. Probably
        private WebTracAuthActions webAuth;
        private WebtracSearchActions webSearchAct;
        private WebtracCheckoutUIActions webTracCheckoutActions;

        //Assertions holder
        private AssertionPoints assertsAll;

        // All the data for the tests in this class are the same.
        private HouseholdInfo household = new HouseholdInfo(); 
        private HouseholdMemberInfo babyMember = new HouseholdMemberInfo();
        private ActivityInfo activity;
        private ActivitySectionInfo sectionWip;
        private ActivitySectionsInfo exprectedActivitySections;
        private Questions expectedQuestions = new Questions();
        //TODO We don't need the individual questions before add to collection. Move down to inittest
        Question expectedQuestion = new Question();
        private FeesInfo expectedFees = new FeesInfo();
        private GLDistributionRecords expectedGlRecords = new GLDistributionRecords();
        
        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void aaaTestInit()
        {
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            currentSession = new Session(testConfig);
            
            runId = currentSession.RunIdForReleaseRun;
            assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            household.PrimaryLastName = "Doe";
            household.PrimaryFirstName = "Jane";
            household.WebTracUserName = "jdoe";
            household.WebTracPassword = "abc";
            babyMember.FirstName = "Baby";
            babyMember.LastName = "Doe";
            household.HouseholdMembers.Add(babyMember);



            activity = new ActivityInfo();
            sectionWip = new ActivitySectionInfo(activity);
            exprectedActivitySections = new ActivitySectionsInfo();
            activity.ActivityCode = "Dance fitness";

            // section 1
            sectionWip.SectionCode = "DF0001";
            DateTime wipDate = DateTime.Today.AddDays(1);
            sectionWip.BeginDate = wipDate;
            sectionWip.EndDate = wipDate;
            sectionWip.Status = ActivitySectionInfo.SectionStatus.Enrolled;
            sectionWip.TotalAmount = "$ 40.06";
            sectionWip.TotalPaid = "40.06";
            sectionWip.TotalDue = "0.00";
            exprectedActivitySections.AddActivitySectionInfo(sectionWip);

            // section 2
            sectionWip = new ActivitySectionInfo(activity);
            sectionWip.SectionCode = "DF2";
            wipDate = DateTime.Today.AddDays(8);
            sectionWip.BeginDate = wipDate;
            sectionWip.EndDate = wipDate;
            sectionWip.Status = ActivitySectionInfo.SectionStatus.Enrolled;
            sectionWip.TotalAmount = "$ 40.06";
            sectionWip.TotalPaid = "40.06";
            sectionWip.TotalDue = "0.00";
            exprectedActivitySections.AddActivitySectionInfo(sectionWip);

            // section 3
            sectionWip = new ActivitySectionInfo(activity);
            sectionWip.SectionCode = "DF3";
            wipDate = DateTime.Today.AddDays(15);
            sectionWip.BeginDate = wipDate;
            sectionWip.EndDate = wipDate;
            sectionWip.Status = ActivitySectionInfo.SectionStatus.Enrolled;
            sectionWip.TotalAmount = "$ 40.06";
            sectionWip.TotalPaid = "40.06";
            sectionWip.TotalDue = "0.00";
            exprectedActivitySections.AddActivitySectionInfo(sectionWip);

            // section 4
            sectionWip = new ActivitySectionInfo(activity);
            sectionWip.SectionCode = "DF4";
            wipDate = DateTime.Today.AddDays(22);
            sectionWip.BeginDate = wipDate;
            sectionWip.EndDate = wipDate;
            sectionWip.Status = ActivitySectionInfo.SectionStatus.Enrolled;
            sectionWip.TotalAmount = "$ 40.06";
            sectionWip.TotalPaid = "40.06";
            sectionWip.TotalDue = "0.00";
            exprectedActivitySections.AddActivitySectionInfo(sectionWip);

            //section 5
            sectionWip = new ActivitySectionInfo(activity);
            sectionWip.SectionCode = "DF5";
            wipDate = DateTime.Today.AddDays(29);
            sectionWip.BeginDate = wipDate;
            sectionWip.EndDate = wipDate;
            sectionWip.Status = ActivitySectionInfo.SectionStatus.Enrolled;
            sectionWip.TotalAmount = "$ 40.06";
            sectionWip.TotalPaid = "40.06";
            sectionWip.TotalDue = "0.00";
            exprectedActivitySections.AddActivitySectionInfo(sectionWip);

            // section 6
            sectionWip = new ActivitySectionInfo(activity);
            sectionWip.SectionCode = "DF6";
            wipDate = DateTime.Today.AddDays(36);
            sectionWip.BeginDate = wipDate;
            sectionWip.EndDate = wipDate;
            sectionWip.Status = ActivitySectionInfo.SectionStatus.Enrolled;
            sectionWip.TotalAmount = "$ 40.06";
            sectionWip.TotalPaid = "40.06";
            sectionWip.TotalDue = "0.00";
            exprectedActivitySections.AddActivitySectionInfo(sectionWip);

            //section 7
            sectionWip = new ActivitySectionInfo(activity);
            sectionWip.SectionCode = "DF7";
            wipDate = DateTime.Today.AddDays(43);
            sectionWip.BeginDate = wipDate;
            sectionWip.EndDate = wipDate;
            sectionWip.Status = ActivitySectionInfo.SectionStatus.Enrolled;
            sectionWip.TotalAmount = "$ 40.06";
            sectionWip.TotalPaid = "40.06";
            sectionWip.TotalDue = "0.00";
            exprectedActivitySections.AddActivitySectionInfo(sectionWip);

            expectedQuestion.QuestionText = "Reservation Purpose";
            expectedQuestion.ElementEntryType = Question.EntryType.Textbox;
            expectedQuestion.Answer = "This is the reservation purpose answer.";
            expectedQuestions.Add(expectedQuestion);

            expectedQuestion = new Question();
            expectedQuestion.QuestionText = "Reservation Maintenance Code";
            expectedQuestion.ElementEntryType = Question.EntryType.DropDown;
            expectedQuestions.Add(expectedQuestion);

            expectedQuestion = new Question();
            expectedQuestion.QuestionText = "Reservation Maintenance Comments";
            expectedQuestion.ElementEntryType = Question.EntryType.Textarea;
            expectedQuestion.Answer = "Reservation maintenance comments example";
            expectedQuestions.Add(expectedQuestion);

            // Fees
            FeeInfo wipFee = new FeeInfo();
            wipFee.Status = "Charge";
            wipFee.Description = "Fee per section";
            wipFee.FeeAmount = (decimal) 30.06;
            wipFee.FeePaid = (decimal) 30.06;
            expectedFees.Add(wipFee);
            wipFee = new FeeInfo();
            wipFee.Status = "Charge";
            wipFee.Description = "Module level surfee";
            wipFee.FeeAmount = 10;
            wipFee.FeePaid = 10;
            expectedFees.Add(wipFee);

            //GL Distribution records
            GLDistributionRecord wipGlRecord = new GLDistributionRecord();
            wipGlRecord.GlCode = 1245698;
            wipGlRecord.PayCode = PayCodes.DefaultPayCodes.GetByCode("02");
            wipGlRecord.Amount = (decimal) 10.00;
            wipGlRecord.DebitCredit = GLDistributionRecord.GlDebitCredit.Credit;
            expectedGlRecords.Add(wipGlRecord);

            wipGlRecord = new GLDistributionRecord();
            wipGlRecord.GlCode = 1245698;
            wipGlRecord.PayCode = PayCodes.DefaultPayCodes.GetByCode("02");
            wipGlRecord.Amount = (decimal)30.00;
            wipGlRecord.DebitCredit = GLDistributionRecord.GlDebitCredit.Credit;
            expectedGlRecords.Add(wipGlRecord);

            wipGlRecord = new GLDistributionRecord();
            wipGlRecord.GlCode = 1245698;
            wipGlRecord.PayCode = PayCodes.DefaultPayCodes.GetByCode("02");
            wipGlRecord.Amount = (decimal).06;
            wipGlRecord.DebitCredit = GLDistributionRecord.GlDebitCredit.Credit;
            expectedGlRecords.Add(wipGlRecord);

        }



        [TestMethod]
        public void MultiLevelRuleFeeBasicQuestionRecTrac()
        {
            int caseId = 4167;



            // Test data
            // fee amounts
            string cartItemTotalDue = "$ 40.06";
            string totalDue = "$ 280.42";


            string activityCode = exprectedActivitySections[0].ActivityInfo.ActivityCode;
            
           
            // actions
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();

            dbs.RunLoadTestData("CrossInterfaceTests\\MultiLevelRuleFeeBasicQuestion");
            try
            {
                currentSession.RecTracOpenStandard();
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActivityActions.AddAllSectionsForActivitytoCart(activityCode);

                AssertionPoint assertPrimaryPresent = new AssertionPoint();
                assertPrimaryPresent.Message =
                    "The primary family member with the correct age for the rule is present.";
                assertPrimaryPresent.Pass = GlobalSalesSelectionMatrix.Instance.FamilyMemberPresent(
                    household.PrimaryFirstName,
                    household.PrimaryLastName);
                assertsAll.Add(assertPrimaryPresent);

                AssertionPoint assertBabyNotPresent = new AssertionPoint();
                assertBabyNotPresent.Message =
                    "Family member that does not match age rule is not present in the selection.";
                assertBabyNotPresent.Pass =
                    !GlobalSalesSelectionMatrix.Instance.FamilyMemberPresent(household.HouseholdMembers[1].FirstName,
                        household.HouseholdMembers[1].LastName);
                assertsAll.Add(assertBabyNotPresent);

                GlobalSalesSelectionMatrix.Instance.SelectAllForMember(household.PrimaryFirstName,
                    household.PrimaryLastName);
                GlobalSalesSelectionMatrix.Instance.ContinueButtonClick();


                // Pages that are dynamically created this way cannot be instantiated at the beginning of the page. 
                // This guy relies on the page being present to create correctly.
                AddToCartQuestionsPanel questionsPanel = new AddToCartQuestionsPanel();
                Questions actualQuestions = questionsPanel.Questions;
                AssertionPoint assertQuestionsSame = new AssertionPoint();
                assertQuestionsSame.Message = "Expected expectedQuestions present.";
                assertQuestionsSame.Pass = actualQuestions.Equals(expectedQuestions);
                assertsAll.Add(assertQuestionsSame);
                expectedQuestions.MatchExpectedActualProperties(actualQuestions);
                questionsPanel.SetValueWithCopy(actualQuestions);
                
                

                RecTracCartItems actualCartItems = GlobalSalesCart.Instance.AllCartItems;
                int i = 1;
                foreach (RecTracCartItem cartItem in actualCartItems)
                {
                    AssertionPoint assertCartItem = new AssertionPoint();
                    assertCartItem.Message = "Cart item " + Convert.ToString(i) + " values are correct.";
                    assertCartItem.Pass = cartItem.Description.StartsWith("Dance fitness short description") &&
                                          cartItem.TotalAmount == cartItemTotalDue &&
                                          cartItem.TotalDue == cartItemTotalDue;
                    assertsAll.Add(assertCartItem);
                    i++;
                }

                AssertionPoint assertTotalDue = new AssertionPoint();
                assertTotalDue.Message = "Total Due in cart is correct.";
                assertTotalDue.Pass = GlobalSalesCart.Instance.TotalDue == totalDue;
                assertsAll.Add(assertTotalDue);

                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();

                currentSession.RecTracCloseStandard();

                MultiLevelRuleFeeBasicQuestionCommonHouseholdInqValidation();
                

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
        public void MultiLevelRuleFeeBasicQuestionWebTracModern()
        {
            int caseId = 4168;

            currentSession.CurrentUI = Session.UI.Modern;

            // pages
            webActivitySearchPage = new WebTracModernActivitySearchPage();
            webTracPageCommon = new WebTracModernPageCommon();
            webTracFamilyMemberSelection = new WebTracModernFamilyMemberSelectionOnCheckout();
            webTracQuestions = new WebTracModernProcessingPromptsandQuestions();
            webtracShoppingCartAndCheckout = new WebTracModernShoppingCartAndCheckout();

            DoMultiLevelRuleFeeBasicQuestionWebTrac(caseId);

        }

        [TestMethod]
        public void MultiLevelRuleFeeBasicQuestionWebTracLegacy()
        {
            int caseId = 4169;

            currentSession.CurrentUI = Session.UI.Legacy;

            // pages
            webActivitySearchPage = new WebTracActivitySearchPage();
            webTracPageCommon = new WebTracPageCommon();
            webTracFamilyMemberSelection = new WebTracFamilyMemberSelectionOnCheckout();
            webTracQuestions = new WebTracProcessingPromptsandQuestions();
            webtracShoppingCartAndCheckout = new WebtracShoppingCartAndCheckout();

            DoMultiLevelRuleFeeBasicQuestionWebTrac(caseId);

        }


        private void DoMultiLevelRuleFeeBasicQuestionWebTrac(int caseId)
        {
            //fee data
            string totalCharge = "$ 280.42";
            string oldBalances = "$ 0.00";

            //actions
            webAuth = new WebTracAuthActions(currentSession);
            webSearchAct = new WebtracSearchActions(currentSession);
            webTracCheckoutActions = new WebtracCheckoutUIActions(currentSession);

            dbs.RunLoadTestData("CrossInterfaceTests\\MultiLevelRuleFeeBasicQuestion");


            
            try
            {
                currentSession.WebtracOpenStandard();
                webAuth.Login(household.WebTracUserName, household.WebTracPassword);

                webSearchAct.LoadActivitySearch();
                webActivitySearchPage.SetActivityNumberFilter(exprectedActivitySections[0].ActivityInfo.ActivityCode);
                webActivitySearchPage.DisplayOption = DisplayOptions.Detail;
                webActivitySearchPage.DoSearch();

                ActivitySectionsInfo actualSections = webActivitySearchPage.GetResultsActivitySectionsDetailView();
                foreach (var section in actualSections)
                {
                    section.AddToCartButton.Click();
                }

                webTracPageCommon.ClickAddToCartIfPresent();

                //family member selection
                AssertionPoint assertFamilyMemberSelectionDisplayed = new AssertionPoint();
                assertFamilyMemberSelectionDisplayed.Message = "Family Member Selection is displayed.";
                assertFamilyMemberSelectionDisplayed.Pass = webTracFamilyMemberSelection.Displayed;
                assertsAll.Add(assertFamilyMemberSelectionDisplayed);

                HouseholdMembersInfo actualMembers = webTracFamilyMemberSelection.Members;

                AssertionPoint assertMemberCorrect = new AssertionPoint();
                assertMemberCorrect.Message =
                    "Family memeber that passes age rule is displayed. Member that does not is not displayed.";
                assertMemberCorrect.Pass = actualMembers.Count == 1 && actualMembers[0].FirstName == "Jane";
                assertsAll.Add(assertMemberCorrect);

                foreach (Element clickable in actualMembers[0].AllWebTracSelectableForPurchasableItem)
                {
                    clickable.Click();
                }


                webTracFamilyMemberSelection.ContinueClick();

                // expectedQuestions
                Questions actualQuestions = webTracQuestions.Questions;
                AssertionPoint assertQuestionsCorrect = new AssertionPoint();
                assertQuestionsCorrect.Message = "The correct expectedQuestions are displayed.";
                assertQuestionsCorrect.Pass = actualQuestions.Equals(expectedQuestions);
                assertsAll.Add(assertQuestionsCorrect);
                expectedQuestions.MatchExpectedActualProperties(actualQuestions);
                webTracQuestions.SetValueWithCopy(actualQuestions);

                webtracShoppingCartAndCheckout.ClickProceedToCheckout();
                AssertionPoint assertCheckoutNewCharges = new AssertionPoint();
                assertCheckoutNewCharges.Message = "All charges values are correct on checkout screen.";
                assertCheckoutNewCharges.Pass = webtracShoppingCartAndCheckout.NewCharges == totalCharge &&
                                                webtracShoppingCartAndCheckout.OldBalances == oldBalances &&
                                                webtracShoppingCartAndCheckout.TotalHouseholdBalance == totalCharge &&
                                                webtracShoppingCartAndCheckout.AmountToday == totalCharge;

                assertsAll.Add(assertCheckoutNewCharges);

                webTracCheckoutActions.PaymentMethod = PaymentMethods.PaymentMethod.Cash;
                webTracCheckoutActions.HomePhone = "8025551212";
                webTracCheckoutActions.CheckOut(true, true);

                currentSession.CloseBrowser();

                MultiLevelRuleFeeBasicQuestionCommonHouseholdInqValidation();

                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);

            }
            catch (AssertFailedException
            ) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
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
        /// This is the same validation for all three other tests for RecTrac and WebTrac modern and legacy.
        /// </summary>
        private void MultiLevelRuleFeeBasicQuestionCommonHouseholdInqValidation()
        {


            // actions
            HouseholdInquiryUIActions hsInqActs = new HouseholdInquiryUIActions();
            currentSession.RecTracOpenStandard();
            hsInqActs.Navigate();
            hsInqActs.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
            hsInqActs.LoadActivityHistory();

            // Actual sections present in inquiry match expected.
            ActivitySectionsInfo actualSections = InquiryModuleHouseholdActivitySection.GetSectionsFromGridHousehold();
            AssertionPoint assertInqSections = new AssertionPoint();
            assertInqSections.Message =
                "Activity sections registered are found in Household inquiry activity section inquiry.";
            assertInqSections.Pass = exprectedActivitySections.MatchExpectedToSectionInquiry(actualSections);
            assertsAll.Add(assertInqSections);

            
            // Assert that the actual sections collection is equal to the expected
            AssertionPoint assertSectionsEqual = new AssertionPoint();
            assertSectionsEqual.Message =
                "Activity section values (Activity code, section code, begin date, end date, status, total amount, total paid and total due are equal to expected.";
            assertSectionsEqual.Pass = actualSections.Equals(exprectedActivitySections);
            assertsAll.Add(assertSectionsEqual);


            // For each section, open Fee and GL inquiry and assert that the fee records and GL records are correct as expected, FOR EACH SECTION.
            // check questions
            for (int i = 0; i < actualSections.Count; i++)
            {

                // fees and gl
                InquiryModuleHouseholdActivitySection.SelectSectionFileLinkCode(actualSections[i]);

                InquiryModuleHouseholdActivitySection.FeeGlButtonClick();

                FeesInfo actualFeesForCurrentSection = InquiryModuleSAFeeGLDistribution.Instance.GetListedFees();
                AssertionPoint assertFeesForSection = new AssertionPoint();
                assertFeesForSection.Message =
                    "Fees are correct (description, status, fee amount, fee paid) are correct for section " +
                    actualSections[i].SectionCode;
                assertFeesForSection.Pass = expectedFees.Equals(actualFeesForCurrentSection);
                assertsAll.Add(assertFeesForSection);


                //Get GL Distribution records
                GLDistributionRecords actualDistributionRecords =
                    InquiryModuleSAFeeGLDistribution.Instance.GetGlDistributionRecords();

                AssertionPoint assertGlRecordsSame = new AssertionPoint();
                assertGlRecordsSame.Message = "GL Records are correct for section " + actualSections[i].SectionCode;
                assertGlRecordsSame.Pass = actualDistributionRecords.Equals(expectedGlRecords);
                assertsAll.Add(assertGlRecordsSame);
                InquiryModuleSAFeeGLDistribution.Instance.BackButtonClick();

                InquiryModuleHouseholdActivitySection.SelectSectionFileLinkCode(actualSections[i]);
                InquiryModuleHouseholdActivitySection.QuestionsAnswersButtonClick();

                DialogPreviewQuestionsShippedQuestions dlgQuestion = new DialogPreviewQuestionsShippedQuestions();
                Questions actualQuestions = new Questions();
                Question questionWip = new Question();
                questionWip.QuestionText = "Reservation Purpose";
                questionWip.ElementEntryType = Question.EntryType.Textbox;
                questionWip.Answer = dlgQuestion.ReservationPurposeAnswer;
                actualQuestions.Add(questionWip);

                if (dlgQuestion.ReservationMaintenanceCodeVisible)
                {
                    questionWip = new Question();
                    questionWip.QuestionText = "Reservation Maintenance Code";
                    questionWip.ElementEntryType = Question.EntryType.DropDown;
                    actualQuestions.Add(questionWip);
                }


                questionWip = new Question();
                questionWip.QuestionText = "Reservation Maintenance Comments";
                questionWip.ElementEntryType = Question.EntryType.Textarea;
                questionWip.Answer = "Reservation maintenance comments example";
                actualQuestions.Add(expectedQuestion);


                AssertionPoint assertQuestion = new AssertionPoint();
                assertQuestion.Message = "Questions are correct for section " + actualSections[i];
                assertQuestion.Pass = actualQuestions.Equals(expectedQuestions);
                assertsAll.Add(assertQuestion);
                dlgQuestion.CloseButtonClick();


            }

            currentSession.RecTracCloseStandard();
        }
    }
}
