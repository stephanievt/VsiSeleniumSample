using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using Resulter;


namespace RecTracWebTracUITests.AdminSupportTests
{
    [TestClass]
    public class LoadTestHelpers
    {

        private Session currentSession;
        public TestContext TestContext { get; set; }
        private readonly TestConfig testConfig = TestConfigurator.GetConfig;
        string url =
            "http://test-w2012-04:4180/wbwsc/clientvaarlington.wsc/index.html#/login";

        

        [TestInitialize]
        public void Startup()
        {

            currentSession = new Session(testConfig);
        }


        [TestMethod]
        public void WebTracSessionClean()
        {
            

            currentSession.ForceBrowser = Browsers.Chrome;
            currentSession.RecTracOpenStandardAnyBrowser(url, "xxx", "password");
            PageHome.Instance.Navigate("Session Management");
            SessionManagementPage.Instance.SetInterfaceTypeFilter("WebTrac");

            SessionManagementPage.Instance.DeleteAllPresentSessions();
            currentSession.RecTracCloseStandard();
            
        }

        [TestMethod]
        public void StartCrud()
        {
            int pause = 10; //seconds
            int run = 15; // minutes


            currentSession.ForceBrowser = Browsers.Chrome;
            currentSession.CurrentUI = Session.UI.Modern;
            currentSession.RecTracOpenStandardAnyBrowser(url, "xxx", "password");

            NotificationActions notification = new NotificationActions();
            notification.ClearAllNotifications();
            

            PageHome.Instance.Navigate("Database CRUD Tool");
            DatabaseCrudToolPage.Instance.SetPauseDurationByText(pause);
            DatabaseCrudToolPage.Instance.SetRuntimeMinutesByText(run);
            DatabaseCrudToolPage.Instance.SetAllFilesToOutout();
            DatabaseCrudToolPage.Instance.ProcessButtonClick();

            Dialog dlg = new Dialog("Success");
            dlg.CloseDialogByCloseButton();
            currentSession.RecTracCloseStandard();
            

        }

        [TestMethod]
        public void DoHistoryPurgeTeeTimesAndCourseClear()
        {
            // please note that quick fix processor uses a file open dialog which is not accessible to selenium as it is an operating system dialog. Cannot
            // easily do quick fix processor for ticket clear.
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            DateTime startDate = new DateTime(2022, 3, 4);
            DateTime endDate = new DateTime(2025, 9, 30);
            string golfCourse = "Links at Lang Farms";



            currentSession.ForceBrowser = Browsers.Chrome;
            currentSession.CurrentUI = Session.UI.Modern;
            currentSession.RecTracOpenStandardAnyBrowser(url, "xxx", "password");

            NotificationActions notification = new NotificationActions();
            notification.ClearAllNotifications();


            HistoryPurgePage purgePage = new HistoryPurgePage();
            purgePage.Navigate();
            purgePage.VSIOverrideButtonClick();
            
            purgePage.SelectNoModules();
            purgePage.SelectModule(Modules.TeeTimes);
            purgePage.SetStartDate(startDate);
            purgePage.SetEndDate(endDate);
            purgePage.SelectGolfCourse(golfCourse);


            purgePage.PurgeHistoryButtonClick();
            DialogInformation dlgInfo = new DialogInformation();
            dlgInfo.ContinueButtonClick();

            Dialog dlg = new Dialog("Success");
            dlg.CloseDialogByCloseButton();
        

            PageHome.Instance.ClickNotificationIconAndWaitForNotificationCount();
            NotificationPanel notPan = new NotificationPanel();
            NotificationsInfo allNotifications = notPan.NotificationsOnPanel;
            NotificationInfo desiredNotification = new NotificationInfo();
            desiredNotification.Text = "History Purge Complete.";
            // ensure purge notification and get count;
            int purgeCount = 0;
            bool isNotification = false;
            foreach (var not in allNotifications)
            {
                if (not.Type == NotificationInfo.Types.HistoryPurge)
                {
                    isNotification = true;
                    purgeCount = purgeCount + not.Count;
                }
            }

            AssertionPoint assertIsNotification = new AssertionPoint();
            assertIsNotification.Message = "Purge Notification present.";
            assertIsNotification.Pass = isNotification;
            assertsAll.Add(assertIsNotification);

            AssertionPoint assertCount = new AssertionPoint();
            assertCount.Message =
                "The purge count is: " + purgeCount;
            assertCount.Pass = true; // this is documentation not pass/fail. The purge running is evidenced above.
            assertsAll.Add(assertCount);

            PageHome.Instance.ClickNotificationIcon(); // collapse panel
            new ModuleCommon().CloseActiveTabEntire();

            // file upload
            QuickFixProcessorPage.Instance.Navigate();
            QuickFixProcessorPage.Instance.SelectCourseClearFile();
            QuickFixProcessorPage.Instance.ProcessButtonClick();

            DialogInformation dlgProcess = new DialogInformation();
            dlgProcess.ClickButtonByButtonTitle("Process Quick Fix");

            Dialog dlgSuccess = new Dialog("Success");
            dlgSuccess.CloseDialogByCloseButton();
            new ModuleCommon().CloseActiveTabEntire();

            PageHome.Instance.ClickNotificationIconAndWaitForNotificationCount();
            notPan = new NotificationPanel();
            allNotifications = notPan.NotificationsOnPanel;
            desiredNotification = new NotificationInfo();
            desiredNotification.Text = "QuickFixProcessor: Process is Complete.";
            isNotification = false;

            foreach (var not in allNotifications)
            {
                if (not.Type == NotificationInfo.Types.QuickFixProcessor)
                {
                    isNotification = true;
                    break;

                }
            }

            AssertionPoint quickFix = new AssertionPoint();
            quickFix.Message = "Quick fix Notification present.";
            quickFix.Pass = isNotification;
            assertsAll.Add(quickFix);



            PageHome.Instance.ClickNotificationIcon(); // collapse panel

            currentSession.RecTracCloseStandard();
            assertsAll.WriteRestultsContext();
            Assert.IsTrue(assertsAll.Pass);
        }

     

