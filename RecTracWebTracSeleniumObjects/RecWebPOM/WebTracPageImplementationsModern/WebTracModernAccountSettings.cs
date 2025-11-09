using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernAccountSettings : IWebTracAccountSettings
    {
        private static readonly By byPageTitle = By.TagName("h1");
        private static readonly string pageTitle = "Account Settings";
        private static readonly By byCurrentLogin = By.XPath("//div[@id='webaccount_currentlogin']/p");
        private static readonly By byCurrentPassword = By.XPath("//input[@id='webaccount_currentpassword']");
        private static readonly By byNewPassword = By.XPath("//input[@id='webaccount_newpassword']");
        private static readonly By byConfirmPassword = By.XPath("//input[@id='webaccount_newpassword_2']");
        private static readonly By bySubmitButton = By.XPath("//button[@id='webaccount_buttonsubmit']");
        private static readonly By byNewEmail = By.XPath("//input[@id='webaccount_newemail']");
        private static readonly By byConfirmNewEmail = By.XPath("//input[@id='webaccount_newemail_2']");


        /// <summary>  Returns a BOOLEAN if this page is found based on the Account Settings header of the page.</summary>
        /// <returns>
        ///   <c>true</c> if this instance is visible; otherwise, <c>false</c>.</returns>
        public bool IsVisible()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);// this mechanism needs a wee wait
            Element lblPageTitle = new Element(byPageTitle);
            if (lblPageTitle.Exists)
            {
                if (string.Equals(lblPageTitle.Text, pageTitle))
                {
                    return true;
                }
                return false;
            }

            return false;
        }

        public void SetCurrentPassword(string value)
        {
            Textbox txt = new Textbox(byCurrentPassword);
            txt.SetText(value);
        }

        public void SetNewPassword(string value)
        {
            Textbox txt = new Textbox(byNewPassword);
            txt.SetText(value);
        }

        public void SetConfirmRetypePassword(string value)
        {
            Textbox txt = new Textbox(byConfirmPassword);
            txt.SetText(value);
        }

        public void Submit()
        {
            Button btn = new Button(bySubmitButton);
            btn.Click();
        }

        public void SetNewEmail(string value)
        {
            Textbox txt = new Textbox(byNewEmail);
            txt.SetText(value);
        }

        public void SetConfirmEmail(string value)
        {
            Textbox txt = new Textbox(byConfirmNewEmail);
            txt.SetText(value);
        }
        public string CurrentLogin
        {

            get
            {
                string fixedLable = "Current Login:  ";
                int endPosition = fixedLable.Length - 1;

                Element element = new Element(byCurrentLogin);
                string wip = element.Text;
                wip = wip.Remove(0, endPosition);
                return wip;
            }
        }
    }
}
