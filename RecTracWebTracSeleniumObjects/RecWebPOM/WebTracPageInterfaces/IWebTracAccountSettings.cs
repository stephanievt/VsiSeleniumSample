namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebTracAccountSettings
    {
        /// <summary>  Returns a BOOLEAN if this page is found based on the Account Settings header of the page.</summary>
        /// <returns>
        ///   <c>true</c> if this instance is visible; otherwise, <c>false</c>.</returns>
        bool IsVisible();

        void SetCurrentPassword(string value);
        void SetNewPassword(string value);
        void SetConfirmRetypePassword(string value);
        void Submit();
        void SetNewEmail(string value);
        void SetConfirmEmail(string value);
        string CurrentLogin { get; }
    }
}