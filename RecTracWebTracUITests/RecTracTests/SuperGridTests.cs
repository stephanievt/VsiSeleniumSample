using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using Resulter;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class SuperGridTests
    {
        private Session currentSession;
        private DBSetup dbs;
        private int runId;
        private TestConfig testConfig = TestConfigurator.GetConfig;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void aaaTestInit()
        {
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;


        }

        /// <summary>
        ///   <para>
        ///     <strong>Data</strong>:</para>
        ///   <para>Household: Jane Doe</para>
        /// <para></para>
        ///   <para>
        ///     <strong>Test:</strong>
        ///   </para>
        ///   <para>In the Supergrid for Facility, click in the supergrid slot you want to reserve and then double click on the resulting block.</para><para> --> The Event Details screen will display. </para><para>		
        ///Click the drop down field for Pattern Options. </para><para>--> The options will be None, Daily, Weekly, Monthly, and Random.			</para><para>	
        ///Select each Pattern Option:</para><para> -->	Daily - Every X Days will appear as a read-only field with a 1 value.</para><para>
        /// --> Weekly - Weekdays field will display with days of the week as options.</para><para>
        /// --> Monthly - Weekdays field will display with days of the week as options.Weeks field will display with options of Week 1, 2, 3, 4, and 5.</para><para>
        /// --> Random - Random Dates field appears wtih option to select dates off a calendar GUI.</para><para>
        ///Add a Daily Pattern reservation with a End Time of 12am to the cart.	</para><para>--> When first You should be allowed to do this.		</para><para>		
        ///Add a Daily Pattern reservation for 1 day with a begin time that comes AFTER the end time.</para><para>
        /// --> Example - 04/18/2020 reservation date with a start time of 3pm and an end time of 8am. </para><para> --> You will get an error message saying the start time cannot come after the end time.  </para><para>  				
        ///Add a Weekly Pattern Reservation. Don't select any Weekday options. Click Create Pattern.</para><para> --> An error will display saying you must select at least 1 weekday.	</para><para>			
        ///Add a Weekly Pattern Reservation. Select some Weekday options. Click Create Pattern. Then Click Continue. Pattern Data Grid will be correct.</para><para> -->  After clicking continue, the items will all be added to the cart and each pattern item will appear as it's own seperate line item in the cart.		</para><para>		
        ///Add a Monthly Pattern Reservation. Don't select any Weekday and/or Week options. Click Create Pattern. </para><para>--> An error will display saying you must select at least 1 weekday and 1 week option.				</para><para>
        ///Add a Monthly Pattern Reservation. Select any Weekday and Week option. Click Create Pattern. Then Click Continue. </para><para>--> Pattern Data Grid will be correct.   After clicking continue, the items will all be added to the cart and each pattern item will appear as it's own seperate line item in the cart.			</para><para>	
        ///Add a Random Pattern Reservation. Don't select any Random Date options. Click Create Pattern.</para><para> --> An error will display saying you must select at least 1 random date option.				</para><para>
        ///Add a Random Pattern Reservation. Select any Random Date options. Click Create Pattern. Then click Continue. Pattern Data Grid will be correct.</para><para> --> After clicking continue, the items will all be added to the cart and each pattern item will appear as it's own separate line item in the cart.			</para>	
        ///   <para></para>
        /// </summary>
        [TestMethod]

        public void FacilityProcessingPatternOption()
        {
            int caseId = 1639;
            string dataFolder = "SuperGridTests\\FacilityProcessingPatternOption6549900";
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                dbs.RunLoadTestData(dataFolder);
                

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Doe";
                household.PrimaryFirstName = "Jane";
                const string weekday = "Thursday";
                const string weeks = "Week 3";
                const string facilityDesc = "Pool 2 at Fantasy Land Fitness";
                const string profile = "Default Super Grid Facility";
                const int NumberOfDays = 21;

                DateTime beginDate = DateTime.Today;
                DateTime endDate = DateTime.Today.AddDays(NumberOfDays);

                currentSession.RecTracOpenStandard();


                SuperGridUIActions sgActions = new SuperGridUIActions();
                sgActions.Navigate();
                sgActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                sgActions.SelectProfile(profile);

                SuperGridPage.Instance.CreateEvent();

                AssertionPoint assertEvent1 = new AssertionPoint();
                assertEvent1.Short = "Each pattern option it's shown correctly.";

                assertEvent1.Pass = sgActions.SelectAndVerifyEachPatternOption();
                assertsAll.Add(assertEvent1);

                AssertionPoint assertEvent2 = new AssertionPoint();
                assertEvent2.Short = "Error message saying the start time cannot come after the end time.";

                const string startTime2 = "04:00 pm";
                const string endTime2 = "02:00 pm";
                sgActions.AddDailyFacilityPatternItemToCart(facilityDesc, beginDate, endDate, startTime2, endTime2);
                assertEvent2.Pass = sgActions.CloseErrorPanel();

                assertsAll.Add(assertEvent2);

                AssertionPoint assertEvent3 = new AssertionPoint();
                assertEvent3.Short = "The items were added to the cart and each daily pattern item appear as its own separate line item in the cart.";

                const string startTime1 = "02:00 pm";
                const string endTime1 = "12:00 am";
                sgActions.AddDailyFacilityPatternItemToCart(facilityDesc, beginDate, endDate, startTime1, endTime1);
                assertEvent3.Pass = SuperGridPage.Instance.DataTable_ShoppingCart.RowCount == NumberOfDays + 1;

                assertsAll.Add(assertEvent3);

                sgActions.EmptyShoppingCart();
                new ModuleCommon().CloseActiveTabEntire();
                sgActions.Navigate();
                sgActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                sgActions.SelectProfile(profile);
                SuperGridPage.Instance.CreateEvent();

                AssertionPoint assertEvent4 = new AssertionPoint();
                assertEvent4.Short = "Error message saying you must select at least 1 weekday.";

                sgActions.AddWeeklyFacilityPatternItemToCart(facilityDesc, "", beginDate, endDate);
                assertEvent4.Pass = sgActions.CloseErrorPanel();

                assertsAll.Add(assertEvent4);

                AssertionPoint assertEvent5 = new AssertionPoint();
                assertEvent5.Short = "The items were added to the cart and each weekly pattern item appear as its own separate line item in the cart.";

                List<DateTime> WeeklyExpectedDates = GetDateByWeek(beginDate, endDate, 0, weekday);
                sgActions.AddWeeklyFacilityPatternItemToCart(facilityDesc, weekday, beginDate, endDate);
                assertEvent5.Pass = SuperGridPage.Instance.DataTable_ShoppingCart.RowCount == WeeklyExpectedDates.Count;

                assertsAll.Add(assertEvent5);

                sgActions.EmptyShoppingCart();
                new ModuleCommon().CloseActiveTabEntire();
                sgActions.Navigate();
                sgActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                sgActions.SelectProfile(profile);
                SuperGridPage.Instance.CreateEvent();

                AssertionPoint assertEvent6 = new AssertionPoint();
                assertEvent6.Short = "Error message saying you must select at least 1 weekday and 1 week option.";

                sgActions.AddMonthlyFacilityPatternItemToCart(facilityDesc, weekday, "", beginDate, endDate);
                assertEvent6.Pass = sgActions.CloseErrorPanel();

                assertsAll.Add(assertEvent6);

                AssertionPoint assertEvent7 = new AssertionPoint();
                assertEvent7.Short = "The items were added to the cart and each monthly pattern item appear as its own separate line item in the cart.";

                endDate = DateTime.Today.AddDays(30);
                List<DateTime> MonthlyExpectedDates = GetDateByWeek(beginDate, endDate, 3, weekday); //because weeks = 'Week 3'
                sgActions.AddMonthlyFacilityPatternItemToCart(facilityDesc, "", weeks, beginDate, endDate);
                assertEvent7.Pass = SuperGridPage.Instance.DataTable_ShoppingCart.RowCount == MonthlyExpectedDates.Count;

                assertsAll.Add(assertEvent7);

                sgActions.EmptyShoppingCart();
                new ModuleCommon().CloseActiveTabEntire();
                sgActions.Navigate();
                sgActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                sgActions.SelectProfile(profile);
                SuperGridPage.Instance.CreateEvent();

                AssertionPoint assertEvent8 = new AssertionPoint();
                assertEvent8.Short = "Error message saying you must select at least 1 random date option.";

                List<DateTime> RandomDates = new List<DateTime>();
                sgActions.AddRandomFacilityPatternItemToCart(facilityDesc, RandomDates);
                assertEvent8.Pass = sgActions.CloseErrorPanel();

                assertsAll.Add(assertEvent8);

                AssertionPoint assertEvent9 = new AssertionPoint();
                assertEvent9.Short = "The items were added to the cart and each random pattern item appear as its own separate line item in the cart.";

                RandomDates = new List<DateTime>();
                RandomDates.Add(beginDate.AddDays(5));
                RandomDates.Add(beginDate.AddDays(8));
                RandomDates.Add(beginDate.AddDays(17));
                sgActions.AddRandomFacilityPatternItemToCart(facilityDesc, RandomDates);
                assertEvent9.Pass = SuperGridPage.Instance.DataTable_ShoppingCart.RowCount == RandomDates.Count;

                assertsAll.Add(assertEvent9);

                sgActions.EmptyShoppingCart();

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

        private List<DateTime> GetDateByWeek(DateTime startDate, DateTime endDate, int weekNumOfMonth, string dayOfWeek)
        {
            List<DateTime> dates = new List<DateTime>();
            DateTime kDate = startDate;
            while (kDate < endDate)
            {
                List<DateTime> auxDates = new List<DateTime>();
                DateTime aux = new DateTime(kDate.Year, kDate.Month, 1);
                while (kDate.Month == aux.Month)
                {
                    if (aux.DayOfWeek.ToString() == dayOfWeek)
                        auxDates.Add(aux);
                    aux = aux.AddDays(1);
                }
                if (weekNumOfMonth != 0)
                {
                    if (weekNumOfMonth <= auxDates.Count)
                        if (auxDates[weekNumOfMonth - 1] >= startDate && auxDates[weekNumOfMonth - 1] <= endDate)
                            dates.Add(auxDates[weekNumOfMonth - 1]);
                }
                else
                {
                    for (int i = 0; i < auxDates.Count; i++)
                    {
                        if (auxDates[i] >= startDate && auxDates[i] <= endDate)
                            dates.Add(auxDates[i]);
                    }
                }
                kDate = aux;
            }
            return dates;
        }

        


        [TestMethod]
        public void RegisterPersonalTrainer()
        {
            int caseId = 2302;


            // instance data
            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Someone";
            household.PrimaryLastName = "Else";

            TrainerInfo trainer = new TrainerInfo();
            trainer.TrainerName = "Jane Doe";
            trainer.TrainerCode = "jdoe";
            
            const string profile = "Default Super Grid Personal Trainer";
            const string startTime = "09:00 am";
            const string endTime = "10:00 am";
            TimeSpan startSpan = new TimeSpan(9, 0, 0);
            TimeSpan endSpan = new TimeSpan(10, 0, 0);
            DateTime startDateTime = DateTime.Today.Add(startSpan);
            DateTime endDateTime = DateTime.Today.AddDays(30).Add(endSpan);
            const string eventResource = "Jane Doe @ Pool 2 at Fantasy Land Fitness for ";


            string dataFolder = "SuperGridTests\\RegisterPersonalTrainer";
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                dbs.RunLoadTestData(dataFolder);

                currentSession.RecTracOpenStandard();
                HouseholdInquiryUIActions hsInqAct = new HouseholdInquiryUIActions();
                hsInqAct.Navigate();
                hsInqAct.LoadTrainerHistory();
                InquiryModuleTrainerDetail.Instance.SetTrainerCodeFilter(trainer.TrainerCode);

                AssertionPoint assertNotPresent = new AssertionPoint();
                assertNotPresent.Message = "Item is not present in inquiry to start.";
                assertNotPresent.Pass = InquiryModuleTrainerDetail.Instance.DataTable.RowCount == 0;
                assertsAll.Add(assertNotPresent);
                new ModuleCommon().CloseActiveTabEntire();

                SuperGridUIActions sgActions = new SuperGridUIActions();
                sgActions.Navigate();
                sgActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                sgActions.SelectProfile(profile);

                SuperGridPage.Instance.SetStartTimePersonalTrainerPanel(startTime);
                SuperGridPage.Instance.SetEndTimePersonalTrainerPanel(endTime);
                SuperGridPage.Instance.CreateEvent();
                sgActions.AddPersonalTrainerEventToCartFromDetails(eventResource, startDateTime, endDateTime);
                SuperGridPage.Instance.SetMemberDetails(household);
                SuperGridPage.Instance.MemberDetailsProcessandFinishClick();
                sgActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                sgActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                // do household inq
                hsInqAct = new HouseholdInquiryUIActions();
                hsInqAct.Navigate();
                hsInqAct.LoadTrainerHistory();
                InquiryModuleTrainerDetail.Instance.SetTrainerCodeFilter(trainer.TrainerCode);

                AssertionPoint assertPresent = new AssertionPoint();
                assertPresent.Message = "Item is present in inquiry";
                assertPresent.Pass = InquiryModuleTrainerDetail.Instance.DataTable.RowCount == 1;
                assertsAll.Add(assertPresent);

                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertPresent.Pass);
            }

            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                TestContext.WriteLine(assertsAll.ToString());
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                // mark test Retest for test exception
                assertsAll.IsBlockedByException = true;
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                TestContext.WriteLine(assertsAll.ToString());
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail(e.Message);

            }
            
        }

        /// <summary>
        ///   <para>
        ///     <strong>Data</strong>:</para>
        ///   <para>Household: Jane Doe</para>
        ///   <para>Rental Item:</para><para>
        ///                      -> Rental Item Code: Rental Item Code </para><para>
        ///                      -> Long Description: Rental Item </para><para>
        ///                      -> Short Description: Rental Item </para><para>
        ///                      -> Rental Item: Rental Item </para><para>
        ///                      -> Rental Class: --> Rental Class: Rental Class</para>
        /// <para>Purchase History: A rental reservation for today, for the rental item created recently.</para>
        /// <para></para>
        ///   <para>
        ///     <strong>Test:</strong>
        ///   </para>
        ///   <para>
        ///     Go to SuperGrid Processing and click the additional component button "Search". </para><para>
        ///     --> The Advanced Search screen should pop up.</para><para>
        ///     Add Begin and End dates that contain rentals.Choose a search argument and add the search term (such as last name or email address) and click Search.</para><para>
        ///     --> The rental item should appear in the datagrid labeled "Super Grid Reservation Search".</para><para>
        ///     Highlight one of the reservations found in the search and click "View In Super Grid".</para><para>
        ///     --> You will return to the supergrid with the reservation picked showing.</para><para></para>
        /// </summary>
        [TestMethod]

        public void RentalSearchTest6281272()
        {
            int caseId = 1636;
            string dataFolder = "SuperGridTests\\RentalSearchTest6281272";
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                dbs.RunLoadTestData(dataFolder);

                DateTime startDate = DateTime.Today.AddDays(23);
                DateTime endDate = DateTime.Today.AddDays(26);
                string rentalItem = "Rental Item Code";
                string profile = "Default Super Grid Rental";

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Doe";
                household.PrimaryFirstName = "Jane";
                
                
                currentSession.RecTracOpenStandard();

                SuperGridUIActions sgActions = new SuperGridUIActions();
                sgActions.Navigate();
                sgActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                sgActions.SelectProfile(profile);
                sgActions.Search(startDate, endDate, household.PrimaryLastName);
                AssertionPoint assertReservation = new AssertionPoint();
                assertReservation.Short = "The expected reservation exists.";
                assertReservation.Pass = sgActions.ViewInSuperGrid(household.PrimaryLastName, rentalItem);
                assertsAll.Add(assertReservation);

                AssertionPoint assertEvent = new AssertionPoint();
                assertEvent.Short = "The reservation from the SuperGrid is correct.";
                assertEvent.Pass = (SuperGridPage.Instance.SuperGridContainsEventDetails(household.PrimaryLastName) &&
                                    SuperGridPage.Instance.SuperGridContainsEventDetails(
                                        startDate.ToString("d", DateTimeFormatInfo.InvariantInfo)));
                assertsAll.Add(assertEvent);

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
        ///     <strong>Data</strong>:</para>
        ///   <para>Household: Jane Doe</para>
        ///   <para>Rental Item:</para><para>
        ///                      -> Rental Item Code: Rental Item Code </para><para>
        ///                      -> Long Description: Rental Item </para><para>
        ///                      -> Short Description: Rental Item </para><para>
        ///                      -> Rental Item: Rental Item </para><para>
        ///                      -> Rental Class: --> Rental Class: Rental Class</para>
        /// <para>Purchase History: A rental reservation for today with status pending, for the rental item created recently.</para>
        /// <para></para>
        ///   <para>
        ///     <strong>Test:</strong>
        ///   </para>
        ///   <para>Verify that in the purchase history page exists the rental reservation with status pending.</para><para>
        ///         From SuperGrid, start the rental.</para><para>
        ///         Verify that in the purchase history the rental reservation changed his status from pending to InUse.</para>
        ///   <para></para>
        /// </summary>
        [TestMethod]

        public void StartRentalTest6281318()
        {

            int caseId = 1637;

            string dataFolder = "SuperGridTests\\StartRentalTest6281318";
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            try
            {
                dbs.RunLoadTestData(dataFolder);

                string rentalItem = "Rental Item";
                string rentalClass = "Rental Class";
                string profile = "Default Super Grid Rental";
                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Doe";
                household.PrimaryFirstName = "Jane";
                string statusBefore = "Pending";
                string statusAfter = "InUse";

                
                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();

                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                GlobalSalesPurchaseHistoryUIActions gsPurchaseHistory = new GlobalSalesPurchaseHistoryUIActions();
                GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
                AssertionPoint assertItemBefore = new AssertionPoint();
                assertItemBefore.Short = "There is a reservation with Pending status.";
                assertItemBefore.Pass = gsPurchaseHistory.ExistItemInGrid_FileLinkCode1Filter(rentalClass) &&
                                        gsPurchaseHistory.ExistItemInGrid_StatusFilter(statusBefore);
                assertsAll.Add(assertItemBefore);
                new ModuleCommon().CloseActiveTabEntire();

                SuperGridUIActions sgActions = new SuperGridUIActions();
                sgActions.Navigate();
                sgActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                sgActions.SelectProfile(profile);
                SuperGridPage.Instance.OpenFirstEventOf(rentalItem);
                SuperGridPage.Instance.StartRentalClick();
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                AssertionPoint assertReservation = new AssertionPoint();
                assertReservation.Short = "The rental has started.";
                assertReservation.Pass = true;
                assertsAll.Add(assertReservation);

                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);

                GlobalSalesPageMain.Instance.PurchaseHistoryTabClick();
                AssertionPoint assertItemAfter = new AssertionPoint();
                assertItemAfter.Short = "The rental status has changed from 'Pending' to 'InUse'.";
                assertItemAfter.Pass = gsPurchaseHistory.ExistItemInGrid_FileLinkCode1Filter(rentalClass) &&
                                       gsPurchaseHistory.ExistItemInGrid_StatusFilter(statusAfter);
                assertsAll.Add(assertItemAfter);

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

        /// <summary>
        ///   <para>
        ///     <strong>Pre-req Data:</strong>
        ///   </para>
        ///   <para>The only non-default (base) data needed to add is a household with last name Edison. The base facility and profile is used.</para>
        ///   <para>
        ///     <strong>Steps:</strong>
        ///   </para>
        ///   <para>Create a facility reservation in Super Grid with a fee of $10 (which is the base fee for the facility). While in the cart, change the fee. Complete Sale.</para>
        ///   <para>Navigate to household inquiry, facility history. Confirm new fee.</para>
        /// </summary>
        [TestMethod]

        public void SuperGridFacilityUpdateFees()
        {
            int caseId = 1635;

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Edison";
            string profile = "Default Super Grid Facility";
            string newFee = "5";
            string expectedFee = "$ 5.00";

            FacilityInfo facility = new FacilityInfo();
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData("SuperGridTests\\SuperGridFacilityUpdateFees");

                currentSession.RecTracOpenStandard();

                SuperGridUIActions sgActions = new SuperGridUIActions();
                sgActions.Navigate();
                sgActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                sgActions.SelectProfile(profile);



                SuperGridPage.Instance.CreateEvent();
                DateTime start = DateTime.Today;
                TimeSpan span = new TimeSpan(10, 00, 00); // 10 am
                start = start + span;
                DateTime end = DateTime.Today;

                span = new TimeSpan(13, 0, 0); // 1:0pp
                end = end + span;


                sgActions.AddFacilityToCart(facility.Description, start, end);

                SuperGridPage.Instance.DataTable_ShoppingCart.SelectRow(1);
                SuperGridPage.Instance.UpdateFeesFromCartClick();
                UpdatePanelFeeProcessingPrompt feePrompt = new UpdatePanelFeeProcessingPrompt("dialog-screen", "Fees");
                feePrompt.SetFirstFeeAmount(newFee);
                feePrompt.ContinueClick();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                // household inquiry to check sale fee
                HouseholdInquiryUIActions hsInqAction = new HouseholdInquiryUIActions();
                hsInqAction.Navigate();
                hsInqAction.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                hsInqAction.LoadFacilityHistory();

                AssertionPoint assertFee = new AssertionPoint();
                assertFee.Short = "Fee is correct.";
                assertFee.Pass = InquiryModuleFacility.Instance.GetFirstFee() == expectedFee;
                
                assertsAll.Add(assertFee);
                
                
                currentSession.RecTracCloseStandard();

                dbs.RunRemoveTestData();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertFee.Pass, assertFee.Short);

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
        ///   <para>Create a weekly facility pattern reservation from SuperGrid and check if the application is doing the right thing.</para>
        ///   <para></para>
        /// </summary>
        [TestMethod]

        public void WeeklyFacilityPatternReservation6748156()
        {

            string dataFolder = "SuperGridTests\\WeeklyFacilityPatternReservation6748156";
            int caseId = 1638;
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                dbs.RunLoadTestData(dataFolder);
                

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryLastName = "Doe";
                household.PrimaryFirstName = "Jane";

                DateTime beginDate = DateTime.Today;
                DateTime endDate = DateTime.Today.AddDays(21);
                const string weekday = "Thursday";
                const string facilityDesc = "Pool 2 at Fantasy Land Fitness";
                const string profile = "Default Super Grid Facility";

                List<DateTime> expectedDates = GetDateByWeek(beginDate, endDate, 0, weekday);


                currentSession.RecTracOpenStandard();

                SuperGridUIActions sgActions = new SuperGridUIActions();
                sgActions.Navigate();
                sgActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                sgActions.SelectProfile(profile);

                SuperGridPage.Instance.CreateEvent();
                sgActions.AddWeeklyFacilityPatternItemToCart(facilityDesc, weekday, beginDate, endDate);

                AssertionPoint assertEvent = new AssertionPoint();
                assertEvent.Short = "The reservations were created for every " + weekday + ", from date " +
                                    beginDate.ToString("d", DateTimeFormatInfo.InvariantInfo) + " to date " +
                                    endDate.ToString("d", DateTimeFormatInfo.InvariantInfo) + ".";
                assertEvent.Pass = true;
                assertsAll.Add(assertEvent);

                sgActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                sgActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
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
