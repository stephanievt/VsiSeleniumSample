namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class Enrollment
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Status { get; set; }

        public bool Equals(Enrollment target)
        {
            if (FirstName == target.FirstName && LastName == target.LastName && Status == target.Status)
            {
                return true;
            }

            return false;
        }
    }
}
