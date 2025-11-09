using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogDefaultRecordAdd
    {
        private const string title = "Default Record Add";
        readonly Dialog dialog = new Dialog(title);

        public void ContinueButtonClick()
        {
            dialog.ContinueButtonClick();
        }

        public bool Displayed
        {
            get { return dialog.Displayed; }
        }

    }
}
