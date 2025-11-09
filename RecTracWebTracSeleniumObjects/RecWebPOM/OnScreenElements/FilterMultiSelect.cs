using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class FilterMultiSelect
    {
        private readonly By finder;

        // finder for hidden select from which other elements are determined
        public FilterMultiSelect(By finder)
        {

            this.finder = finder;

        }

        public void SelectSingleItem(string itemDisplay)
        {
            UncheckAll();
            Element root = GetDropDownRoot();
            By byItem = By.XPath(".//span[text()='" + itemDisplay + "']/preceding-sibling::input");
            Element element = new Element(root, byItem);
            element.Click();
            CloseDrop();
        }
        public void UncheckAll()
        {

            ClickButton();
            Element root = GetDropDownRoot();

            
            By byUncheckAll = By.XPath(".//div/ul/li[2]/a");

            Element uncheckAllLink = new Element(root, byUncheckAll);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            uncheckAllLink.Click();

        }

        private Element GetDropDownRoot()
        {
            By byDropDownList = By.XPath("//div[starts-with(@class, 'ui-multiselect-menu')]");
            Elements rootCandidates = new Elements(byDropDownList);

            foreach (Element rootCandidate in rootCandidates)
            {
                if (rootCandidate.Visible)
                {
                    return rootCandidate;

                }

            }

            throw new ApplicationException("Error in framework. Drop down root div not found.");
        }

        private void CloseDrop()
        {
            By by = By.XPath(".//a[@class='ui-multiselect-close']");
            Element root = GetDropDownRoot();
            Element ele = new Element(root, by);
            ele.Click();
        }

        private void ClickButton()
        {
            Element select = new Element(finder);
            By bySiblingButton = By.XPath(".//following-sibling::button");
            Element button = new Element(select, bySiblingButton);
            button.Click();
        }
    }
}
