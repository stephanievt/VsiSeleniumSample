using System;
using System.Collections.ObjectModel;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    /// <summary>
    ///   <para>  Unlike the Select class, this is the means of accessing the select looking element in RecTrac which is made up
    /// of a text box,
    /// a button and a UL which is displayed on button click.</para>
    /// </summary>
    public class SelectMulti
    {

        private readonly string selectName;


        /// <summary>  This constructor takes a <strong>string </strong>which is the PART of the <strong>name</strong> of the select which is part of the
        /// aggregate drop down.</summary>
        /// <param name="selectName">Name of the select.</param>
        public SelectMulti(string selectName)
        {
            this.selectName = selectName;
        }


        public void SelectItem(string inputTitle)
        {
            ClickButtonToDrop();

            // file UL that is displayed
            By ul = By.XPath("//ul[contains(@class, 'ui-multiselect-checkboxes')]");
            ReadOnlyCollection<IWebElement> elements = BrowserWindow.GetInstance().Driver.FindElements(ul);
            foreach (var element in elements)
            {
                if (element.Displayed)
                {
                    new Element(element).Highlight();
                    // input with title of the text passed
                    By byDesiredMenuItem = By.XPath(".//input[@title='" + inputTitle + "']");
                    Element ele = new Element(element, byDesiredMenuItem);
                    ele.Highlight();
                    IWebElement chk = ele.GetWebElement();
                    if (!chk.Selected)
                    {
                        ele.Click();
                    }
                    ClickButtonToDrop();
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
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            ClickButtonToDrop();
            
            Elements rootCandidates = new Elements(By.XPath("//div[contains(@class, 'ui-multiselect-menu')]"));
            Element root = null;
            foreach (var candidate in rootCandidates)
            {
                if (candidate.Visible)
                {
                    root = candidate;
                }
                
            }

            if (root == null)
            {
                throw new ApplicationException("Root not found");
            }
            Element clickAllLink = new Element(root, By.ClassName("ui-multiselect-all"));
            clickAllLink.Click();
            ClickButtonToDrop();

        }

        public void UnCheckAll()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            ClickButtonToDrop();

            Elements rootCandidates = new Elements(By.XPath("//div[contains(@class, 'ui-multiselect-menu')]"));
            Element root = null;
            foreach (var candidate in rootCandidates)
            {
                if (candidate.Visible)
                {
                    root = candidate;
                }

            }

            if (root == null)
            {
                throw new ApplicationException("Root not found");
            }
            Element clickAllLink = new Element(root, By.ClassName("ui-multiselect-none"));
            clickAllLink.Click();
            ClickButtonToDrop();
        }

        private void ClickButtonToDrop()
        {
            // create button to click
            string wip = ByStringForButton();
            By byButton = By.XPath(wip);
            Elements eles = new Elements(byButton);
            int eleLast = eles.Count - 1;
            eles[eleLast].Click();

        }

        public bool Visible
        {
            get
            {
                string wip = ByStringForButton();
                By byButton = By.XPath(wip);
                Button btn = new Button(byButton);
                return btn.Visible;
            }
        }

        private string ByStringForButton()
        {
            return "//select[contains(@name, '" + selectName + "')]/following-sibling::button";

        }
    }
}
