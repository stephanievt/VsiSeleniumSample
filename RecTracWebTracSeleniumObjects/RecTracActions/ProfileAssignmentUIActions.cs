using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class ProfileAssignmentUIActions
    {
        private static ProfileAssignmentUIActions instance;

        private ProfileAssignmentUIActions()
        {

        }

        public static ProfileAssignmentUIActions Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ProfileAssignmentUIActions();
                }

                return instance;
            }
        }


        public void Navigate()
        {
            string navigator = "Profile Assignments";
            PageHome.Instance.Navigate(navigator);
        }

        public void DragProfileToUser(string profileCode, string profileGroup, string userName)
        {
            ModuleProfileAssignment mod = new ModuleProfileAssignment();
            mod.SetProfileCodeFilter(profileCode);
            mod.SetTypeFilter(profileGroup);
            mod.DragProfileToUser(profileCode, profileGroup, userName);

        }

    }
}
