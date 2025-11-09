namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class UserInfo
    {
        public string UserName { get; set; }

        public string Password { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string FullName => FirstName + " " + LastName;

        // eventually tests will have users with more than one group
        // a new property or a refactor here will happen then
        public string UserGroup { get; set; }

        public string CashDrawer { get; set; }
    }
}