        [TestMethod]
        public void DoHistoryPurgeTicketAndTicketClear()
        {
            // please note that quick fix processor uses a file open dialog which is not accessible to selenium as it is an operating system dialog. Cannot
            // easily do quick fix processor for ticket clear.
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            DateTime startDate = new DateTime(2022, 3, 4);
            DateTime endDate = new DateTime(2025, 9, 30);

            string[,] tickets = {
                {
                    "TotsRunJumpPlay000", "TotsRunJumpPlay500"
                },
                {
                    "AC-DC Show 1", "AC-DC Show 5"
                }
            };

            currentSession.ForceBrowser = Browsers.Chrome;
            currentSession.CurrentUI = Session.UI.Modern;
            currentSession.RecTracOpenStandardAnyBrowser(url, "xxx", "password");

            NotificationActions notification = new NotificationActions();
            notification.ClearAllNotifications();


            HistoryPurgePage purgePage = new HistoryPurgePage();
            purgePage.Navigate();
            purgePage.VSIOverrideButtonClick();
            for (int i = 0; i < tickets.GetLength(0); i++)
            {
                purgePage.SelectNoModules();
                purgePage.SelectModule(Modules.Tickets);
                purgePage.SetStartDate(startDate);
                purgePage.SetEndDate(endDate);
                purgePage.SetTicketItemCodeOption(HistoryPurgePage.CodeMatches.Begins);
                purgePage.BeginTicketCodeTextBox.SetText(tickets[i, 0]);
                purgePage.EndTicketCodeTextBox.SetText(tickets[i, 1]);


                purgePage.PurgeHistoryButtonClick();
                DialogInformation dlgInfo = new DialogInformation();
                dlgInfo.ContinueButtonClick();

                Dialog dlgSuccessProc = new Dialog("Success");
                dlgSuccessProc.CloseDialogByCloseButton();
            }

            PageHome.Instance.ClickNotificationIconAndWaitForNotificationCount();
            NotificationPanel notPan = new NotificationPanel();
            NotificationsInfo allNotifications = notPan.NotificationsOnPanel;
            NotificationInfo desiredNotification = new NotificationInfo();
            desiredNotification.Text = "History Purge Complete.";
            // ensure purge notification and get count;
            int purgeCount = 0;
            bool isNotification = false;
            foreach (var not in allNotifications)
            {
                if (not.Type == NotificationInfo.Types.HistoryPurge)
                {
                    isNotification = true;
                    purgeCount = purgeCount + not.Count;
                }
            }

            AssertionPoint assertIsNotification = new AssertionPoint();
            assertIsNotification.Message = "Purge Notification present.";
            assertIsNotification.Pass = isNotification;
            assertsAll.Add(assertIsNotification);

            AssertionPoint assertCount = new AssertionPoint();
            assertCount.Message =
                "The purge count is: " + purgeCount;
            assertCount.Pass = true; // this is documentation not pass/fail. The purge running is evidenced above.
            assertsAll.Add(assertCount);

            PageHome.Instance.ClickNotificationIcon(); // collapse panel

            // file upload
            QuickFixProcessorPage.Instance.Navigate();
            QuickFixProcessorPage.Instance.SelectTicketClearFile();
            QuickFixProcessorPage.Instance.ProcessButtonClick();

            DialogInformation dlg = new DialogInformation();
            dlg.ClickButtonByButtonTitle("Process Quick Fix");

            Dialog dlgSuccess = new Dialog("Success");
            dlgSuccess.CloseDialogByCloseButton();

            PageHome.Instance.ClickNotificationIconAndWaitForNotificationCount();
            notPan = new NotificationPanel();
            allNotifications = notPan.NotificationsOnPanel;
            desiredNotification = new NotificationInfo();
            desiredNotification.Text = "QuickFixProcessor: Process is Complete.";
            isNotification = false;

            foreach (var not in allNotifications)
            {
                if (not.Type == NotificationInfo.Types.QuickFixProcessor)
                {
                    isNotification = true;
                    break;

                }
            }

            AssertionPoint quickFix = new AssertionPoint();
            quickFix.Message = "Quick fix Notification present.";
            quickFix.Pass = isNotification;
            assertsAll.Add(quickFix);

            

            PageHome.Instance.ClickNotificationIcon(); // collapse panel


            currentSession.RecTracCloseStandard();
            assertsAll.WriteRestultsContext();
            Assert.IsTrue(assertsAll.Pass);
        }


