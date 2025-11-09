using System;
using System.Collections.Generic;
using Gurock.TestRail;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RecTracAutoHelpers;

namespace Resulter
{
    public class TestRailTestCase
    {
        private readonly int caseId;
        private ProductInterfaces _productInterfaces;
        private Tags _tags;


        public TestRailTestCase(int caseId)
        {
            this.caseId = caseId;
            GetTestCaseFromTestRail();
        }


        public void Update()
        {
            APIClient client = new APIClient(TestRailAuthValues.Url);
            client.User = TestRailAuthValues.UserName;
            client.Password = TestRailAuthValues.Password;




            string command = "update_case/" + caseId.ToString();
            var anObject = JsonConvert.SerializeObject(this);
            JObject obj = JObject.Parse(anObject);

            //TODO: Waiting on a bug fix from TestRail
            client.SendPost(command, obj);
        }

        //Do not be tempted to delete the empty constructor
        //the deserialize (and serialize if I get that working) needs it.
        public TestRailTestCase()
        {
        }

        

        public void AddTagById(int id)
        {
            string tagName = _tags.GetTagNameFromId(id);
            Tag newTag = new Tag();
            newTag.Id = id;
            newTag.Name = tagName;
            _tags.Add(newTag);
        }

        public void TagsClear()
        {
            _tags = new Tags();
        }

        private void GetTestCaseFromTestRail()
        {
            APIClient client = new APIClient(TestRailAuthValues.Url);
            client.User = TestRailAuthValues.UserName;
            client.Password = TestRailAuthValues.Password;


            string command = "get_case/" + caseId.ToString();
            var trCase = client.SendGet(command);
            string trCaseString = trCase.ToString();


            TestRailTestCase currentCase = JsonConvert.DeserializeObject<TestRailTestCase>(trCaseString);
            this.Id = currentCase.Id;
            this.Title = currentCase.Title;
            this.SectionId = currentCase.SectionId;
            this.TemplateId = currentCase.TemplateId;
            this.TypeId = currentCase.TypeId;
            this.PriorityId = currentCase.PriorityId;
            this.MilestoneId = currentCase.MilestoneId;
            this.Refs = currentCase.Refs;
            this.CreatedById = currentCase.CreatedById;
            this.CreatedOnResulted = currentCase.CreatedOnResulted;
            this.Estimate = currentCase.Estimate;
            this.EstimateForcast = currentCase.EstimateForcast;
            this.SuiteId = currentCase.SuiteId;
            this.DisplayOrder = currentCase.DisplayOrder;
            this.IsDeleted = currentCase.IsDeleted;
            this.AutomationId = currentCase.AutomationId;
            this.Description = currentCase.Description;
            this.Preconditions = currentCase.Preconditions;
            this.Steps = currentCase.Steps;
            this.ExpectedResults = currentCase.ExpectedResults;
            this.StepsSeparated = currentCase.StepsSeparated;
            this.Mission = currentCase.Mission;
            this.Goals = currentCase.Goals;
            this.ProductInterfaceResults = currentCase.ProductInterfaceResults;
            this.ModuleResults = currentCase.ModuleResults;
            this.TestSuiteResults = currentCase.TestSuiteResults;
            this.TagResults = currentCase.TagResults;
            this.CCIntegrationsResults = currentCase.CCIntegrationsResults;

            // populate product interfaces property
            ProductInterfaces allInterfaces = new ProductInterfaces();
            _productInterfaces = new ProductInterfaces();
            foreach (int interfaceId in currentCase.ProductInterfaceResults)
            {
                string interfaceName = allInterfaces.GetProductInterfaceNameFromId(interfaceId);
                ProductInterface currentInterface = new ProductInterface();
                currentInterface.Id = interfaceId;
                currentInterface.Name = interfaceName;
                this._productInterfaces.Add(currentInterface);
            }

            // populate tags
            _tags = new Tags();
            foreach (int tagId in TagResults)
            {
                string tagName = _tags.GetTagNameFromId(tagId);
                Tag currentTag = new Tag();
                currentTag.Id = tagId;
                currentTag.Name = tagName;
                _tags.Add(currentTag);
            }
        }


        // So some of these properties are public, which means they are exposed to other code for use.
        // The private ones are present to hold values for the JSon serialize and deserialize for getting and updating cases.
        // Any private one could be used to implement features in the future as needed.
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("title")] public string Title { get; set; }
        [JsonProperty("section_id")] private int SectionId { get; set; }
        [JsonProperty("template_id")] private int TemplateId { get; set; }
        [JsonProperty("type_id")] private int TypeId { get; set; }
        [JsonProperty("priority_id")] private int PriorityId { get; set; }
        [JsonProperty("milestone_id")] private int? MilestoneId { get; set; }
        [JsonProperty("refs")] private string Refs { get; set; }
        
        [JsonProperty("created_by")] public int CreatedById { get; set; }
        [JsonProperty("created_on")] public double CreatedOnResulted { get; set; }
        [JsonProperty("estimate")] private string Estimate { get; set; }
        [JsonProperty("estimate_forecast")] private string EstimateForcast { get; set; }
        [JsonProperty("suite_id")] private int SuiteId { get; set; }
        [JsonProperty("display_order")] private int DisplayOrder { get; set; }
        [JsonProperty("is_deleted")] private int IsDeleted { get; set; }
        [JsonProperty("custom_automation_type")] public int AutomationId { get; set; }
        [JsonProperty("custom_test_description")] private string Description { get; set; }
        [JsonProperty("custom_preconds")] private string Preconditions { get; set; }
        [JsonProperty("custom_steps")] private string Steps { get; set; }
        [JsonProperty("custom_expected")] private string ExpectedResults { get; set; }
        [JsonProperty("custom_steps_separated")] private List<int> StepsSeparated { get; set; }
        [JsonProperty("custom_mission")] private string Mission { get; set; }
        [JsonProperty("custom_goals")] private string Goals { get; set; }

        [JsonProperty("custom_interface_type")]
        private List<int> ProductInterfaceResults { get; set; }

        [JsonProperty("custom_module")]
        private List<int> ModuleResults { get; set; }

        [JsonProperty("custom_test_suite")]
        private List<int> TestSuiteResults { get; set; }

        [JsonProperty("custom_tags")] 
        private List<int> TagResults { get; set; }

        [JsonProperty("custom_cc_integrations")]
        private List<int> CCIntegrationsResults { get; set; }

        public string CreatedByName
        {
            get
            {
                TestRailUsers trUsers = new TestRailUsers();
                return trUsers.GetUserNameFromId(CreatedById);
            }
        }

        public DateTime CreatedOn
        {
            get { return GeneralHelpers.UnixTimeStampToDateTime(CreatedOnResulted); }
        }

        [JsonIgnore]
        public ProductInterfaces ProductInterfaces
        {
            get => _productInterfaces;
            set => _productInterfaces = value;
        }

        [JsonIgnore]
        public Tags Tags
        {
            get => _tags;
            set => _tags = value;
        }
    }
}