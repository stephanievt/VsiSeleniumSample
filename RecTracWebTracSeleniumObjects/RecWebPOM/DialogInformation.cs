using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogInformation : OnScreenElements.Dialog
    {
        private static readonly string title = RectracDomStringConstants.InformationDialogTitle;

        public DialogInformation() : base(title)
        {

        }
    }
}
