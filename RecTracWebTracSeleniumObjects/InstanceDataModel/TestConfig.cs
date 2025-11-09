namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    /// <summary>  This class is used for components that are applicable across all tests.</summary>
    public class TestConfig
    {
        private bool isRelease;
        private bool isDebug;

        public string FireFoxBinaryLocation { get; set; }
        public string ForceBrowser { get; set; }

        public string Url { get; set; }

        public string  User { get; set; }

        public string Password { get; set; }

        public string WebTracUrl { get; set; }

        public string WebTracUrlModern { get; set; }

        public string WebTracModernCardConnect { get; set; }

        public string WebTracLegacyCardConnect { get; set; }

        public bool IsRepositionMonitor { get; set; }

        public string ProgressPath { get; set; }

        public string DatabasePath { get; set; }

        public string SolutionPath { get; set; }

        public string ProjectName { get; set; }

        public string ResultsPath { get; set; }

        public string DriverPath { get; set; }


        public bool IsDebug
        {
            get
            {
                return isDebug;
            }
            set
            {
                isDebug = value;
                isRelease = !value;
            }
        }

        public bool IsRelease 
        {
            get
            {
                return isRelease;
            } 
            set
            {
                isRelease = value;
                isDebug = !value;
            }
        }

    }
}
