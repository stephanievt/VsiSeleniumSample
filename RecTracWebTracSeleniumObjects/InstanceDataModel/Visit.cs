namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class Visit
    {
        public string TeamOrLastName { get; set; }

        public string FirstName { get; set; }

        public string Status { get; set; }

        public bool Equals(Visit target)
        {
            if (TeamOrLastName == target.TeamOrLastName && FirstName == target.FirstName && Status == target.Status)
            {
                return true;
            }

            return false;
        }
    }
}
