using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public enum HouseholdLevel
    {
        Primary,
        Secondary,
        Dependant
    }
    public class HouseholdMemberInfo
    {
        private string firstName;
        private string lastName;


        public HouseholdMemberInfo()
        {
            HouseholdLevel = HouseholdLevel.Primary; // default
        }

        public string FirstName
        {
            get => firstName;
            set => firstName = value;
        }

        public string LastName
        {
            get => lastName;
            set => lastName = value;
        }

        public bool IsSecondaryGuardian
        {
            get
            {
                if (HouseholdLevel == HouseholdLevel.Secondary)
                {
                    return true;
                }
                return false;
            }
            
        }

        public HouseholdLevel HouseholdLevel { get; set; } 

        public string FullName => FirstName + " " + LastName;

        public string PurchasebleItem { get; set; }

        // So sometimes when the framework is begun, properties are made based on a small set of data, like one item for a household.
        // The framework gets expanded. See AllWebTracSelectableForPurchasableItem. This could be replaced with that sub 0.
        public Element FirstWebTracSelectableForPurchasableItem { get; set; }

        public Elements AllWebTracSelectableForPurchasableItem { get; set; }
    }
}
