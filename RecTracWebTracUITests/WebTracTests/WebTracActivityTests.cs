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
using System;
using System.Globalization;

namespace RecTracWebTracUITests.WebTracTests
{
    [TestClass]
    public class WebTracActivityTests
    {
        // pages
        private IWebtracActivitySearchPage byActivitySearchPagePage;
        IWebtracShoppingCartAndCheckout cartAndCheckout;
        IWebTracPageCommon commonPage;
        private Session currentSession;
        private DBSetup dbs;
        IWebTracFeesOnCheckoutProcess feesSelectionPage;
        HouseholdInfo household;
        IWebTracLogin loginPage;
        IWebTracFamilyMemberSelectionOnCheckout memberSelectionPage;
        IWebTracProcessingPromptsandQuestions processingPrompts;
        private int runId;
        readonly TestConfig testConfig = TestConfigurator.GetConfig;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void aaaTestInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
        }

        /// <summary>
        ///   <para>
        /// This is the method called by both modern and legacy UI tests to test checking out for an activity search by age and reserve for the adult activity section.</para>
        ///   <para>
        ///     <strong>Data:</strong>
        ///   </para>
        ///   <para>Household with an adult primary member and a baby member as defined by their birth dates.</para>
        ///   <para>Same activities as <see cref="M:RecTracWebTracUITests.WebTracTests.WebTracActivityTests.WebTracActivitySearchAgeDoTest"/> </para>
        ///   <para>
        ///     <strong>Steps:</strong>
        ///   </para>
        ///   <list type="number">
        ///     <item>Navigate to activity searc.</item>
        ///     <item>Do search.</item>
        ///     <item>Add adult activity section to cart.</item>
        ///     <item>Confirm login page displayed.</item>
        ///     <item>Login as primary household member (adult)</item>
        ///     <item>Confirm adult member present for selection on member selection page.</item>
        ///     <item>Confirm baby member is not present for selection on member selection page.</item>
        ///     <item>Select activity section from selection on member selection page.</item>
        ///     <item>Complete purchase of activity registration.</item>
        ///     <item>Close WebTrac. </item>
        ///     <item>Open RecTrac.</item>
        ///     <item>Navigate to household inquiry for this household then Activity History.</item>
        ///     <item>Confirm this activity is present in household member list.</item>	


        ///   </list>
        /// </summary>
        private void DoCheckOutSequenceForActivityByAgeAdult(int caseId)
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                HouseholdInquiryUIActions householdInquiryActs = new HouseholdInquiryUIActions();

                string activityCode = "Swim lessons";

                // household for login
                household = new HouseholdInfo();
                household.PrimaryLastName = "Else";
                household.PrimaryFirstName = "Someone";
                household.WebTracUserName = "else";
                household.WebTracPassword = "abc";
                HouseholdMemberInfo baby = new HouseholdMemberInfo();
                baby.FirstName = "Baby";
                baby.LastName = "Else";
                household.HouseholdMembers.Add(baby);


                dbs.RunLoadTestData(
                    "\\WebTracTests\\WebTracActivitySearchTests\\WebTracActivityAgeSearchAndProcessTests");
                currentSession.DoDelayForTimerPoll();
                //Assertions holder

                // info for expected values
                ActivityInfo activity = new ActivityInfo();
                activity.ActivityCode = "Swim lessons";

                ActivitySectionInfo sectionAdult = new ActivitySectionInfo();
                sectionAdult.ActivityInfo = activity;
                sectionAdult.SectionCode = "Adult swim";
                sectionAdult.ShortDescription = "ZZDefault Activity Section";
                sectionAdult.AvailableToPatronListView = ActivitySectionInfo.PatronAvailability.Available;
                sectionAdult.BeginTime = sectionAdult.SetBeginTimeByText("2", "00", GeneralHelpers.AmPm.pm);
                sectionAdult.EndTime = sectionAdult.SetEndTimeByText("3", "00", GeneralHelpers.AmPm.pm);

                currentSession.WebtracOpenStandard();
                WebtracSearchActions searchActions = new WebtracSearchActions(currentSession);
                searchActions.LoadActivitySearch();
                byActivitySearchPagePage.SetActivityNumberFilter(activity.ActivityCode);
                searchActions.DoSearch();


                ActivitySectionsInfo activitySectionsInfoActual =
                    byActivitySearchPagePage.GetResultsActivitySectionsDetailView();
                ActivitySectionInfo adultSection =
                    activitySectionsInfoActual.GetSectionBySectionCode(sectionAdult.SectionCode);
                

