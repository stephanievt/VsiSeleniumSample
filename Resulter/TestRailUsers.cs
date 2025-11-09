using Gurock.TestRail;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace Resulter
{
    public class TestRailUsers
    {
        private readonly List<TestRailUser> users = new List<TestRailUser>();



        public TestRailUsers()
        {
            PopulateUsers();
        }


        private void PopulateUsers()
        {
            APIClient client = new APIClient(TestRailAuthValues.Url);
            client.User = TestRailAuthValues.UserName;
            client.Password = TestRailAuthValues.Password;


            string command = "get_users";
            JArray trUsers = (JArray)client.SendGet(command);
            foreach (var trUser in trUsers)
            {
                TestRailUser currentUser = new TestRailUser();
                currentUser.Id = Convert.ToInt32(trUser["id"].ToString());
                currentUser.Name = trUser["name"].ToString();
                users.Add(currentUser);
            }
        }

        public string GetUserNameFromId(int id)
        {
            string name = null;
            foreach (var user in users)
            {
                if (user.Id == id)
                {
                    name = user.Name;
                    break;
                }
            }
            return name;
        }

    }
}