        [TestMethod]
        public void DoHistoryPurgeRental()
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            DateTime startDate = new DateTime(2022, 3, 4);
            DateTime endDate = new DateTime(2022, 9, 20);
            string rentalItemCode = "Campsite";

            currentSession.ForceBrowser = Browsers.Chrome;
            currentSession.CurrentUI = Session.UI.Modern;
            currentSession.RecTracOpenStandardAnyBrowser(url, "zzz", "password");

            NotificationActions notification = new NotificationActions();
            notification.ClearAllNotifications();


            HistoryPurgePage purgePage = new HistoryPurgePage();
            purgePage.Navigate();
            purgePage.VSIOverrideButtonClick();
            purgePage.SelectNoModules();
            purgePage.SetStartDate(startDate);
            purgePage.SetEndDate(endDate);
            purgePage.SelectModule(Modules.RentalReservations);
            purgePage.SetRentalItemCodeByTextBox(rentalItemCode);
            purgePage.SetRentalItemCodeOption(HistoryPurgePage.CodeMatches.Begins);

            purgePage.PurgeHistoryButtonClick();
            DialogInformation dlgInfo = new DialogInformation();
            dlgInfo.ContinueButtonClick();

            Dialog dlg = new Dialog("Success");
            dlg.CloseDialogByCloseButton();

            PageHome.Instance.ClickNotificationIconAndWaitForNotificationCount();
            NotificationPanel notPan = new NotificationPanel();
            NotificationsInfo allNotifications = notPan.NotificationsOnPanel;
            NotificationInfo desiredNotification = new NotificationInfo();
            desiredNotification.Text = "History Purge Complete.";
            // ensure purge notification and get count;
            int purgeCount = 0;
            bool isNotification = false;
            foreach (var not in allNotifications)
            {
                if (not.Type == NotificationInfo.Types.HistoryPurge)
                {
                    isNotification = true;
                    purgeCount = purgeCount + not.Count;
                }
            }

            AssertionPoint assertIsNotification = new AssertionPoint();
            assertIsNotification.Message = "Purge Notification present.";
            assertIsNotification.Pass = isNotification;
            assertsAll.Add(assertIsNotification);
            
            AssertionPoint assertCount = new AssertionPoint();
            assertCount.Message =
                "The purge count is: " + purgeCount;
            assertCount.Pass = true; // this is documentation not pass/fail. The purge running is evidenced above.
            assertsAll.Add(assertCount);

            PageHome.Instance.ClickNotificationIcon(); // collapse panel
            
            currentSession.RecTracCloseStandard();
            assertsAll.WriteRestultsContext();
            Assert.IsTrue(assertsAll.Pass);
        }

