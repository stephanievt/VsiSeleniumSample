using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebTracLogin
    {
        bool Visible { get; }

        void SetUserName(string userName);
        void SetPassword(string password);

        void SetPassword(string password, Textbox.KeyToPress keyToPress);
        void LoginClick();
        bool InvalidLoginDisplayed();
    }
}