                // assert fee page displayed for modern only
                if (currentSession.CurrentUI == Session.UI.Modern)
                {
                    adultSection.ActivityCodeLink.Click();

                    AssertionPoint assertFeeDisplayed = new AssertionPoint();
                    assertFeeDisplayed.Short = "Fee selection page displayed.";
                    assertFeeDisplayed.Pass = feesSelectionPage.Displayed;
                    assertsAll.Add(assertFeeDisplayed);

                    feesSelectionPage.AddSelectionToListClick();

                    
                }
                else
                {
                    adultSection.AddToCartButton.Click();
                }

                commonPage.ClickAddtoCartIfPresent();




                // assert login page displayed
                AssertionPoint assertLoginDisplayed = new AssertionPoint();
                assertLoginDisplayed.Short = "Login page displayed.";
                assertLoginDisplayed.Pass = loginPage.Visible;
                assertsAll.Add(assertLoginDisplayed);


                // do login 
                WebTracAuthActions authActions = new WebTracAuthActions(currentSession);
                authActions.Login(household.WebTracUserName, household.WebTracPassword);

                HouseholdMembersInfo membersOnScreen = memberSelectionPage.Members;

                AssertionPoint assertAdultPresent = new AssertionPoint();
                assertAdultPresent.Short = "Adult member available in selection of members to purchase.";
                assertAdultPresent.Pass = household.MemberExists(membersOnScreen[0]);
                assertsAll.Add(assertAdultPresent);

                AssertionPoint assertBabyNotPresent = new AssertionPoint();
                assertBabyNotPresent.Short = "Baby member is not present in selection of members to purchase.";
                bool babyNotFound = true;
                foreach (var member in membersOnScreen)
                {
                    if (member.FirstName == "Baby" && member.LastName == "Else")
                    {
                        babyNotFound = false;
                    }
                }

                membersOnScreen[0].FirstWebTracSelectableForPurchasableItem.Click();

                assertBabyNotPresent.Pass = babyNotFound;
                assertsAll.Add(assertBabyNotPresent);

                memberSelectionPage.ContinueClick();
                processingPrompts.ContinueButtonClick();
                cartAndCheckout.ClickProceedToCheckout();
                cartAndCheckout.SetBillPhone("8025551212");
                cartAndCheckout.ClickContinueCheckout();

                currentSession.CloseBrowser();

                // go to household inquiry and confirm that the activity is registered
                currentSession.RecTracOpenStandard();
                householdInquiryActs.Navigate();
                householdInquiryActs.SelectHousehold(household.PrimaryLastName,
                    HouseholdInfo.LookupType.HouseholdLastName);
                householdInquiryActs.LoadActivityHistory();

                AssertionPoint assertRegistration = new AssertionPoint();
                assertRegistration.Short = "Activity registration appears in inquiry.";
                assertRegistration.Pass =
                    InquiryModuleHousehold.Instance.IsActivityHistoryExistsByAllCodes(activityCode);
                assertsAll.Add(assertRegistration);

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

        private void DoWebTracEnrollByDayRegistrationCalendarDisplay(int caseId)
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                string dataFolder =
                    "WebTracTests\\WebTracEnrollByDayTests\\WebTracEnrollByDayRegistrationCalendarDisplay6899379";
                dbs.RunLoadTestData(dataFolder);
                currentSession.DoDelayForTimerPoll();
                

                // TEST VALUE(S)
                const int maxCount = 10;

                #region Pre-req data objects for compare

                // This is the AVAILABLE activity and section for the ultimate assertions of the test.
                ActivityInfo activityInfoAvail = new ActivityInfo();
                activityInfoAvail.ActivityCode = "CodeForAVAILActivity";
                ActivitySectionInfo activitySectionInfoAvail = new ActivitySectionInfo(activityInfoAvail)
                {
                    SectionCode = activityInfoAvail.ActivityCode,
                    ShortDescription = "short description " + activityInfoAvail.ActivityCode,
                    LongDescription = " long description " + activityInfoAvail.ActivityCode,
                    OverallMaxCount = maxCount,
                    AllowEnrollmentsByDay = true,
                    AvailableToPatronListView =
                        ActivitySectionInfo.PatronAvailability
                            .CheckAvailability, //change in webtrac behavior where Check Availability will display
                    AvailableToPatronCalendarView = ActivitySectionInfo.PatronAvailability.Available,
                    AllDays = true,
                    DisplayBackgroundColor = ElementVisibility.Color.LightGreen // This is the EXPECTED color
                };



