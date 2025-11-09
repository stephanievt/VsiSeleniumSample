using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    /// <summary>Exposes button objects that are common to module pages like the CLOSE button visible on tab hover.</summary>
    public class ModuleCommon
    {
        private readonly By byAddButton = By.XPath("//button[@title='Add']");
        private readonly By byBackButton = By.XPath("//button[@title='Back']");
        private readonly By byDetailButton = By.XPath("//button[@title='Detail']");
        private readonly By byMoreButton = By.XPath("//button[@title='More']");
        private readonly By byDeleteButton = By.XPath("//button[starts-with(@title, 'Delete')]");
        private readonly By byChangeButton = By.XPath("//button[starts-with(@title, 'Change')]");
        private readonly By byCloneButton = By.XPath("//button[starts-with(@title, 'Clone')]");
        private readonly By byMoreBUtton = By.XPath("//button[contains(@id, 'buttongroupmore')]");
        private readonly By byImportMenuButton = By.XPath("//button[contains(@id, 'buttonimport')]");

        private static readonly By byTab = By.XPath("//a[@class='active header-tab']");

        public enum DataGridOptions
        {
            ClearFilters,
            HideFilters,
            ShowOnlySelected,
            ClearSelected,
            SelectAllRows,
            TurnOffAutoFiltering,
            ToggleGroups,
            ExportCommaDelimited,
            PrintFriendlyTable,
            ShowSettings
        }

        public void AddButtonClick()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Button btnAdd = new Button(byAddButton);
            btnAdd.Click();
        }

        public void BackButtonClick()
        {
            Button btn = new Button(byBackButton);
            btn.Click();
        }

        public void DetailButtonClick()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Button btn = new Button(byDetailButton);
            btn.Click();
        }

        public void MoreButtonClick()
        {
            Button btnMore = new Button(byMoreButton);
            btnMore.Click();
        }

        public void DeleteButtonClick()
        {
            Button btnDelete = new Button(byDeleteButton);
            btnDelete.Click();
        }

        public void ChangeButtonClick()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Button btnChange = new Button(byChangeButton);
            btnChange.Click();
        }

        public void CloneButtonClick()
        {
            Button btn = new Button(byCloneButton);
            btn.Click();
        }

        /// <summary>  Does the combination of actions/clicks to perform a delete with dialog responses (where applicable).</summary>
        public void DoDeleteEntire()
        {
            MoreButtonClick();
            DeleteButtonClick();
            Dialog dlgInfo = new DialogInformation();
            if (dlgInfo.Displayed)
            {
                dlgInfo.ClickButtonByButtonTitle(RectracDomStringConstants.ButtonYesTitle);
            }

            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        /// <summary>Hovers over active module tab to expose the close button then clicks the close button.</summary>
        public void CloseActiveTabEntire()
        {
            By byClosePanelButton = By.XPath(".//button[@title='Close Panel']");
            Element tab = new Element(byTab);
            Button close = new Button(tab, byClosePanelButton);

            string js =
                "arguments[0].style.height='auto'; arguments[0].style.visibility='visible'; arguments[0].style.display='inline';";
            IWebDriver driver = BrowserWindow.GetInstance().Driver;
            IWebElement element = close.GetWebElement();
            ((IJavaScriptExecutor) driver).ExecuteScript(js, element);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            close.Click();
        }

        public void CloseTabByTitle(string title)
        {
            // get container by the anchor title
            By byTabLocal = By.XPath("//a[@title='" + title + "']");
            By byClosePanelButton = By.XPath(".//button[@title='Close Panel']");
            Element tab = new Element(byTabLocal);
            Button close = new Button(tab, byClosePanelButton);

            string js =
                "arguments[0].style.height='auto'; arguments[0].style.visibility='visible'; arguments[0].style.display='inline';";
            IWebDriver driver = BrowserWindow.GetInstance().Driver;
            IWebElement element = close.GetWebElement();
            ((IJavaScriptExecutor) driver).ExecuteScript(js, element);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);

            close.Click();

        }

        public void ClickMoreButton()
        {
            Button btn = new Button(byMoreBUtton);
            btn.Click();
        }

        public void ClickImportMenu()
        {
            Button btn = new Button(byImportMenuButton);
            btn.Click();
        }

        public void TemplatesClick()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath("//button[@title='Templates']");
            Button btn = new Button(by);
            btn.Refresh();
            btn.Click();
        }

        public void SelectDataGridOptions(DataGridOptions option)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By byOptionsButton = By.XPath("//button[@title='Options']");
            //Button btnOptions = new Button(byOptionsButton);
            //btnOptions.Click();
            Elements buttons = new Elements(byOptionsButton);
            foreach (Element button in buttons)
            {
                if (button.Visible)
                {
                    button.Click();
                    break;
                }
                
            }

            string[] split = Regex.Split(option.ToString(), @"(?<!^)(?=[A-Z])");
            string itemToSelect = "";
            foreach (string item in split)
            {
                itemToSelect = itemToSelect + " " + item;
            }

            itemToSelect = itemToSelect.Trim();
            By byItemToSelect = By.XPath("//a[text()='" + itemToSelect + "']");
            Element eleItemToSelect = new Element(byItemToSelect);
            eleItemToSelect.Click();
        }

        public List<string> GetAllTemplates()
        {
            List<string> wip = new List<string>();

            // get ul 
            By byUl = By.XPath("//ul[starts-with(@class, 'datagrid-tools-context-menu ui-menu')]");
            Element ul = new Element(byUl);
            Elements lis = new Elements(ul, By.TagName("li"));
            foreach (Element li in lis)
            {
                wip.Add(li.Text);
            }

            return wip;
        }
    }
}
