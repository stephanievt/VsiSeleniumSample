using System.Collections.Generic;
using Gurock.TestRail;
using Newtonsoft.Json.Linq;

namespace Resulter
{
    public class RunResult
    {
        private readonly bool ISRelease;

        public enum ResultStatus
        {
            Passed, //1
        	Blocked, //2
        	Retest, //4
            Failed, //5
            
    }

        public int RunId { get; set; }

        public int CaseId { get; set; }


        public string Comment { get; set; }

        public ResultStatus Status { get; set; }

        private int StatusNum { get; set; }
        


        public RunResult(int runId, int caseId, bool isDebug)
        {
            ISRelease = !isDebug;
            this.RunId = runId;
            this.CaseId = caseId;
            StatusNum = GetStatusNum(Status);
        }

        public void AddResultToCase()
        {
            this.StatusNum = GetStatusNum(this.Status);
            if (ISRelease)
            {

                APIClient client = new APIClient(TestRailAuthValues.Url);
                client.User = TestRailAuthValues.UserName;
                client.Password = TestRailAuthValues.Password;

                var data = new Dictionary<string, object>
                {
                    {"status_id", StatusNum},
                    {"comment", Comment}
                };

                string command = "add_result_for_case/" + RunId + "/" + CaseId;

                // ReSharper disable once UnusedVariable
                JObject r = (JObject) client.SendPost(command, data);
            }
        }

        private int GetStatusNum(ResultStatus status)
        {

            int wip = 0;

            switch (status)
            {
                case ResultStatus.Passed:
                
                    wip = 1 ;
                    break;
                case ResultStatus.Blocked:
                    wip = 2;
                    break;
                case ResultStatus.Failed:
                    wip = 5;
                    break;
                case ResultStatus.Retest:
                    wip = 4;
                    break;
            
            }

            return wip;
        }
    }
}