                // This it the UNAVAILABLE activity and section for the ultimate assertions of the test.
                ActivityInfo activityInfoUnavail = new ActivityInfo();
                activityInfoUnavail.ActivityCode = "CodeforUNAVAILActivity";
                ActivitySectionInfo activitySectionInfoUnavail = new ActivitySectionInfo(activityInfoUnavail)
                {
                    SectionCode = activityInfoUnavail.ActivityCode,
                    ShortDescription = "short description " + activityInfoUnavail.ActivityCode,
                    LongDescription = " long description " + activityInfoUnavail.ActivityCode,
                    OverallMaxCount = 0,
                    AllowEnrollmentsByDay = true,
                    AvailableToPatronListView = ActivitySectionInfo.PatronAvailability.CheckAvailability,
                    AvailableToPatronCalendarView = ActivitySectionInfo.PatronAvailability.Unavailable,
                    AllDays = true,
                    DisplayBackgroundColor = ElementVisibility.Color.Blue // This is the EXPECTED color
                };


                #endregion

                #region Navigate to WebTrac, login, perform search for details and assert that the activity section is found

                // Load webtrac...
                currentSession.WebtracOpenStandard();

                // Do activity search
                WebtracSearchActions searchAction = new WebtracSearchActions(currentSession);
                searchAction.LoadActivitySearch();
                byActivitySearchPagePage.SetLocationFilter(DefaultDataValuesConstants.Instance.FacilityLocation);
                searchAction.DoSearch();

                // List of actual sections on the page's results are compared to the expected results 
                ActivitySectionsInfo activitySectionsInfoActual =
                    byActivitySearchPagePage.GetResultsActivitySectionsDetailView();
                AssertionPoint assertAvailPresentDetailView = new AssertionPoint();
                assertAvailPresentDetailView.Short = "Available section displays in detail view";
                assertAvailPresentDetailView.Pass =
                    activitySectionsInfoActual.IsSectionPresentWithListViewAvailabilityCheck(activitySectionInfoAvail);
                assertsAll.Add(assertAvailPresentDetailView);

                AssertionPoint assertUnAvailPresentDetailView = new AssertionPoint();
                assertUnAvailPresentDetailView.Short = "UnAvailable section displays in detail view";
                assertUnAvailPresentDetailView.Pass =
                    activitySectionsInfoActual
                        .IsSectionPresentWithListViewAvailabilityCheck(activitySectionInfoUnavail);
                assertsAll.Add(assertUnAvailPresentDetailView);

                #endregion

                #region Switch to calendar view and assert


                byActivitySearchPagePage.DisplayOption = DisplayOptions.Calendar;
                byActivitySearchPagePage.DoSearch();

                #endregion

                // Displays correctly -UnAvailable is blue, Available is green.
                // Check for today only that there is a section available with desired info
                ActivitySectionsInfo actualResults = byActivitySearchPagePage.GetDayResultsCalendarView(DateTime.Today);
                AssertionPoint assertAvailCalendar = new AssertionPoint();
                assertAvailCalendar.Short = "Available section calendar view.";
                assertAvailCalendar.Pass =
                    actualResults.IsSectionPresentWithCalendarViewAvailabilityCheck(activitySectionInfoAvail);
                assertsAll.Add(assertAvailCalendar);

                AssertionPoint assertUnAvailCalendar = new AssertionPoint();
                assertUnAvailCalendar.Short = "UnAvailable section calendar view.";
                assertUnAvailCalendar.Pass =
                    actualResults.IsSectionPresentWithCalendarViewAvailabilityCheck(activitySectionInfoUnavail);
                assertsAll.Add(assertUnAvailCalendar);

                // Today plus one day (tomorrow)
                actualResults = byActivitySearchPagePage.GetDayResultsCalendarView(DateTime.Today.AddDays(1));
                AssertionPoint assertAvailTomorrow = new AssertionPoint();
                assertAvailTomorrow.Short = "Tomorrow display in calendar; available.";
                assertAvailTomorrow.Pass =
                    actualResults.IsSectionPresentWithCalendarViewAvailabilityCheck(activitySectionInfoAvail);
                assertsAll.Add(assertAvailTomorrow);

                AssertionPoint assertUnAvailTomorrow = new AssertionPoint();
                assertUnAvailTomorrow.Short = "Tomorrow display in calendar view, UNavailable.";
                assertUnAvailTomorrow.Pass =
                    actualResults.IsSectionPresentWithCalendarViewAvailabilityCheck(activitySectionInfoUnavail);
                assertsAll.Add(assertUnAvailTomorrow);

                // Next month click
                byActivitySearchPagePage.NextMonthClick();
                AssertionPoint assertNextMonthHeader = new AssertionPoint();
                assertNextMonthHeader.Short = "Header correct after next month click.";
                string nextMonthExpected = DateTime.Today.AddMonths(1).ToString("MMMM");
                assertNextMonthHeader.Pass = (byActivitySearchPagePage.GetCalendarHeaderMonth() ==
                                              nextMonthExpected);
                assertsAll.Add(assertNextMonthHeader);
                string nextMonthShot = BrowserWindow.GetInstance().ScreenShot();
                TestContext.AddResultFile(nextMonthShot);

