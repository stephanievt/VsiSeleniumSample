using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace Resulter
{
    /// <summary>
    /// A test may have several things which are CHECKED for. It is desirable to have a single Assert at the end of a test to determine the test's overall pass or fail status. The AssertionPoints class providers a list of assertions which a test can add to. Each assertion point has a pass/fail status. This class returns the over all pass/fail status where if any one assertion point fails, the test fails. The AssertionPoints class can acquire a string with all the relevant data for each assertion point.
    /// </summary>
    public class AssertionPoints : IEnumerable<AssertionPoint>
    {

        private readonly TestContext testContext;

        public bool Pass => DetermineWholePassFail();

        public bool IsBlockedByException { get; set; }

        private readonly IList<AssertionPoint> _assertionPoints;

        public bool IsRelease { get; }

        public bool IsDebug { get; }

        public bool IsTestRailAlreadyWritten { get; set; }

        public AssertionPoints(bool isDebug, TestContext testContext)
        {
            IsTestRailAlreadyWritten = false;
            IsRelease = !isDebug;
            IsDebug = isDebug;
            this.testContext = testContext;
            _assertionPoints = new List<AssertionPoint>();
        }

        private bool DetermineWholePassFail()
        {
            foreach (var assertionPoint in _assertionPoints)
            {
                if (!assertionPoint.Pass)
                {
                    return false;
                }
            }

            return true;
        }
        /// <summary>
        /// Adds the specified point.
        /// </summary>
        /// <param name="point">The point.</param>
        /// <param name="doScreenShot">If one attempts an assert add when Browser window is not open yet, this will fail inside the ScreenShot try block
        /// This is a low grade pain during debug as the error will pause execution. Optional param to avoid this screen shot when we know it is not necessary</param>
        public void Add(AssertionPoint point, bool doScreenShot = true)
        {

            if (doScreenShot)
            {
                point.ScreenShotFile = BrowserWindow.GetInstance().ScreenShot();
                if (!string.IsNullOrEmpty(point.ScreenShotFile))
                {
                    point.ScreenShotSuccess = true;
                }
            }

            _assertionPoints.Add(point);

        }

        public IEnumerator<AssertionPoint> GetEnumerator()
        {
            return _assertionPoints.GetEnumerator();
        }

        public override string ToString()
        {
            string wip = "Assertion Points: " + Environment.NewLine;
            foreach (var assertionPoint in _assertionPoints)
            {
                wip = wip + "PASS?: " + assertionPoint.Pass.ToString().ToUpper() + " POINT: " + assertionPoint.Short;
                if (!String.IsNullOrEmpty(assertionPoint.Message))
                {
                    wip = wip + " MESSAGE: " + assertionPoint.Message;
                }

                if (!String.IsNullOrEmpty(assertionPoint.ExpectedValue))
                {
                    wip = wip + " EXPECTED VALUE: " + assertionPoint.ExpectedValue;
                }

                wip = wip + Environment.NewLine;

            }

            return wip;
        }

        public void WriteRestultsContext()
        {
            foreach (var assertionPoint in _assertionPoints)
            {
                string wip = "PASS?: " + assertionPoint.Pass.ToString().ToUpper() + " POINT: " + assertionPoint.Short;
                if (!String.IsNullOrEmpty(assertionPoint.Message))
                {
                    wip = wip + " MESSAGE: " + assertionPoint.Message;
                }

                if (!String.IsNullOrEmpty(assertionPoint.ExpectedValue))
                {
                    wip = wip + " EXPECTED VALUE: " + assertionPoint.ExpectedValue;
                }

                if (!assertionPoint.ScreenShotSuccess)
                {
                    wip = wip + "Screen shot was not successful.";
                }
                
                testContext.WriteLine(wip);
                if (assertionPoint.ScreenShotSuccess)
                {
                    testContext.AddResultFile(assertionPoint.ScreenShotFile);
                }
                
            }
        }

        public void AddResultsToTestRail(int runId, int caseId, string testMethodName = "")
        {

            if (IsRelease)
            {
                RunResult trResult = new RunResult(runId, caseId, IsDebug);
                trResult.Comment = testMethodName;
                if (IsBlockedByException)
                {
                    trResult.Comment = trResult.Comment + " " + "Runtime exception in test. Run test manually and/or research runtime error. Assertion to point: " + ToString();

                }
                else
                {
                    trResult.Comment = trResult.Comment + " " +  this;
                }

                if (DetermineWholePassFail())
                {
                    trResult.Status = RunResult.ResultStatus.Passed;
                }
                else
                {
                    trResult.Status = RunResult.ResultStatus.Failed;
                }

                // If test blocked by exception, over-ride basic pass/fail
                if (this.IsBlockedByException)
                {
                    trResult.Status = RunResult.ResultStatus.Retest;
                }

                try
                {
                    trResult.AddResultToCase();
                }

                catch (Exception e)
                {
                    string message = e.Message;
                    string source = e.Source;
                    AssertionPoint assertTestRailInt = new AssertionPoint();
                    assertTestRailInt.Short = "Release run results to TestRail failed.";
                    assertTestRailInt.Message = "Error message: " + message + " Error source: " + source;
                    assertTestRailInt.Message = assertTestRailInt.Message +
                                                " Check your app.config for isDebug. Is it set correctly? Is the run id file set correctly?";
                    this.Add(assertTestRailInt);
                    Console.WriteLine(e.StackTrace);
                    Console.WriteLine(e.Message);
                    Console.WriteLine("TestRail integrator failure.");
                }
            }
        }



        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
