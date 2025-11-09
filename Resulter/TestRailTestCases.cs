using System.Collections.Generic;
using Gurock.TestRail;
using Newtonsoft.Json;

namespace Resulter
{
    public class TestRailTestCases 
    {
        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("cases")]
        public List<TestRailTestCase> TestCases { get; set; }


        public void InitializeCases()
        {
            APIClient client = new APIClient(TestRailAuthValues.Url);
            client.User = TestRailAuthValues.UserName;
            client.Password = TestRailAuthValues.Password;

            

            string command = "get_cases/1/1";
            var jAllCases =   client.SendGet(command);
            string jAllCasesString = jAllCases.ToString();
            TestRailTestCases cases = JsonConvert.DeserializeObject<TestRailTestCases>(jAllCasesString);
            this.Offset = cases.Offset;
            this.TestCases = cases.TestCases;

        }


    }
}