                // Next year click
                byActivitySearchPagePage.NextYearClick();
                AssertionPoint assertNextYearHeader = new AssertionPoint();
                assertNextYearHeader.Short = "Header correct after next year click.";
                string calYearHeader = byActivitySearchPagePage.GetCalendaryHeaderYear();
                string nextYear;
                if (nextMonthExpected == "January")
                {
                    nextYear = DateTime.Today.AddYears(2).Year.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    nextYear = DateTime.Today.AddYears(1).Year.ToString(CultureInfo.InvariantCulture);
                }

                assertNextYearHeader.Pass = (calYearHeader == nextYear);
                assertsAll.Add(assertNextYearHeader);
                string nextYeayShot = BrowserWindow.GetInstance().ScreenShot();
                TestContext.AddResultFile(nextYeayShot);
                currentSession.CloseBrowser();

                assertsAll.WriteRestultsContext();
                dbs.RunRemoveTestData();
                Assert.IsTrue(assertsAll.Pass, "Test passes all assertion points.");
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
        /// This is the workhorse function for testing the activity search by age which is called by the legacy and modern UI tests.
        /// There are activity sections with age rules. Sections are:
        /// </para>
        ///   <list type="bullet">
        ///     <item>
        ///       <font color="#2a2a2a">Baby - age 0-2.</font>
        ///     </item>
        ///     <item>Adult - age 18-99.</item>
        ///     <item>Ageless - no age rule.</item>
        ///     <item>Full - no age rule and no spots available.</item>
        ///   </list>
        ///   <para>
        ///     <font color="#333333">Steps:</font>
        ///   </para>
        ///   <list type="number">
        ///     <item>Load Activity Search.</item>
        ///     <item>Confirm activities are returned.</item>
        ///     <item>Confirm that all the desired activities (adult, ageless, baby and full) are present in absence of filter.</item>
        ///     <item>Select Age of 1 from filter criteria.</item>
        ///     <item>Do Search.</item>
        ///     <item>Confirm desired activities (baby, ageless and full) are present. </item>
        ///     <item>Confirm adult NOT present.</item>
        ///     <item>Select Age of Adult from filter criteria.</item>
        ///     <item>Do Search.</item>
        ///     <item>Confirm desired activities (adult, ageless and full) are present.</item>
        ///     <item>Confirm baby not present.</item>
        ///   </list>
        /// </summary>
        private void WebTracActivitySearchAgeDoTest(int caseId)
        {
            //Assertions holder
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                dbs.RunLoadTestData(
                    "\\WebTracTests\\WebTracActivitySearchTests\\WebTracActivityAgeSearchAndProcessTests");
                currentSession.DoDelayForTimerPoll();

                // info for expected values
                ActivityInfo activity = new ActivityInfo();
                activity.ActivityCode = "Swim lessons";
                ActivitySectionInfo sectionBaby = new ActivitySectionInfo();
                sectionBaby.ActivityInfo = activity;
                sectionBaby.SectionCode = "Baby swim";
                sectionBaby.ShortDescription = "ZZDefault Activity Section";
                sectionBaby.AvailableToPatronListView = ActivitySectionInfo.PatronAvailability.Available;
                sectionBaby.BeginTime = sectionBaby.SetBeginTimeByText("08", "00", GeneralHelpers.AmPm.am);
                sectionBaby.EndTime = sectionBaby.SetEndTimeByText("9", "00", GeneralHelpers.AmPm.am);

                ActivitySectionInfo sectionAdult = new ActivitySectionInfo();
                sectionAdult.ActivityInfo = activity;
                sectionAdult.SectionCode = "Adult swim";
                sectionAdult.ShortDescription = "ZZDefault Activity Section";
                sectionAdult.AvailableToPatronListView = ActivitySectionInfo.PatronAvailability.Available;
                sectionAdult.BeginTime = sectionAdult.SetBeginTimeByText("2", "00", GeneralHelpers.AmPm.pm);
                sectionAdult.EndTime = sectionAdult.SetEndTimeByText("3", "00", GeneralHelpers.AmPm.pm);

                ActivitySectionInfo sectionAgeless = new ActivitySectionInfo();
                sectionAgeless.ActivityInfo = activity;
                sectionAgeless.SectionCode = "Ageless swim";
                sectionAgeless.ShortDescription = "ZZDefault Activity Section";
                sectionAgeless.AvailableToPatronListView = ActivitySectionInfo.PatronAvailability.Available;
                sectionAgeless.BeginTime = sectionAgeless.SetBeginTimeByText("10", "00", GeneralHelpers.AmPm.am);
                sectionAgeless.EndTime = sectionAgeless.SetEndTimeByText("11", "00", GeneralHelpers.AmPm.am);

                ActivitySectionInfo sectionFull = new ActivitySectionInfo();
                sectionFull.ActivityInfo = activity;
                sectionFull.SectionCode = "Full swim lesson";
                sectionFull.ShortDescription = "Full swim lesson short";
                sectionFull.AvailableToPatronListView = ActivitySectionInfo.PatronAvailability.Full;
                sectionFull.BeginTime = sectionFull.SetBeginTimeByText("8", "0", GeneralHelpers.AmPm.pm);
                sectionFull.EndTime = sectionFull.SetEndTimeByText("9", "0", GeneralHelpers.AmPm.pm);

                

                currentSession.WebtracOpenStandard();
                WebtracSearchActions searchActions = new WebtracSearchActions(currentSession);
                searchActions.LoadActivitySearch();
                byActivitySearchPagePage.SetActivityNumberFilter(activity.ActivityCode);
                searchActions.DoSearch();

                ActivitySectionsInfo activitySectionsInfoActual =
                    byActivitySearchPagePage.GetResultsActivitySectionsDetailView();

                AssertionPoint assertActualSectionsPresent = new AssertionPoint();
                assertActualSectionsPresent.Short =
                    "Prevent misleading fail when no sections are deemed present at all OR the actual failure where none are.";
                assertActualSectionsPresent.Pass = activitySectionsInfoActual.Count > 0;
                assertsAll.Add(assertActualSectionsPresent);

                // Assert all expected are present
                AssertionPoint assertAllPresent = new AssertionPoint();
                assertAllPresent.Short = "All desired sections are present";
                bool bBabyPresent = activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionBaby);
                bool bAdultPresent = activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionAdult);
                bool bAgelessPressent = activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionAgeless);
                bool bFullPresent = activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionFull);
                bool bThisPass = bBabyPresent && bAdultPresent && bAgelessPressent && bFullPresent;
                assertAllPresent.Pass = (bThisPass);
                assertsAll.Add(assertAllPresent);

                // Search for baby- age 1
                byActivitySearchPagePage.SelectAge("1");
                searchActions.DoSearch();
                activitySectionsInfoActual = byActivitySearchPagePage.GetResultsActivitySectionsDetailView();
                AssertionPoint asserBabyPresent = new AssertionPoint();
                asserBabyPresent.Short = "Search by age 1 yields baby present.";
                asserBabyPresent.Pass = (activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionBaby)
                                         && activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionAgeless) &&
                                         activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionFull));

                assertsAll.Add(asserBabyPresent);

                AssertionPoint assertAdultNotPresent = new AssertionPoint();
                assertAdultNotPresent.Short = "Searchby age 1 yields adult not present.";
                assertAdultNotPresent.Pass = (!activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionAdult));

                assertsAll.Add(assertAdultNotPresent);

                // search for adult
                byActivitySearchPagePage.SelectAge("Adult");
                searchActions.DoSearch();
                activitySectionsInfoActual = byActivitySearchPagePage.GetResultsActivitySectionsDetailView();
                AssertionPoint assertAdultPresent = new AssertionPoint();
                assertAdultPresent.Short = "Adult present after adult search.";
                assertAdultPresent.Pass = (activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionAdult)
                                           && activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionAgeless)
                                           && activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionFull));

                assertsAll.Add(assertAdultPresent);
                AssertionPoint assertBabyNotPresent = new AssertionPoint();
                assertBabyNotPresent.Short = "Baby not present after adult search.";
                assertBabyNotPresent.Pass = (!activitySectionsInfoActual.IsSectionPresentWithShortCheck(sectionBaby)
                                             && activitySectionsInfoActual.IsSectionPresentWithShortCheck(
                                                 sectionAgeless));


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

        /// <summary>
        /// Search by age test for WebTrac legacy UI. <see cref="WebTracActivitySearchAgeDoTest"/>
        /// </summary>
        [TestMethod]

        public void WebTracActivitySearchAgeLegacy()
        {
            int caseId = 1546;

            currentSession.CurrentUI = Session.UI.Legacy;
            byActivitySearchPagePage = new WebTracActivitySearchPage();
            WebTracActivitySearchAgeDoTest(caseId);
        }

        /// <summary>
        /// Search by age test for WebTrac modern UI. <see cref="WebTracActivitySearchAgeDoTest"/>
        /// </summary>
        [TestMethod]

        public void WebTracActivitySearchAgeModern()
        {
            int caseId = 1547;

            currentSession.CurrentUI = Session.UI.Modern;
            byActivitySearchPagePage = new WebTracModernActivitySearchPage();
            WebTracActivitySearchAgeDoTest(caseId);

        }

        /// <summary>  This test corresponds with the RecTrac test ActivityStatuses. Only ACTIVE status activity displays in search.</summary>
        [TestMethod]

        public void WebtracActivtyStatusDrivesVisibleOnSearchModern()
        {

            int caseId = 2294;
            //pages 
            byActivitySearchPagePage = new WebTracModernActivitySearchPage();
            currentSession.CurrentUI = Session.UI.Modern;
            DoStatusDrivesVisibleOnSearch(caseId);


        }

        
        [TestMethod]

        public void WebtracActivtySectionStatusDrivesVisibleOnSearcModern()
        {
            int caseId = 2297;

            //pages and session for UI
            byActivitySearchPagePage = new WebTracModernActivitySearchPage();
            currentSession.CurrentUI = Session.UI.Modern;
            DoWebtracActivtySectionStatusDrivesVisibleOnSearch(caseId);

        }
        [TestMethod]

        public void WebtracActivtySectionStatusDrivesVisibleOnSearcLegacy()
        {
            int caseId = 2298;

            //pages and session for UI
            byActivitySearchPagePage = new WebTracActivitySearchPage();
            currentSession.CurrentUI = Session.UI.Legacy;
            DoWebtracActivtySectionStatusDrivesVisibleOnSearch(caseId);

        }

        private void DoWebtracActivtySectionStatusDrivesVisibleOnSearch(int caseId)
        {
            

            DateTime currentDate = DateTime.Today;
            string currentYear = currentDate.Year.ToString();

            ActivityInfo activity = new ActivityInfo();
            activity.ActivityCode = "ThisActivity";

            ActivitySectionInfo sectionActive = new ActivitySectionInfo(activity);
            sectionActive.SectionCode = "ActiveSession";
            sectionActive.ShortDescription = "ActiveSession short desc";
            sectionActive.Year = currentYear;
            sectionActive.BeginDate = DateTime.Today.AddDays(-1);
            sectionActive.SetBeginTimeByText("08", "00", GeneralHelpers.AmPm.am);
            sectionActive.EndDate = sectionActive.BeginDate;
            sectionActive.SetEndTimeByText("09", "00", GeneralHelpers.AmPm.am);
            sectionActive.Status = ActivitySectionInfo.SectionStatus.Active;
            sectionActive.SetAllDays(true);

            ActivitySectionInfo sectionInactive = new ActivitySectionInfo(activity);
            sectionInactive.SectionCode = "InactiveSection";
            sectionInactive.ShortDescription = "InactiveSection short desc";
            sectionInactive.Year = currentYear;
            sectionInactive.BeginDate = DateTime.Today.AddDays(-1);
            sectionInactive.SetBeginTimeByText("09", "00", GeneralHelpers.AmPm.am);
            sectionInactive.EndDate = sectionInactive.BeginDate;
            sectionInactive.SetEndTimeByText("10", "00", GeneralHelpers.AmPm.am);
            sectionInactive.Status = ActivitySectionInfo.SectionStatus.Active;
            sectionInactive.SetAllDays(true);

            ActivitySectionInfo sectionDefault = new ActivitySectionInfo(activity);
            sectionDefault.SectionCode = "DefaultSection";
            sectionDefault.ShortDescription = "DefaultSection short desc";
            sectionDefault.Year = currentYear;
            sectionDefault.BeginDate = DateTime.Today.AddDays(-1);
            sectionDefault.SetBeginTimeByText("09", "00", GeneralHelpers.AmPm.am);
            sectionDefault.EndDate = sectionDefault.BeginDate;
            sectionDefault.SetEndTimeByText("10", "00", GeneralHelpers.AmPm.am);
            sectionDefault.Status = ActivitySectionInfo.SectionStatus.Active;
            sectionDefault.SetAllDays(true);

            ActivitySectionInfo sectionDeleted = new ActivitySectionInfo(activity);
            sectionDeleted.SectionCode = "DeletedSection";
            sectionDeleted.ShortDescription = "DeletedSection short desc";
            sectionDeleted.Year = "2022";
            sectionDeleted.BeginDate = DateTime.Today.AddDays(-1);
            sectionDeleted.SetBeginTimeByText("09", "00", GeneralHelpers.AmPm.am);
            sectionDeleted.EndDate = sectionDeleted.BeginDate;
            sectionDeleted.SetEndTimeByText("10", "00", GeneralHelpers.AmPm.am);
            sectionDeleted.Status = ActivitySectionInfo.SectionStatus.Active;
            sectionDeleted.SetAllDays(true);

            // actions
            WebtracSearchActions searchActions = new WebtracSearchActions(currentSession);

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            dbs.RunLoadTestData("ActivityTests\\ActivitySectionStatuses");
            currentSession.DoDelayForTimerPoll();


            currentSession.WebtracOpenStandard();
            searchActions.LoadActivitySearch();            
            byActivitySearchPagePage.SetActivityNumberFilter(activity.ActivityCode);
            byActivitySearchPagePage.DoSearch();

            ActivitySectionsInfo sectionsActual = byActivitySearchPagePage.GetResultsActivitySectionsDetailView();

            AssertionPoint assertActivePresent = new AssertionPoint();
            assertActivePresent.Message = "Active section is present.";
            assertActivePresent.Pass = sectionsActual.IsSectionPresentNoAvailabilityCheck(sectionActive);
            assertsAll.Add(assertActivePresent);

            currentSession.CloseBrowser();
            dbs.RunRemoveTestData();
            assertsAll.WriteRestultsContext();
            assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
            Assert.IsTrue(assertsAll.Pass);

        }


        /// <summary>  This test corresponds with the RecTrac test ActivityStatuses. Only ACTIVE status activity displays in search.</summary>
        [TestMethod]

        public void WebtracActivtyStatusDrivesVisibleOnSearchLegacy()
        {

            int caseId = 2295;
            //pages 
            byActivitySearchPagePage = new WebTracActivitySearchPage();
            currentSession.CurrentUI = Session.UI.Legacy;
            DoStatusDrivesVisibleOnSearch(caseId);


        }

        private void DoStatusDrivesVisibleOnSearch(int caseId)
        {
            DateTime currentDate = DateTime.Today;
            string currentYear = currentDate.Year.ToString();

            // iinstance data
            ActivityInfo activeActivity = new ActivityInfo();
            activeActivity.ActivityCode = "ActiveActivity";
            ActivitySectionInfo activeActivitySection = new ActivitySectionInfo(activeActivity);
            activeActivitySection.SectionCode = "A Section";
            activeActivitySection.ShortDescription = "a section short desc";
            activeActivitySection.Status = ActivitySectionInfo.SectionStatus.Active;
            activeActivitySection.Year = currentYear;
            activeActivitySection.BeginDate = DateTime.Today;
            TimeSpan timeSpan = new TimeSpan(0, 9, 0, 0);
            activeActivitySection.BeginTime = activeActivitySection.BeginDate + timeSpan;
            timeSpan = new TimeSpan(0, 10, 0, 0);
            activeActivitySection.EndTime = activeActivitySection.BeginDate + timeSpan;
            activeActivitySection.SetAllDays(true);


            ActivityInfo defaultActivity = new ActivityInfo();
            defaultActivity.ActivityCode = "Default activity";
            ActivitySectionInfo defaultActivitySection = new ActivitySectionInfo(defaultActivity);
            defaultActivitySection.SectionCode = "Defaulted section";
            defaultActivitySection.ShortDescription = "a section short desc";
            defaultActivitySection.Status = ActivitySectionInfo.SectionStatus.Active;
            defaultActivitySection.Year = currentYear;
            defaultActivitySection.BeginDate = DateTime.Today;
            timeSpan = new TimeSpan(0, 13, 0, 0);
            defaultActivitySection.BeginTime = activeActivitySection.BeginDate + timeSpan;
            timeSpan = new TimeSpan(0, 14, 0, 0);
            defaultActivitySection.EndTime = activeActivitySection.BeginDate + timeSpan;
            defaultActivitySection.SetAllDays(true);


            ActivityInfo deletedActivity = new ActivityInfo();
            deletedActivity.ActivityCode = "Deleted activity";
            ActivitySectionInfo deletedActivitySection = new ActivitySectionInfo(deletedActivity);
            deletedActivitySection.SectionCode = "deleted activity section";
            deletedActivitySection.ShortDescription = "a section short desc";
            deletedActivitySection.Status = ActivitySectionInfo.SectionStatus.Active;
            deletedActivitySection.Year = currentYear;
            deletedActivitySection.BeginDate = DateTime.Today;
            timeSpan = new TimeSpan(0, 14, 0, 0);
            deletedActivitySection.BeginTime = activeActivitySection.BeginDate + timeSpan;
            timeSpan = new TimeSpan(0, 15, 0, 0);
            deletedActivitySection.EndTime = activeActivitySection.BeginDate + timeSpan;
            deletedActivitySection.SetAllDays(true);


            ActivityInfo inactiveActivity = new ActivityInfo();
            inactiveActivity.ActivityCode = "Inactive Activity";
            ActivitySectionInfo inactiveActivitySection = new ActivitySectionInfo(inactiveActivity);
            inactiveActivitySection.SectionCode = "different section";
            
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData("ActivityTests\\ActivityStatuses");
                currentSession.DoDelayForTimerPoll();

                currentSession.WebtracOpenStandard();
                WebtracSearchActions searchActions = new WebtracSearchActions(currentSession);
                searchActions.LoadActivitySearch();
                byActivitySearchPagePage.SetLocationFilter(DefaultDataValuesConstants.Instance.FacilityLocation);
                searchActions.DoSearch();


                ActivitySectionsInfo activitySectionsInfoActual =
                    byActivitySearchPagePage.GetResultsActivitySectionsDetailView();
                AssertionPoint assertActiveSectionPresent = new AssertionPoint();
                assertActiveSectionPresent.Message = "Active activity is present";
                assertActiveSectionPresent.Pass =
                    activitySectionsInfoActual.IsSectionPresentNoAvailabilityCheck(activeActivitySection);
                assertsAll.Add(assertActiveSectionPresent);

                AssertionPoint assertDefaultNotPresent = new AssertionPoint();
                assertDefaultNotPresent.Message = "Default activity not present in results.";
                assertDefaultNotPresent.Pass =
                    !activitySectionsInfoActual.IsSectionPresentNoAvailabilityCheck(defaultActivitySection);
                assertsAll.Add(assertDefaultNotPresent);

                AssertionPoint assertInactiveNotPresent = new AssertionPoint();
                assertInactiveNotPresent.Message = "inactive activity not present in results.";
                assertInactiveNotPresent.Pass =
                    !activitySectionsInfoActual.IsSectionPresentNoAvailabilityCheck(inactiveActivitySection);
                assertsAll.Add(assertInactiveNotPresent);

                AssertionPoint assertDeletedNotPresent = new AssertionPoint();
                assertDeletedNotPresent.Message = "inactive activity not present in results.";
                assertDeletedNotPresent.Pass =
                    !activitySectionsInfoActual.IsSectionPresentNoAvailabilityCheck(deletedActivitySection);
                assertsAll.Add(assertDeletedNotPresent);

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
                Assert.Fail(e.Message);

            }
            

        }

        [TestMethod]

        public void WebTracCheckOutSequenceForActivityByAgeAdultLegacy()
        {
            int caseId = 1548;
            currentSession.CurrentUI = Session.UI.Legacy;
            byActivitySearchPagePage = new WebTracActivitySearchPage();

            //feesSelectionPage = new WebTracModernFeesOnCheckoutProcess();
            commonPage = new WebTracPageCommon();
            loginPage = new WebTracLogin();
            memberSelectionPage = new WebTracFamilyMemberSelectionOnCheckout();
            processingPrompts = new WebTracProcessingPromptsandQuestions();
            cartAndCheckout = new WebtracShoppingCartAndCheckout();
            DoCheckOutSequenceForActivityByAgeAdult(caseId);

        }

        /// <summary>
        /// Activity checkout for adult activity for modern UI. <see cref="DoCheckOutSequenceForActivityByAgeAdult"/>
        /// </summary>
        [TestMethod]

        public void WebTracCheckOutSequenceForActivityByAgeAdultModern()
        {
            int caseId = 1549;
            currentSession.CurrentUI = Session.UI.Modern;
            byActivitySearchPagePage = new WebTracModernActivitySearchPage();
            feesSelectionPage = new WebTracModernFeesOnCheckoutProcess();
            commonPage = new WebTracModernPageCommon();
            loginPage = new WebTracModernLogin();
            memberSelectionPage = new WebTracModernFamilyMemberSelectionOnCheckout();
            processingPrompts = new WebTracModernProcessingPromptsandQuestions();
            cartAndCheckout = new WebTracModernShoppingCartAndCheckout();
            DoCheckOutSequenceForActivityByAgeAdult(caseId);
        }

        /// <summary>Test # 6899379 - WebTrac - Activity Enroll By Day Registration - Calendar Display</summary>
        [TestMethod]

        public void WebTracEnrollByDayRegistrationCalendarDisplayLegacy()
        {
            int caseId = 1655;
            currentSession.CurrentUI = Session.UI.Legacy;
            byActivitySearchPagePage = new WebTracActivitySearchPage();
            DoWebTracEnrollByDayRegistrationCalendarDisplay(caseId);

        }

        [TestMethod]

        public void WebTracEnrollByDayRegistrationCalendarDisplayModern()
        {
            int caseId = 1654;
            currentSession.CurrentUI = Session.UI.Modern;
            byActivitySearchPagePage = new WebTracModernActivitySearchPage();
            DoWebTracEnrollByDayRegistrationCalendarDisplay(caseId);

        }
    }
}
