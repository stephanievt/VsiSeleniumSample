using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Resulter
{
    public class TestRailCaseHistories
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("created_on")]
        public double CreatedOnResult { get; set; }

        public DateTime CreatedOn
        {
            get
            {
                return RecTracAutoHelpers.GeneralHelpers.UnixTimeStampToDateTime(CreatedOnResult);
            }
        }

        [JsonProperty("type_id")]
        public int TypeId { get; set; }

        [JsonProperty("changes")]
        public List<TestRailCaseHistoryChanges> Changes { get; set; }


    }
}
