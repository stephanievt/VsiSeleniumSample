using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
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
    public class WebTracLoginTests
    {

        TestConfig testConfig = TestConfigurator.GetConfig;

        public TestContext TestContext { get; set; }
        private int runId;
        private Session currentSession;
        private IWebTracAccountSettings webTracAccountSettings;

        /// <summary>
        /// Initializes results and session objects.
        /// </summary>
        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }


        /// <summary>  Login test for the legacy WebTrac UI. <see cref="WebTracLoginDoTest"/></summary>
        [TestMethod]

        public void WebTracLegacyLogin6453333()
        {
            int caseId = 1646;
            currentSession.CurrentUI = Session.UI.Legacy;
            webTracAccountSettings = new WebTracAccountSettings();
            WebTracLoginDoTest(caseId);
        }

        /// <summary>  Login test for the modern WebTrac UI. <see cref="WebTracLoginDoTest"/></summary>
        [TestMethod]

        public void WebTracModernLogin()
        {
            int caseId = 1647;
            currentSession.CurrentUI = Session.UI.Modern;
            webTracAccountSettings = new WebTracModernAccountSettings();
            WebTracLoginDoTest(caseId);
        }


        // All data is that is necessary for this test is present in the BASE database
        // no dbsetup run is necessary
        /// <summary>
        ///   <para>
        ///  This test is for ensuring a new household user login for WebTrac flow is correct.
        /// This test will:</para>
        ///   <list type="number">
        ///     <item>
        ///       <font color="#2a2a2a">Add a new household in RecTrac including WebTrac login info.</font>
        ///     </item>
        ///     <item>
        ///       <font color="#2a2a2a">Test the login processing including password change.</font>
        ///     </item>
        ///     <item>
        ///       <font color="#2a2a2a">Confirm the WebTrac Account Info page is displayed.</font>
        ///     </item>
        ///   </list>
        /// </summary>
        [TestMethod]
        private void WebTracLoginDoTest(int caseId)
        {

            string recTracUrl = testConfig.Url;
            string recTracUser = testConfig.User;
            string recTracPassword = testConfig.Password;

            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {

                // set info for the households to be created.
                // The first and last names are not relevant. The actual names are unimportant.
                HouseholdInfo householdInfo = new HouseholdInfo();

                householdInfo.WebTracUserName = householdInfo.PrimaryLastName;
                householdInfo.WebTracPassword = "abc";
                householdInfo.WebTracConfirmPassword = householdInfo.WebTracPassword;

                HouseholdInfo householdInfo2 = new HouseholdInfo();
                householdInfo2.WebTracUserName = householdInfo2.PrimaryLastName;
                householdInfo2.WebTracPassword = "cde";
                householdInfo2.WebTracConfirmPassword = householdInfo2.WebTracPassword;

                // add NEW households for test.
                currentSession.RecTracOpenStandardAnyBrowser(recTracUrl, recTracUser, recTracPassword);
                HouseholdUIActions hhActions = new HouseholdUIActions();
                hhActions.Navigate();

                hhActions.Add(householdInfo);
                hhActions.Add(householdInfo2);

                currentSession.RecTracCloseStandard();



                // Login to WEBTRAC and confirm 
                currentSession.WebtracOpenStandard();
                WebTracAuthActions authActions = new WebTracAuthActions(currentSession);
                authActions.Login(householdInfo.WebTracUserName,
                    householdInfo.WebTracPassword);

                AssertionPoint assertLoginSuccess = new AssertionPoint();
                assertLoginSuccess.Short = "Login successful.";

                assertLoginSuccess.Pass = webTracAccountSettings.IsVisible();
                assertsAll.Add(assertLoginSuccess);

                BrowserWindow.GetInstance().Close();


                // login to Webtrac with invalid password
                AssertionPoint assertLoginFailedInvalidPassword = new AssertionPoint();
                assertLoginFailedInvalidPassword.Short = "Login fails when invalid password entered.";

                currentSession.WebtracOpenStandard();
                authActions.Login(householdInfo2.WebTracUserName,
                    "xyz");
                if (authActions.InvalidLoginMessageDisplayed())
                {
                    assertLoginFailedInvalidPassword.Pass = true;
                }
                else
                {
                    assertLoginFailedInvalidPassword.Pass = false;
                }

                currentSession.CloseBrowser();
                assertsAll.Add(assertLoginFailedInvalidPassword);

                assertsAll.WriteRestultsContext();

                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
            }

            catch (AssertFailedException
            ) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                // mark test Retest for test exception
                assertsAll.IsBlockedByException = true;
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail();

            }

        }

    }
}
