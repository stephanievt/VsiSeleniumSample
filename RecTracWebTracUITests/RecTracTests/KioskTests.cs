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
    public class KioskTests
    {
        private const string kioskUser = "KioskUser";
        private const string kioskPassword = "password";
        private int runId;
        TestConfig testConfig = TestConfigurator.GetConfig;

        public TestContext TestContext { get; set; }
        private DBSetup dbs;


        private Session currentSession;


        [TestInitialize]
        public void TestInit()
        {
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            //This will not make sense in TestInit when there are more kiosk tests with different data.
            dbs.RunLoadTestData("KioskTests\\KioskUseHouseholdCheckInOptiones6961079");
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestCleanup]
        public void TestCleanup()
        {
            dbs.RunRemoveTestData();
        }

        [TestMethod]

        public void KioskUseHouseholdCheckInOptionSingleMemberHousehold6961079()
        {
            int caseId = 1630;

            string url = testConfig.Url;
            const string expectedHeader = "Scan or Swipe to Begin";
            string HouseholdSingleMemberID = "1965221";
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                currentSession.RecTracOpenStandardAnyBrowser(url, kioskUser, kioskPassword);
                //assert swipe or scan to begin header
                AssertionPoint assertExpectedHeader = new AssertionPoint();
                assertExpectedHeader.Short = "Expected header is correct.";
                assertExpectedHeader.Pass = expectedHeader == KioskHome.Instance.ExpectedHeader;
                assertsAll.Add(assertExpectedHeader);
                KioskActions.Instance.ManualEnterFromHome(HouseholdSingleMemberID);
               

                AssertionPoint assertAllSet = new AssertionPoint();
                assertAllSet.Short = "All set message displayed";
                assertAllSet.Pass = KioskMemberSelect.Instance.IsAllSet();
                assertsAll.Add(assertAllSet);

                currentSession.CloseBrowser();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass, assertsAll.ToString());
                
            }

            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                currentSession.CloseBrowser();
                dbs.RunRemoveTestData();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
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
        ///   <para>Household: Mom Doe. Household members Dad Doe, Son Doe, Daughter Doe.</para>
        ///   <para>One standard pass named TestPass.</para>
        ///   <para>Kiosk user configured with...</para>
        ///   <para>Kiosk profile configured with ...</para>
        ///   <para>
        ///     <strong>Test:</strong>
        ///   </para>
        ///   <para>Login is performed with the configured kiosk user to trigger the kiosk display rather than the standard RecTrac user interface.</para>
        ///   <para>
        ///     <font color="#ff0000">Assert that Kiosk is displayed by the kiosk page header.</font>
        ///   </para>
        ///   <para>Household number of the main household member (Mom Doe) is entered.</para>
        ///   <para></para>
        /// </summary>
        [TestMethod]

        public void KioskUseHouseholdCheckInOptionMultiMemberHousehold6961079()
        {
            int caseId = 1631;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                string url = testConfig.Url;
                const string expectedHeader = "Scan or Swipe to Begin";
                string validPassholder = "Mom Smith";
                string notValidPassHolder = "Daughter One Smith";
                string HouseholdNumber = "1965134";
                string[] allMembers = {"Mom Smith", "Dad Smith", "Daughter One Smith"};
                bool allMembersFound = true;

                currentSession.RecTracOpenStandardAnyBrowser(url, kioskUser, kioskPassword);

                AssertionPoint assertExpectedHeader = new AssertionPoint();
                assertExpectedHeader.Short = "Expected header: " + KioskHome.Instance.ExpectedHeader;
                assertExpectedHeader.Pass = expectedHeader == KioskHome.Instance.ExpectedHeader;
                assertsAll.Add(assertExpectedHeader);


                KioskActions.Instance.ManualEnterFromHome(HouseholdNumber);

                // Check for member not found error.
                bool noMemberFound = KioskMemberSelect.Instance.IsNoMemberFoundDialogDisplayed(true);
                if (noMemberFound)
                {
                    AssertionPoint assertMemberNotFoundBug = new AssertionPoint();
                    assertMemberNotFoundBug.Message = "Member not found where it should be. Defect.";
                    assertMemberNotFoundBug.Pass = false;
                    assertsAll.Add(assertMemberNotFoundBug);

                    Assert.Fail("Member not found error in test for member that should be found.");
                }



                foreach (var member in allMembers)
                {
                    bool thisMemberFound = KioskMemberSelect.Instance.IsMemberExists(member);
                    if (!thisMemberFound)
                    {
                        allMembersFound = false;
                        break;
                    }
                }

                AssertionPoint assertAllMembersFound = new AssertionPoint();
                assertAllMembersFound.Short = "All expected members found in selection list.";
                assertAllMembersFound.Pass = allMembersFound;
                assertsAll.Add(assertAllMembersFound);

                KioskActions.Instance.SelectMemberFromList(validPassholder);

                AssertionPoint assertCartDisplayed = new AssertionPoint();
                assertCartDisplayed.Short = "Cart header displayed.";
                assertCartDisplayed.Pass = KioskMemberSelect.Instance.IsCartDisplayed();
                assertsAll.Add(assertCartDisplayed);

                KioskActions.Instance.SelectMemberFromList(notValidPassHolder);
                AssertionPoint assertDialog = new AssertionPoint();
                assertDialog.Short = "No passholder Member found displayed correctly.";
                assertDialog.Pass = KioskMemberSelect.Instance.IsNoMemberFoundDialogDisplayed();
                assertsAll.Add(assertDialog);
                KioskMemberSelect.Instance.GotItClick();


                AssertionPoint assertCartDisplayed2 = new AssertionPoint();
                assertCartDisplayed2.Short = "Cart header displayed again.";
                assertCartDisplayed2.Pass = KioskMemberSelect.Instance.IsCartDisplayed();
                assertsAll.Add(assertCartDisplayed2);

                KioskMemberSelect.Instance.CheckoutClick();

                AssertionPoint assertAllSet = new AssertionPoint();
                assertAllSet.Short = "All set message displayed";
                assertAllSet.Pass = KioskMemberSelect.Instance.IsAllSet();
                assertsAll.Add(assertAllSet);

                currentSession.CloseBrowser();
                
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass, assertsAll.ToString());
            }


            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                currentSession.CloseBrowser();
                dbs.RunRemoveTestData();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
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
