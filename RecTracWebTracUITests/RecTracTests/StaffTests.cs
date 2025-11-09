using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using Resulter;

namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class StaffTests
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

        public void InstructorInquiry()
        {
            int caseId = 2282;
            string navString = "Instructor Inquiry";

            string staffFirst = "Stephanie";
            string staffLast = "Instructor";

            ActivityInfo activity = new ActivityInfo();
            activity.ActivityCode = "ThisActivity";
            ActivitySectionInfo activitySection = new ActivitySectionInfo(activity);
            activitySection.SectionCode = "ActivitySectionForTest";

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData("StaffTests\\InstructorInquiry");

                currentSession.RecTracOpenStandard();
                PageHome.Instance.Navigate(navString);

                // Check inq grid
                InquiryModuleInstructor.Instance.SetFirstNameFilter(staffFirst);
                InquiryModuleInstructor.Instance.SetLastNameFilter(staffLast);
                AssertionPoint assertInstructorPresent = new AssertionPoint();
                assertInstructorPresent.Message = "Configured instructor is present in grid.";
                assertInstructorPresent.Pass = InquiryModuleInstructor.Instance.DataTable.RowCount > 0;
                assertsAll.Add(assertInstructorPresent);

                // check detail
                InquiryModuleInstructor.Instance.DataTable.SelectRow(0);
                new ModuleCommon().DetailButtonClick();
                ModalPanel modStaffUpdate =
                    new ModalPanel("dialog-screen-sastaffinstinquiry_buttonview", "Staff Update", true);
                AssertionPoint assertModalPresent = new AssertionPoint();
                assertModalPresent.Message = "Staff Update Modal is present";
                assertModalPresent.Pass = modStaffUpdate.Visible;
                assertsAll.Add(assertModalPresent);
                modStaffUpdate.CloseButtonClick();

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
    }
}
