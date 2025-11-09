using NUnit.Framework;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracUITests
{

    [TestFixture]
    public class ExtentReportsProofofConceptInProgressDoNotRunInProd : TestBase
    {
        private Session currentSession;
        private DBSetup dbs;

        
        [SetUp]
        public void Setup()
        {
            
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath,
                testConfig.DatabasePath);
            currentSession = new Session(testConfig, OutputPath);
            
        }

        [Test]
        public void Test1()
        {

            currentSession.ForceBrowser = Browsers.Chrome;
            dbs.RunLoadTestData("ActivityTests\\ActivityRegistration6825955");
            currentSession.RecTracOpenStandard();

            
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            gsActions.Navigate();
            result.StepInfo("Navigate to Global Sales.");
            result.StepPassFail(true, "I passed.");
            currentSession.RecTracCloseStandard();
        }

        [Test]
        public void Test2()
        {
            UserInfo user = new UserInfo();
            user.FirstName = "Person";
            user.LastName = "One";
            user.UserName = "PersonOne";
            user.Password = "IHateThis";
            user.UserGroup = "ZZZZZ";
            user.CashDrawer = "01";

            currentSession.ForceBrowser = Browsers.Chrome;
            dbs.RunLoadTestData("LoginTests\\BasicSuccessfulLogin");

            currentSession.RecTracOpenStandardAnyBrowser(testConfig.Url, user.UserName, user.Password + "xxx");
            result.StepPassFail(!PageLogin.Instance.IsLoginInvalidUserNamePassword, "Invalid login message is correct.");

            currentSession.CloseBrowser();
        }
    }

}
