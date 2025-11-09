using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracWebTracUITests.DatabaseSetup;
using RecTracWebTracUITests.RecTracActions;
using RecTracWebTracUITests.RecWebPOM;
using RecTracWebTracUITests.Results;
using System.Configuration;
using System.Reflection;


namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class KioskTestsWithDBSetup
    {
        private DBSetup DBS = new DBSetup();
        private ITestRunResults results = new ExtentReportsTestRun();
        private string Url;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void Startup()
        {
            DBS.RunLoadTestData(MethodBase.GetCurrentMethod().ReflectedType.Name + "\\" + TestContext.TestName);
            // Initialization code 
            Url = ConfigurationManager.AppSettings["url"];
            results.StartRun();
        }

        [TestCleanup]
        public void Cleanup()
        {
            results.EndRun();
            //Cleanup code
            DBS.RunRemoveTestData();
        }
        /// <summary>
        /// NOTE: The test name must be the same with the folder where the test data it is
        /// (EX: ..\\RecTracWebTracUITests\DatabaseSetup\TestData\!TestClassName!\!TestMethodName! TODO: I don't see test data in a folder in DatabaseSetup...
        /// </summary>
        [TestMethod]
        public void UseHouseholdCheckInOption()
        {
            //The Persons IDs is in "..\\RecTracWebTracUITests\DatabaseSetup\TestData\KioskTests\UseHouseholdCheckInOption\SAPersonIDs.txt" file

            results.StartTest(TestContext.FullyQualifiedTestClassName);

            Session.Instance.ForceBrowser = Browsers.Chrome;
            Session.Instance.RecTracOpenStandardAnyBrowser(Url, "KioskUser", "password");
            KioskActions2 Kiosk = new KioskActions2();

            //TEST STEPS
            //...

            Kiosk.Leave("KioskUser", "password");
            //END TEST STEPS

            Session.Instance.CloseBrowser();
            results.EndTest(true);
        }
    }
}
