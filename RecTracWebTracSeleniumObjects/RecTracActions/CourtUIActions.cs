using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class CourtUIActions : ManagementActor, IManagementActor
    {

        private readonly FacilityUIActions actions = new FacilityUIActions();

        public void Navigate()
        {
            PageHome.Instance.Navigate("Court Management");
        }

        public void Add(string code)
        {
            actions.Add(code);
        }

        public void Delete(string code)
        {
            actions.Delete(code);
        }

        public bool IsExists(string code)
        {
            return actions.IsExists(code);
        }

        public bool IsClonable => true;
    }
}
