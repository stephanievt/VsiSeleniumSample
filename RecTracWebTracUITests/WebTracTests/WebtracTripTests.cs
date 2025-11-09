using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;
using RecTracWebTracSeleniumObjects.WebTracActions;
using Resulter;

namespace RecTracWebTracUITests.WebTracTests
{
    [TestClass]
    public class WebtracTripTests
    {

        public TestContext TestContext { get; set; }
        private int runId;

        readonly TestConfig testConfig = TestConfigurator.GetConfig;

        private Session currentSession;
        private IWebtracTripSearchPage webTracSearchPage;

        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        /// <summary> Test # 6453347 - <br />WebTrac - Trip Search Type<br />
        /// Performs <see cref="WebTracTripSearchTypeSearchTestBasicDoTest"/> for the legacy WebTrac UI.
        /// </summary>
        [TestMethod]

        public void WebTracLegacyTripSearchTypearchTestBasic6453347()
        {
            int caseId = 1657;
            currentSession.CurrentUI = Session.UI.Legacy;
            webTracSearchPage = new WebtracTripSearchPage();
            WebTracTripSearchTypeSearchTestBasicDoTest(caseId);
        }

        /// <summary>  Performs <see cref="WebTracTripSearchTypeSearchTestBasicDoTest"/> for the modern WebTrac UI.</summary>
        [TestMethod]

        public void WebTracModernTripSearchTypearchTestBasic()
        {
            int caseId = 1656;
            currentSession.CurrentUI = Session.UI.Modern;
            webTracSearchPage = new WebTracModernTripSearchPage();
            WebTracTripSearchTypeSearchTestBasicDoTest(caseId);
        }

        /// <summary>  This performs a basic trip search test. Perform search and <font color="#c00000">assert that the desired trip is found</font>.</summary>
        private void WebTracTripSearchTypeSearchTestBasicDoTest(int caseId)
        {
            DBSetup dbs =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            dbs.RunLoadTestData("WebTracTests\\WebtracTripTests\\WebTracTripSearchTypearchTestBasic6453347");
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            TripInfo tripInfoExpected = new TripInfo();
            tripInfoExpected.ShortDescription = "U0FNGF8A03 Short Desc";

            currentSession.DoDelayForTimerPoll();

            #region Trip search test

            try
            {
                currentSession.WebtracOpenStandard();
                new WebtracSearchActions(currentSession).LoadTripSearch();
                TripsInfo tripsActual = webTracSearchPage.GetResultsTripDetailView();
                AssertionPoint assertTripPresent = new AssertionPoint();
                assertTripPresent.Message = "Desired trip found.";
                assertTripPresent.Pass = tripsActual.IsTripPresent(tripInfoExpected);

                assertsAll.Add(assertTripPresent);

                currentSession.CloseBrowser();
                dbs.RunRemoveTestData();

                Assert.IsTrue(assertsAll.Pass, "Desire trip found.");
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);

                #endregion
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
