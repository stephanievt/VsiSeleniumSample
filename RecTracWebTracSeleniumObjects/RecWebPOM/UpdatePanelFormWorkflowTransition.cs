using System.ComponentModel;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelFormWorkflowTransition : UpdatePanelsCommonButtons, IUpdatePanel
    {

        public readonly TriggerAction defaultChangeAction = TriggerAction.PatronNotification;
        
        public enum TriggerAction
        {
            [Description("Staff Notification")]
            StaffNotification,
            [Description("Patron Notification")]
            PatronNotification,
            [Description("Alternate Notification")]
            AlternateNotification,
            [Description("Assignment")]
            Assignment
        }

        // This is a crudclone method -- this item differs in that it does not use a code.
        public void SetChangeValue(string value)
        {
            string selectText = GeneralHelpers.GetEnumDescription(defaultChangeAction);
            SelectMulti sele = new SelectMulti("saformtransition_triggeraction");
            sele.SelectItem(selectText);    
            // also set text
            SetPatronNotificationText(value); // doesn't really matter what we set it to.
        }

        public void SetPatronNotificationText(string value)
        {
            By by = By.XPath("//textarea[@name='saformtransition_patronnotificationtext']");
            Textbox txt = new Textbox(by); // it's a textarea... but whatever works. No real need for a separate element type
            txt.SetText(value);
        }
    }
}
