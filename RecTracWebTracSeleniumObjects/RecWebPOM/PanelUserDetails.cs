using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class PanelUserDetails : Element
    {
        private static readonly By byThis = By.XPath("//div[@id='user-details-popout']");

        private string fullName;
        private string userName;
        private string userGroup;
        private string cashDrawer;

        public PanelUserDetails() : base(byThis)
        {
            PopulatePageData();
        }

        public string FullName => fullName;
        public string UserName => userName;
        public string UserGroup => userGroup;
        public string CashDrawer => cashDrawer;


        private void PopulatePageData()
        {
            Elements elements = new Elements(this, By.TagName("h3"));
            fullName = elements[0].Text;

            Element next = elements[1].GetFollowingSibling("p");
            userName = next.Text;

            next = elements[2].GetFollowingSibling("p");
            userGroup = next.Text;

            //The workstation sometimes displays and sometimes does not
            // which affects the position of the cash drawer.
            if (elements[3].Text == "Workstation")
            {
                next = elements[4].GetFollowingSibling("p");

            }
            else
            {
                next = elements[3].GetFollowingSibling("p");
            }
            cashDrawer = next.Text;
        }

    }
}
