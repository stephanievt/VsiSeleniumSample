using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class ActivitySectionInquiryUIActions
    {

        public void Navigate()
        {
            PageHome.Instance.Navigate("Section Inquiry");
        }

        public void SelectSection(ActivitySectionInfo actSect)
        {
            InquiryModuleHouseholdActivitySection.SelectSection(actSect);
        }
    }
}
