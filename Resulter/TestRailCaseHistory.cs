using Gurock.TestRail;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Resulter
{
    public class TestRailCaseHistory
    {
        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("history")]
        public List<TestRailCaseHistories> Histories { get; set; }

        public DateTime AutomationDate { get; set; }

        public void InitializeCaseHistory(int caseId)
        {
            const string fieldValue = "custom_automation_type";

            APIClient client = new APIClient(TestRailAuthValues.Url);
            client.User = TestRailAuthValues.UserName;
            client.Password = TestRailAuthValues.Password;


            string command = "get_history_for_case/" + caseId.ToString();
            var trCase = client.SendGet(command);
            string trCaseString = trCase.ToString();

           TestRailCaseHistory currentCase = JsonConvert.DeserializeObject<TestRailCaseHistory>(trCaseString);
            this.Offset = currentCase.Offset;
            this.Histories = currentCase.Histories;

            foreach (var history in this.Histories)
            {
                foreach (var change in history.Changes)
                {
                    if (change.Field == fieldValue)
                    {
                        this.AutomationDate = history.CreatedOn;
                    }
                }

            }
        }
    }
}
