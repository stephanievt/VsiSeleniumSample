using System;
using System.Collections.Generic;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Configuration;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace XResultsReporter
{
    public class TestRunResult
    {

        private readonly List<TestStep> testSteps = new List<TestStep>();

        //private TestResultStatus currentTestStatus = TestResultStatus.Pass; // default to pass

        public enum TestResultStatus // exposes the extent report status values that we use/
        {
            Fail,
            Fatal,
            Info,
            Pass,
            Error
            //Skip,
            //,Warning Do I need this?
        }

        private ExtentReports report { get; set; }

        private ExtentHtmlReporter reporter { get; set; }


        private ExtentTest test { get; set; }

        public TestRunResult(string outputFull)
        {

            report = new ExtentReports();
            reporter = new ExtentHtmlReporter(outputFull);
            reporter.Config.DocumentTitle = "Automation Testing Report";
            reporter.Config.ReportName = "Regression Testing";
            reporter.Config.Theme = Theme.Standard;
            report.AttachReporter(reporter);
            report.AddSystemInfo("Application Under Test", "nop Commerce Demo");
            report.AddSystemInfo("Environment", "QA");
            report.AddSystemInfo("Machine", Environment.MachineName);
            report.AddSystemInfo("OS", Environment.OSVersion.VersionString);
        }

        public TestResultStatus TestStatus
        {
            get
            {
                bool isPassSet = false;

                // look at all steps to determine status of test
                foreach (TestStep currentStep in testSteps)
                {
                    if (currentStep.TestStepStatus == TestResultStatus.Fatal)
                    {
                        
                        test.Fatal(currentStep.Description);
                        return TestResultStatus.Fatal;

                    }

                    if (currentStep.TestStepStatus == TestResultStatus.Fail)
                    {
                        return TestResultStatus.Fail;
                    }

                    if (currentStep.TestStepStatus == TestResultStatus.Pass)
                    {
                        isPassSet = true;
                    }
                }

                if (isPassSet)
                {
                    return TestResultStatus.Pass;
                }
                else
                {
                    return TestResultStatus.Error;
                }
            }
        }

        public void CreateTest()
        {
            test = report.CreateTest(TestContext.CurrentContext.Test.Name);
            
        }

        
        public void StepPassFail(bool condition, string description, bool screenshot = true)
        {
            TestStep testStep = new TestStep();
            testStep.Description = description;
            if (condition)
            {
                //currentTestStatus = TestResultStatus.Pass;
                test.Pass(description);
                testStep.TestStepStatus = TestResultStatus.Pass;

            }
            else
            {
                //currentTestStatus = TestResultStatus.Fail;
                test.Fail(description + " Criteria not met.");
                testStep.TestStepStatus = TestResultStatus.Fail;
            }

            if (screenshot)
            {
                AddScreenshot(description);
            }
            testSteps.Add(testStep);
        }

        public void StepInfo(string description)
        {
            TestStep testStep = new TestStep();
            testStep.Description = description;
            test.Info(description);
            testStep.TestStepStatus = TestResultStatus.Info;
            testSteps.Add(testStep);
        }

        public void StepFatal(string description)
        {
            TestStep testStep = new TestStep();
            testStep.Description = description;
            test.Fatal(description);
            testStep.TestStepStatus = TestResultStatus.Fatal;
            testSteps.Add(testStep);
        }
        
        private void AddScreenshot(string description)
        {
            string screenShotPath = BrowserWindow.GetInstance().ScreenShot();
            AddScreenshot(screenShotPath, description);
        }

        private void AddScreenshot(string screenShotFile, string description)
        {
            test.AddScreenCaptureFromPath(screenShotFile, description);
        }

        
        public void Close()
        {
            report.Flush();
        }

        private class TestStep
        {
            public string Description { get; set; }

            public TestResultStatus TestStepStatus { get; set; }
        }
    }
}