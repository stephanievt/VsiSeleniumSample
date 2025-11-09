using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernLogin : IWebTracLogin
    {

        public bool Visible
        {
            get
            {

                By by = By.XPath("//h1[@class='page-header' and text()='Login']");
                Element ele = new Element(by, 10);
                return ele.Visible;
            }
        }

        public void SetUserName(string userName)
        {
            By by = By.XPath("//input[@id='weblogin_username']");
            Textbox txt = new Textbox(by);
            txt.SetText(userName);
        }

        public void SetPassword(string password)
        {
            By by = By.XPath("//input[@id='weblogin_password']");
            Textbox txt = new Textbox(by);
            txt.SetText(password); 
        }

        public void SetPassword(string password, Textbox.KeyToPress keyToPress)
        {
            By by = By.XPath("//input[@id='weblogin_password']");
            Textbox txt = new Textbox(by);
            txt.SetText(password, keyToPress);
        }


        public void LoginClick()
        {
            By byActualLogin = By.XPath("//button[@id='weblogin_buttonlogin']");
            Element ele = new Element(byActualLogin);
            ele.Click();
            
        }

        public bool InvalidLoginDisplayed()
        {
            By by = By.XPath("//div[@class='message error']/p[text() = 'You Have Entered the Wrong Login or Password. Please retry.' or starts-with(@text, 'No Matching User Name Found.')]");
            Element ele = new Element(by);
            if (ele.Visible)
            {
                return true;
            }

            return false;

        }

        
    }
}
