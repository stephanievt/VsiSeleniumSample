using Newtonsoft.Json;

namespace Resulter
{
    public class TestRailCaseHistoryChanges
    {

        [JsonProperty("type_id")]
        public int TypeId { get; set; }

        [JsonProperty("field")]
        public string Field { get; set; }


    }
}
