using OpenQA.Selenium;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    /// <summary>
    /// Given an element in RecTrac that you are trying to access, pass the element into this class constructor to determine if the expandable/collapsible group to which it is included
    /// to set collapsed property as needed.
    /// </summary>
    public class Group : Element
    {

        public Element rect
        {
            get
            {
                return new Element(this, By.CssSelector("div.rect"));
            }
        }

        public Element header
        {
            get
            {
                return new Element(this, By.CssSelector("h4.header"));
            }
        }

        /// <summary>
        /// Instantiate the Group class by passing a element you want to find the group of.
        /// </summary>
        /// <param name="el"></param>
        public Group(Element el) 
        {
            this.webElement = el.GetAncestorElement("div[contains(@class,'group')]").GetWebElement();
        }

        public bool Collapsed
        {
            // ReSharper disable once ValueParameterNotUsed
            set
            {
                if (Exists && HasClass("collapse") && rect.Exists && header.Exists)
                {
                    header.Click();
                }
            }

            get
            {
                // The group has to exist with a class of collapse and a div below that with a rect class has to 
                // also exist that is not visible to beconsidered to be collapsed.
                if (Exists && HasClass("collapse") && rect.Exists && !rect.Visible)
                {
                    return true;
                }
                return false;
            }
        }

    }
}
