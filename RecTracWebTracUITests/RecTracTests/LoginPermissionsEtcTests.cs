using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using Resulter;
using System;

namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class LoginPermissionsEtcTests
    {
        private Session currentSession;
        private DBSetup dbs;
        private int runId;
        private readonly TestConfig testConfig = TestConfigurator.GetConfig;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void AAATestInit()
        {
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        [TestMethod]

        public void ActivtyEnrollOverrideNotAllowed()
        {
            int caseId = 2292;

            // actual results values
            string overrideDialogMessage =
                "Enter a User ID and Password to override and continue processing under this drawer.";
            string errorMessage =
                "The username and password entered did not match a user that is allowed to process on the default drawer.";

            // instance data
            UserInfo user = new UserInfo();
            user.FirstName = "This";
            user.LastName = "Person";
            user.UserName = "ThisPerson";
            user.Password = "IHateThis";

            ActivityInfo activity = new ActivityInfo();
            activity.ActivityCode = "NewCode";
            ActivitySectionInfo activitySection = new ActivitySectionInfo(activity);
            activitySection.SectionCode = "ThisCode";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Household";
            household.PrimaryLastName = "Final";

            //action objects
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();
            
            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData("ActivityTests\\ActivtyEnrollOverrideNotAllowed");

                currentSession.RecTracOpenStandardAnyBrowser(testConfig.Url, user.UserName, user.Password);
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActivityActions.AddItemToCart(activity.ActivityCode);

                DialogPermissionOverride dlgInforForOverride = new DialogPermissionOverride();
                AssertionPoint asserDlgOverride = new AssertionPoint();
                asserDlgOverride.Message = "Over ride dialog presented";
                asserDlgOverride.Pass = dlgInforForOverride.MessageText.Contains(overrideDialogMessage);
                assertsAll.Add(asserDlgOverride);


                // enter the user name and password of current user. 
                dlgInforForOverride.SetUserName(user.UserName);
                dlgInforForOverride.SetPassword(user.Password);
                dlgInforForOverride.ClickButtonByButtonTitle("OK");

                Dialog dlgError = new Dialog("An Error Occurred");
                AssertionPoint assertExpectedError = new AssertionPoint();
                assertExpectedError.Message = "Message that this person does not have permission displayed.";
                assertExpectedError.Pass = dlgError.MessageText.Equals(errorMessage);
                assertsAll.Add(assertExpectedError);

                // close all
                dlgError.CloseDialogByCloseButton();
                dlgInforForOverride.ClickButtonByButtonTitle("Cancel");


                assertsAll.WriteRestultsContext();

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

        public void BasicSuccessfulLogin()
        {
            int caseId = 2290;

            UserInfo user = new UserInfo();
            user.FirstName = "Person";
            user.LastName = "One";
            user.UserName = "PersonOne";
            user.Password = "IHateThis";
            user.UserGroup = "ZZZZZ";
            user.CashDrawer = "01";


            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                dbs.RunLoadTestData("LoginTests\\BasicSuccessfulLogin");

                currentSession.RecTracOpenStandardAnyBrowser(testConfig.Url, user.UserName, user.Password);
                PageHome.Instance.UserDetailsClick();

                PanelUserDetails panelUserDetails = new PanelUserDetails();

                AssertionPoint assertFullName = new AssertionPoint();
                assertFullName.Message = "Full name correct in user details";
                assertFullName.Pass = panelUserDetails.FullName == user.FullName;
                assertsAll.Add(assertFullName);

                AssertionPoint assertUserGroup = new AssertionPoint();
                assertUserGroup.Message = "User group is correct";
                assertUserGroup.Pass = panelUserDetails.UserGroup == user.UserGroup;
                assertsAll.Add(assertUserGroup);

                AssertionPoint assertCashDrawer = new AssertionPoint();
                assertCashDrawer.Message = "Cash drawer is correct";
                assertCashDrawer.Pass = panelUserDetails.CashDrawer == user.CashDrawer;
                assertsAll.Add(assertCashDrawer);

                assertsAll.WriteRestultsContext();

                currentSession.RecTracCloseStandard();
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

        [TestMethod]

        public void InvalidLoginAttemptPassword()
        {
            int caseId = 2291;

            UserInfo user = new UserInfo();
            user.FirstName = "Person";
            user.LastName = "One";
            user.UserName = "PersonOne";
            user.Password = "IHateThis";
            user.UserGroup = "ZZZZZ";
            user.CashDrawer = "01";


            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);

            try
            {
                dbs.RunLoadTestData("LoginTests\\BasicSuccessfulLogin");

                currentSession.RecTracOpenStandardAnyBrowser(testConfig.Url, user.UserName, user.Password+ "xxx");
                AssertionPoint assertInvalid = new AssertionPoint();
                assertInvalid.Message = "Invalid user name or password displayed";
                assertInvalid.Pass = PageLogin.Instance.IsLoginInvalidUserNamePassword;
                assertsAll.Add(assertInvalid);

                AssertionPoint assertUserName = new AssertionPoint();
                assertUserName.Message = "User name element still visible";
                assertUserName.Pass = PageLogin.Instance.IsUserNameVisible;
                assertsAll.Add(assertUserName);

                assertsAll.WriteRestultsContext();

                currentSession.CloseBrowser();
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


        [TestMethod]

        public void ActivtyEnrollOverrideAllowedByEnteringDifferentUserInfo()
        {
            int caseId = 2292;

            // actual results values
            string overrideDialogMessage =
                "Enter a User ID and Password to override and continue processing under this drawer.";

            // instance data
            UserInfo user = new UserInfo();
            user.FirstName = "This";
            user.LastName = "Person";
            user.UserName = "ThisPerson";
            user.Password = "IHateThis";

            ActivityInfo activity = new ActivityInfo();
            activity.ActivityCode = "NewCode";
            ActivitySectionInfo activitySection = new ActivitySectionInfo(activity);
            activitySection.SectionCode = "ThisCode";

            HouseholdInfo household = new HouseholdInfo();
            household.PrimaryFirstName = "Household";
            household.PrimaryLastName = "Final";

            //action objects
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            GlobalSalesActivityUIActions gsActivityActions = new GlobalSalesActivityUIActions();

            AssertionPoints assertsAll =
                new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData("ActivityTests\\ActivtyEnrollOverrideNotAllowed");

                currentSession.RecTracOpenStandardAnyBrowser(testConfig.Url, user.UserName, user.Password);
                gsActions.Navigate();
                gsActions.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActivityActions.AddItemToCart(activity.ActivityCode);

                DialogPermissionOverride dlgInforForOverride = new DialogPermissionOverride();
                AssertionPoint asserDlgOverride = new AssertionPoint();
                asserDlgOverride.Message = "Over ride dialog presented";
                asserDlgOverride.Pass = dlgInforForOverride.MessageText.Contains(overrideDialogMessage);
                assertsAll.Add(asserDlgOverride);


                // enter the user name and password of current user. 
                dlgInforForOverride.SetUserName(testConfig.User);
                dlgInforForOverride.SetPassword(testConfig.Password);
                dlgInforForOverride.ClickButtonByButtonTitle("OK");

                //DialogInformation dlgInfo = new DialogInformation();
                DialogMaxEnrollmentCount dlgInfo = new DialogMaxEnrollmentCount();
                AssertionPoint assertEnrollmentOverride = new AssertionPoint();
                assertEnrollmentOverride.Message = "Enrollment max count override displayed.";
                assertEnrollmentOverride.Pass = dlgInfo.Displayed;
                assertsAll.Add(assertEnrollmentOverride);
                dlgInfo.CancelButtonClick();

                assertsAll.WriteRestultsContext();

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
