using System;
using System.Globalization;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using XResultsReporter;

namespace RecTracWebTracUITests
{
    [TestFixture]
    public abstract class TestBase
    {

        public TestRunResult result;
        protected readonly TestConfig testConfig = TestConfigurator.GetConfig;
        private string runName;

        public string OutputPathandFile { get; private set; }

        public string OutputPath { get; private set; }

        [OneTimeSetUp]
        public void SetUpReporter()
        {
            runName = GetType().ToString();

            string outputPathRoot = TestConfigurator.GetConfig.ResultsPath;
            string outputSubFolder = DateTime.Now.ToString(CultureInfo.InvariantCulture);
            outputSubFolder = outputSubFolder.Replace("/", String.Empty);
            outputSubFolder = outputSubFolder.Replace(":", String.Empty);

            // if debug mode, delete all previous logs.
            if (testConfig.IsDebug)
            {
                GeneralHelpers.clearFolder(outputPathRoot);
            }
            
            

            string outputPathFull = outputPathRoot + outputSubFolder;
            
            System.IO.Directory.CreateDirectory(outputPathFull);
            string outputFull = outputPathFull + "\\" + "ExtentReports.html";
            OutputPath = outputPathFull;
            OutputPathandFile = outputFull;
            result = new TestRunResult(outputFull);
            

        }
        [SetUp]
        public void StartUpTest()
        {
            result.CreateTest();

        }
        [TearDown]
        public void AfterTest()
        {


            var testResult = result.TestStatus;

            //if (!result.CurrentTestPassed)
            //{
            //    var stacktrace = TestContext.CurrentContext.Result.StackTrace;
            //    var errorMessage = "<pre>" + TestContext.CurrentContext.Result.Message + "</pre>";
            //    result.SetTestStatusFail(stacktrace + errorMessage);
            //    Assert.Fail("Test failed. See steps in report: " + OutputPathandFile);

            //}
            //else
            //{
            //    TestStatus status = TestContext.CurrentContext.Result.Outcome.Status;
            //    switch (status)
            //    {
            //        case TestStatus.Skipped:
            //            result.SetTestStatusSkipped();
            //            break;
            //        default:
            //            result.SetTestStatusPass();
            //            break;
            //    }

            //}





        }
        [OneTimeTearDown]
        public void CloseAll()
        {
            
            result.Close();
            
        }
    }
}
