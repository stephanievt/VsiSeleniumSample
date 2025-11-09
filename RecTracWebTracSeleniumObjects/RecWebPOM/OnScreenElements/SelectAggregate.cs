using System.Collections.ObjectModel;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    /// <summary>
    ///   <para>  Unlike the Select class, this is the means of accessing the select looking element in RecTrac which is made up of a
    /// text box, a button and a UL which is displayed on button click.</para>
    /// </summary>
    public class SelectAggregate
    {

        private readonly string selectName;

        /// <summary>  This constructor takes a <strong>string </strong>which is the <strong>name</strong> of the select which is part of
        /// the aggregate drop down.</summary>
        /// <param name="selectName">Name of the select.</param>
        public SelectAggregate(string selectName)
        {
            this.selectName = selectName;
        }

        public void SelectItem(string value)
        {
            ClickButtonToDrop();

            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            // file UL that is displaued
            By ul = By.XPath("//ul[contains(@class, 'ui-menu')]");
            ReadOnlyCollection<IWebElement> elements = BrowserWindow.GetInstance().Driver.FindElements(ul);
            foreach (var element in elements)
            {
                if (element.Displayed)
                {
                    new Element(element).Highlight();
                    IWebElement li = element.FindElement(By.LinkText(value));

                    new Element(li).Highlight();
                    li.Click();
                    break;
                }

            }

        }

        public void SelectItem(bool value)
        {
            string selectValue;

            if (value)
            {
                selectValue = "Yes";
            }
            else
            {
                selectValue = "No";
            }
            SelectItem(selectValue);
        }

        public void CheckAll()
        {
            ClickButtonToDrop();

            Element root = new Element(By.XPath("//div[contains(@class, 'ui-multiselect-menu')]"));
            Element clickAllLink = new Element(root, By.ClassName("ui-multiselect-all"));
            clickAllLink.Click();

        }

        private void ClickButtonToDrop()
        {
            // create button to click
            string wip = "//select[@name='" + selectName + "']/following-sibling::button";
            By byButton = By.XPath(wip);
            Button btn = new Button(byButton);
            btn.Click();

        }

        public bool Visible
        {
            get
            {
                string wip = "//select[@name='" + selectName + "']/following-sibling::button";
                By byButton = By.XPath(wip);
                Button btn = new Button(byButton);
                return btn.Visible;
            }
        }
    }
}
