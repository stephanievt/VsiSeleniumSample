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
    public class CymsTests
    {
        private DBSetup dbs;
        private Session currentSession;
        private int runId;
        public TestContext TestContext { get; set; }

        TestConfig testConfig = TestConfigurator.GetConfig;

        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            runId = currentSession.RunIdForReleaseRun;
        }

        
        

        [TestMethod]

        public void CymsInquiry()
        {

            int caseId = 1618;

            FacilityInfo facility = new FacilityInfo();
            facility.FacilityClassification = "Lap pool";
            facility.FacilityLocation = "Fantasy Land";
            facility.FacilityCode = "CymsInquiryTest";


            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryLastName = "Else";
            household.PrimaryFirstName = "Kinder";


            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                // data
                dbs.RunLoadTestData("CymsTests\\CymsInquiry");

                // Navigate to cyms inq
                currentSession.RecTracOpenStandard();
                PageHome.Instance.Navigate("CYMS Inquiry");

                InquiryModuleCyms cyms = new InquiryModuleCyms();
                AssertionPoint assertItemExists = new AssertionPoint();
                assertItemExists.Message = "Item exists in inquiry grid.";
                assertItemExists.Pass = cyms.IsExists(facility.FacilityCode);
                assertsAll.Add(assertItemExists);


                AssertionPoint assertResButton = new AssertionPoint();
                assertResButton.Message = "Reservaton button is enabled";
                assertResButton.Pass = cyms.ReservationsButton.Enabled;
                assertsAll.Add(assertResButton);

                AssertionPoint assertAllResButton = new AssertionPoint();
                assertAllResButton.Message = "All reservations button is enabled";
                assertAllResButton.Pass = cyms.AllReservationsButton.Enabled;
                assertsAll.Add(assertAllResButton);

                AssertionPoint assertFacButton = new AssertionPoint();
                assertFacButton.Message = "Facility details button is enabled.";
                assertFacButton.Pass = cyms.FacilityDetailsButton.Enabled;
                assertsAll.Add(assertFacButton);

             

                currentSession.RecTracCloseStandard();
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
