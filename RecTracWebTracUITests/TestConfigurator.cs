using System;
using System.Configuration;
using RecTracWebTracSeleniumObjects.InstanceDataModel;

namespace RecTracWebTracUITests
{
    /// <summary>
    /// This class simply populates the test config instance.
    /// </summary>
    public static class TestConfigurator
    {

        public static TestConfig GetConfig
        {
            get
            {
                TestConfig wip = new TestConfig();
                
                
                wip.Url = ConfigurationManager.AppSettings["url"];
                wip.User = ConfigurationManager.AppSettings["user"];
                wip.Password = ConfigurationManager.AppSettings["password"];
                wip.WebTracUrl = ConfigurationManager.AppSettings["webTracUrl"];
                wip.WebTracUrlModern = ConfigurationManager.AppSettings["webTracUrlModern"];
                wip.DriverPath = ConfigurationManager.AppSettings["driver_path"];
                wip.WebTracModernCardConnect = ConfigurationManager.AppSettings["webTracModernCardConnect"];
                wip.WebTracLegacyCardConnect = ConfigurationManager.AppSettings["webTracLegacyCardConnect"];
                wip.ForceBrowser = ConfigurationManager.AppSettings["forceBrowser"];
                wip.SolutionPath = ConfigurationManager.AppSettings["solution_path"];
                wip.ProjectName = ConfigurationManager.AppSettings["project_name"];
                wip.ProgressPath = ConfigurationManager.AppSettings["progress_path"];
                wip.DatabasePath = ConfigurationManager.AppSettings["database_path"];
                wip.IsDebug = Convert.ToBoolean(ConfigurationManager.AppSettings["isDebug"]);
                wip.ResultsPath = ConfigurationManager.AppSettings["results_path"];

                wip.IsRelease = !wip.IsDebug;

                wip.IsRepositionMonitor = Convert.ToBoolean(ConfigurationManager.AppSettings["isRepositionMonitor"]);
                wip.FireFoxBinaryLocation = ConfigurationManager.AppSettings["FireFoxBinaryLocation"];

                return wip;
            }
        }
    }
}
