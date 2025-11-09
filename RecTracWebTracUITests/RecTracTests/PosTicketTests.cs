using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using Resulter;

namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class PosTicketTests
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

        public void TicketInquiry()
        {
            int caseId = 1885;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            TicketInfo ticket = new TicketInfo();
            ticket.Code = "TicketForTest";


            string timeBlockCode = "OneTwoThree";
            int timeBlockOriginalCount = 50;
            int timeBlockAvailCount = 49;

            try
            {
                dbs.RunLoadTestData("PosTicketTests\\TicketInquiry");

                currentSession.RecTracOpenStandard();

                TicketInquiryUIActions tickAct = new TicketInquiryUIActions();
                tickAct.Navigate();

                // Assert ticket is present in inquiry
                AssertionPoint assertPresent = new AssertionPoint();
                assertPresent.Message = "Configured ticket is present in inquiry grid.";
                assertPresent.Pass = InquiryModulePosTicket.Instance.IsExists(ticket.Code);
                assertsAll.Add(assertPresent);

                //Assert buttons enabled.
                AssertionPoint assertButtonsEnabled = new AssertionPoint();
                assertButtonsEnabled.Message = "All buttons on inquiry page are enabled.";
                assertButtonsEnabled.Pass = InquiryModulePosTicket.Instance.AllButtonsEnabled;
                assertsAll.Add(assertButtonsEnabled);

                // Click Detail and assert from ticket update pane
                InquiryModulePosTicket.Instance.DetailButtonClick();
                UpdatePanelPosTicket updatePanelPosTicket = new UpdatePanelPosTicket();
                AssertionPoint assertTicketCode = new AssertionPoint();
                assertTicketCode.Message = "Ticket code is correct in update pane.";
                string actualCode = updatePanelPosTicket.TicketCode;
                assertTicketCode.Pass = actualCode == ticket.Code;
                assertsAll.Add(assertTicketCode);
                //click Ticket Blocks tab
                InquiryModulePosTicket.Instance.TicketBlockTabClick();
                // assert ticket block present
                AssertionPoint assertBlockPresent = new AssertionPoint();
                assertBlockPresent.Message = "Ticket Block present in ticket block grid";
                assertBlockPresent.Pass = updatePanelPosTicket.IsTicketBlockExists(timeBlockCode);
                assertsAll.Add(assertBlockPresent);
                // assert original count
                AssertionPoint assertOrigCount = new AssertionPoint();
                assertOrigCount.Message = "original count correct in display.";
                assertOrigCount.Pass = updatePanelPosTicket.GetFirstOriginalCount() == timeBlockOriginalCount;
                assertsAll.Add(assertOrigCount);
                // assert avail count
                AssertionPoint assertAvailCount = new AssertionPoint();
                assertAvailCount.Message = "Available count correct.";
                assertAvailCount.Pass = updatePanelPosTicket.GetFirstAvailableCount() == timeBlockAvailCount;
                assertsAll.Add(assertAvailCount);
                updatePanelPosTicket.CloseButtonClick();

                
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
    }
}
