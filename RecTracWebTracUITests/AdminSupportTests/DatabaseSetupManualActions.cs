using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;

namespace RecTracWebTracUITests.AdminSupportTests

{
    /// <summary>This class provides methods for testing the database setup methods which are used within tests and for other data administration functions.
    /// These tests are not run as part of a smoke or regression testing phase.</summary>
    [TestClass]
    public class DatabaseSetupManualActions
    {
        public TestContext TestContext { get; set; }


        TestConfig testConfig = TestConfigurator.GetConfig;

        private DBSetup DBS;

        [TestInitialize]
        public void TestInit()
        {
            DBS = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
        }

        /// <summary>
        ///   <para>
        /// Use this method to initialize the base data set ("gold" data set) from the current RecTrac data. This is used to update data in the base
        /// base set which is applied on <see cref="M:RecTracWebTracUITests.AdminSupportTests.DatabaseSetupManualActions.RestoreDatabase"/>. A common workflow would be:
        /// </para>
        ///   <list type="number">
        ///     <item>
        ///       <font color="#2a2a2a">Restore database with RestoreDatabase method to get the current base data set.</font>
        ///     </item>
        ///     <item>
        ///       <font color="#2a2a2a">Use RecTrac to configure new data, for example add a pay code to allow pay codes field of a payment profile so that it is available in all tests.</font>
        ///     </item>
        ///     <item>
        ///       <font color="#2a2a2a">Run this, InitDB.</font>
        ///     </item>
        ///   </list>
        ///   <para>When RestoreDatabase is run in the future, the new data will be present in the base set.</para>
        /// </summary>
        [TestMethod]
        [TestCategory("AdminOnly")]
        public void InitDB()
        {
            DBS.RunInitializationDatabaseFiles();
        }

        /// <summary>
        ///   <para>
        /// This method is used to extract data from the current RecTrac instance for a given test. A common workflow looks like:</para>
        ///   <list type="number">
        ///     <item>Run RestoreDatabase to set the data to the base set.</item>
        ///     <item>Use RecTrac to create the data needed for the test. </item>
        ///     <item>Run this ExtractTestSetup method.</item>
        ///   </list>
        ///   <para>
        ///     <font color="#333333">At this point, you manually navigate to the output destination for this method which is defined by values in the app.Config for the current transform. (SolutionPath + "\\" + projectName + "<a href="file://\\DatabaseSetup\\TestSetup">\\DatabaseSetup\\TestSetup</a>") where SolutionPath and projectName are keys in app.Config.</font>
        ///   </para>
        ///   <para>
        ///     <font color="#333333">A test creator must create a folder on the file system to store the output from this method for future use by the test. Manually create that folder, and paste the files created by this method there. </font>
        ///   </para>
        /// </summary>
        [TestMethod]
        [TestCategory("AdminOnly")]
        public void ExtractTestSetup()
        {
            DBS.RunExtractTestSetup();
        }

        /// <summary>
        ///  This method is not commonly used for administrative/regular purposes but may be helpful for testing DBSetup changes.
        /// </summary>
        //[TestMethod]
        public void LoadTestData()
        {
            DBS.RunBasicLoadTestData();
        }

        /// <summary>This is the method used in the beginning of a test to populate RecTrac with the data extracted at the time of test creation. </summary>
        /// <param name="testDataFolder">The test data folder as configured in the <see cref="M:RecTracWebTracUITests.AdminSupportTests.DatabaseSetupManualActions.ExtractTestSetup"/>.</param>

        public void RunLoadTestData(string testDataFolder)
        {
            // example folder for call
            //RunLoadTestData("WebTracTests\\WebtracRentalItemTests\\WebTracRentalItemRegistrationBasic");

        }

        /// <summary>
        /// This method is most commonly used at the end of a test to reset the data to the base set after <see cref="RunLoadTestData"/>. This
        /// removes the data created there. It is faster than <see cref="RestoreDatabase"/> and is preferable in tests to restore.
        /// </summary>
        [TestMethod]
        [TestCategory("AdminOnly")]
        public void RemoveTestData()
        {
            DBS.RunRemoveTestData();
        }

        /// <summary>  This method restores the data to the base set in its entirety to the state defined by <see cref="InitDB"/></summary>
        [TestMethod]
        [TestCategory("AdminOnly")]
        public void RestoreDatabase()
        {
            DBS.RunRestore("");
        }
    }
}
