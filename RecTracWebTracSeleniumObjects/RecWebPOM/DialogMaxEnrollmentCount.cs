using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    // most dialogs use one of the dialog by title classes.
    // there is one place where the max enrollment count is positioned with the title Information
    // on top of another dialog with the tile information.
    // To get to the right dialog, the internal text will be used.
    public class DialogMaxEnrollmentCount : Dialog
    {
        private bool displayed;

        public DialogMaxEnrollmentCount()
        {
            
            By by = By.XPath("//div[starts-with(@id, 'globalsalesissuescreen_message')]/p");
            Element textEle = new Element(by);

            if (textEle.Text.Contains("Do you want to override the Max ENROLLMENT Count"))
            {
                displayed = true;
            }
        }

        public new bool Displayed => displayed;

    }
}
