using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogPermissionOverride : Dialog
    {
        public static string title = "Information";

        public DialogPermissionOverride() : base(title)
        {
            
        }

        public new string MessageText
        {
            get
            {
                By byMessage = By.XPath("//div[starts-with(@id, 'permissionoverride_message')]/p");
                Element ele = new Element(byMessage);
                return ele.Text;
            }
        }

        public void SetUserName(string value)
        {
            By by = By.XPath("//input[@name='permissionoverride_overrideusername']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetPassword(string value)
        {
            By by = By.XPath("//input[@name='permissionoverride_overridepassword']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }
    }
}
