using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleProfileAssignment
    {

        private readonly By byRecordCodeFilterInput = By.XPath("//input[contains(@name, 'filter_saprofile_recordcode')]");
        private static readonly By byRecordCodeFilterType = By.XPath("//select[contains(@name, 'filterby_saprofile_recordcode')]");
        private static readonly By byProfileTable = By.XPath("//table[starts-with(@id, 'profilelist')]");


        private readonly By byTypeFilterInput = By.XPath("//input[contains(@name, 'filter_saprofile_recordtype')]");
        private readonly By byTypeSelect = By.XPath("//select[contains(@name, 'filterby_saprofile_recordtype')]");

        public void SetProfileCodeFilter(string value)
        {

            FilterType filterType = new FilterType(byRecordCodeFilterType);
            filterType.SelectOption("Equals");
            Textbox txtActivityCodeFilter = new Textbox(byRecordCodeFilterInput);
            txtActivityCodeFilter.SetText(value, Textbox.KeyToPress.Enter);
        }

        public void SetTypeFilter(string value)
        {
            FilterType filterType = new FilterType(byTypeSelect);
            filterType.SelectOption("Equals");
            Textbox txt = new Textbox(byTypeFilterInput);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        /// <summary>  MUST have perfomed a unique filter to use this method. The desired profile MUST be the only one.</summary>
        /// <param name="profileCode">The profile code.</param>
        /// <param name="profileGroup">The profile group.</param>
        /// <param name="userName">Name of the user.</param>
        public void DragProfileToUser(string profileCode, string profileGroup, string userName)
        {

            // Get the row to drag
            By byGroupToExpand = By.XPath("//tr[@data-groupid='" + profileGroup + "']/td/div/span");
            Table table = new Table(byProfileTable);
            IWebElement tableElement = table.GetWebElement();
            Element expandCaret = new Element(tableElement, byGroupToExpand);
            string sClass = expandCaret.GetWebElement().GetAttribute("class");
            if (sClass.Contains("ui-icon-plus"))
            {
                expandCaret.Click();
            }

            By byCellWithProfiles = By.XPath("//td[@data-property='saprofile_recordcode']/div");
            IWebElement cell = tableElement.FindElement(byCellWithProfiles);
            By byCellParent = By.XPath("./ ..");
            IWebElement row = cell.FindElement(byCellParent);
            new Element(row).Highlight();


            // get the a tag for the drop destination.
            // get the LI tag for USER   profile-0
            By byUserListItem = By.XPath("//li[@id='profile-0']");
            Element liUser = new Element(byUserListItem);
            IWebElement liUserElement = liUser.GetWebElement();


            // get the caret for expansion
            Element caret = new Element(liUserElement, By.TagName("ins"));
            caret.Highlight();
            if (caret.GetAttribute("class") == "jstree-icon ui-icon ui-icon-triangle-1-e") // this class indicates collapsed thus clicking expands
            {
                caret.Click();
            }
            caret.Lowlight();

            By byUserAnchor = By.XPath("//a[contains(text(), '" + userName + "')]");
            Element userAnchor = new Element(liUserElement, byUserAnchor);
            IWebElement userAnchorElement = userAnchor.GetWebElement();
            userAnchor.Highlight();

            // perform drag and drop
            //Using Action class for drag and drop.		
            Actions act = new Actions(BrowserWindow.GetInstance().Driver);
            new Element(row).Highlight();
            new Element(userAnchorElement).Highlight();
            act.DragAndDrop(row, userAnchorElement).Build().Perform();

        }

    }
}