        [TestMethod]
        [TestCategory("AdminOnly")]
        public void DoActivtyHistoryPurgeAndEnrollmentRecalc()
        {

            // Purge is run for each item in activityStarts array entering the string in the activity start text box on the page.
            // Enrollment recalc is done for the ranges specified in the activitySectionsArray
            // In this way, this test can easily be modified for any load test scenario.
            string[] activityStarts = {"3", "VS"};
            string[,] activitySections= { 
                {
                "302005_A", "340919_C"
                }, 
                {
                "VSEnrollByDay000_A", "VSEnrollByDay499_A"
                }
                } ;

            int purgeNotificationEntryCount = 2;

            DateTime startDate = new DateTime(2022, 3, 3);
            DateTime endDate = new DateTime(2022, 8, 21);


            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);


            currentSession.ForceBrowser = Browsers.Chrome;
            currentSession.CurrentUI = Session.UI.Modern;
            currentSession.RecTracOpenStandardAnyBrowser(url, "xxx", "password");

            NotificationActions notification = new NotificationActions();
            notification.ClearAllNotifications();

            HistoryPurgePage purgePage = new HistoryPurgePage();
            purgePage.Navigate();
            purgePage.VSIOverrideButtonClick();

            purgePage.SelectNoModules();
            purgePage.SelectModule(Modules.ActivityEnrollments);
            purgePage.SetStartDate(startDate);
            purgePage.SetEndDate(endDate);

            foreach (var activtyStartString in activityStarts)
            {
                Thread.Sleep(GenericConstantHelper.LongTimeout);
                purgePage.SetActivitySectionByTextBox(activtyStartString);
                purgePage.SetActivityWildcardOption(HistoryPurgePage.CodeMatches.Begins);
                purgePage.PurgeHistoryButtonClick();
                DialogInformation dlgInfo = new DialogInformation();
                dlgInfo.ContinueButtonClick();

                Dialog dlg = new Dialog("Success");
                dlg.CloseDialogByCloseButton();
            }
            

            new ModuleCommon().CloseActiveTabEntire();

            // make sure notification is present. Since we cleared, we just need to check notification.
            Thread.Sleep(GenericConstantHelper.LongTimeout * 3);
            AssertionPoint assertPurge = new AssertionPoint();
            assertPurge.Message = "Purge occured.";
            PageHome.Instance.ClickNotificationIconAndWaitForNotificationCount(purgeNotificationEntryCount);
            NotificationPanel notPan = new NotificationPanel();
            NotificationsInfo allNotifications = notPan.NotificationsOnPanel;
            NotificationInfo desiredNotification = new NotificationInfo();
            desiredNotification.Text = "History Purge Complete.";
            // ensure purge notification and get count;
            int purgeCount = 0;
            bool isNotification = false;
            foreach (var not in allNotifications)
            {
                if (not.Type == NotificationInfo.Types.HistoryPurge)
                {
                    isNotification = true;
                    purgeCount = purgeCount + not.Count;
                }
            }

            assertPurge.Message = "Purge message displays";
            assertPurge.Pass = isNotification;

            

            
            assertsAll.Add(assertPurge);
            AssertionPoint assertCount = new AssertionPoint();
            assertCount.Message =
                "The purge count is: " + purgeCount;
            assertCount.Pass = true; // this is documentation not pass/fail. The purge running is evidenced above.
            assertsAll.Add(assertCount);

            PageHome.Instance.ClickNotificationIcon(); // collapse panel

            // Do enrollment recalc
            ActivityUIActions actActions = new ActivityUIActions();
            actActions.Navigate();
            ModuleActivityManagement actManPage = new ModuleActivityManagement();
            actManPage.ClickEnrollmentRecalc();
            Dialog dlgEnrollmentRecalc = new Dialog("Enrollment Recalculation");
            if (!dlgEnrollmentRecalc.Displayed)
            {
                dlgEnrollmentRecalc = new Dialog("Enrollment Recalculation");
            }
            Textbox endSection = dlgEnrollmentRecalc.InputByName("enrollmentrecalculation_arendcombokey");
            Textbox beginSection = dlgEnrollmentRecalc.InputByName("enrollmentrecalculation_arbegincombokey");
            for (int i = 0; i < activitySections.GetLength(0); i++)
            {
                beginSection.SetText(activitySections[i, 0]);
                endSection.SetText(activitySections[i, 1]);
                dlgEnrollmentRecalc.ClickByButtonTitle("Process");
                Dialog dlgSuccess = new Dialog("Success");
                dlgSuccess.CloseDialogByCloseButton();
            }
            dlgEnrollmentRecalc.CloseDialogByCloseButton();



            currentSession.RecTracCloseStandard();
            assertsAll.WriteRestultsContext();
            Assert.IsTrue(assertsAll.Pass);
        }

    }
}
