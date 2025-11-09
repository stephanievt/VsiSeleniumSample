using System;
using System.IO;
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
    public class TestRailFunctions
    {
        private Session currentSession;
        public TestContext TestContext { get; set; }
        private readonly TestConfig testConfig = TestConfigurator.GetConfig;


        [TestInitialize]
        public void Startup()
        {

            currentSession = new Session(testConfig);


        }


        [TestMethod]
        public void aaaUnitTestUpdate()
        {
            int caseId = 2726;
            TestRailTestCase testCase = new TestRailTestCase(caseId);
            testCase.Title = testCase.Title + " XXX";
            testCase.Update();
        }

        [TestMethod]
        public void UnitTestTestGetTestRailTestCase()
        {
            int caseId = 2726;
            string caseTitle = "CrudClone (create, update, delete and clone) for item type: INSTALLMENT BILLING TEMPLATE CrudClone automated test";
            DateTime createDateTime = new DateTime(2021, 9, 20, 11, 5, 07);

            TestRailTestCase testCase = new TestRailTestCase(caseId);
            Assert.AreEqual(testCase.Title, caseTitle);
            Assert.AreEqual(testCase.ProductInterfaces.Count, 1);
            Assert.AreEqual(testCase.ProductInterfaces[0].Id, 1);
            Assert.AreEqual(testCase.CreatedById, 5);
            Assert.AreEqual(testCase.CreatedByName, "Stephanie Stowe");
            Assert.AreEqual(testCase.CreatedOn, createDateTime);
            Assert.AreEqual(testCase.AutomationId, 1);
        }

        [TestMethod]
        public void UnitTestCaseHistory()
        {
            TestRailCaseHistory history = new TestRailCaseHistory();
            history.InitializeCaseHistory(1550);
            
        }

        [TestMethod]
        public void UnitTestGetTestRailUsers()
        {
            TestRailUsers users = new TestRailUsers();
            string dBallName = users.GetUserNameFromId(12);
            Assert.AreEqual(dBallName, "Dave Ball");
        }



        [TestMethod]
        [TestCategory("AdminOnly")]
        public void ExtractAutomatedTestFromTestRailCaseForCreationMetrics()
        {
            string outputFile = "c:\\dev\\testcases.txt";
            StreamWriter writer = new StreamWriter(outputFile, false);
            writer.WriteLine("id\t title\t created by\t created on\t automated on");
            TestRailTestCases testCases = new TestRailTestCases();
            testCases.InitializeCases();
            foreach (TestRailTestCase testCase in testCases.TestCases)
            {
                // TestRail chokes the number of requests that can be made in a given amount of time
                // I don't really care how long this method takes.
                Thread.Sleep(GenericConstantHelper.LongTimeout); 
                if (testCase.AutomationId == 1)
                {
                    TestRailCaseHistory history = new TestRailCaseHistory();
                    history.InitializeCaseHistory(testCase.Id);
                    
                    string line = testCase.Id.ToString();
                    line = line + "\t ";
                    line = line + testCase.Title + "\t ";
                    //line = line + testCase.CreatedByName + "\t ";
                    line = line + testCase.CreatedOn.ToString("d") + "\t ";
                    string autoDateIn = history.AutomationDate.ToString("d");
                    if (autoDateIn == "1/1/0001")
                    {
                        line = line + testCase.CreatedOn.ToString("d") + "\t ";
                    }
                    else
                    {
                        line = line + autoDateIn;
                    }
                    writer.WriteLine(line);
                }
            }
            writer.Flush();
            writer.Close();
            
        }

        
    }
}
