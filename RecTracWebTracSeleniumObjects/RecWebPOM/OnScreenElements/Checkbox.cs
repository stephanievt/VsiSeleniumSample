using OpenQA.Selenium;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    /// <summary>
    ///   <para>
    /// A Checkbox in <strong>RecTrac </strong>is made up of a hidden traditional checkbox (INPUT type="checkbox") which
    /// is used to determine if the
    /// checkbox is selected, and its parent BUTTON which receives the CLICK.
    /// </para>
    ///   <para>The FINDER for the checkbox should be a BY object that points at the PARENT button. </para>
    /// </summary>
    /// <seealso cref="Element"/>
    public class Checkbox : Element
    {
        public Checkbox(By finder) : base(finder)
        {
        }

        public Checkbox(IWebElement root, By finder) : base(root, finder)
        {

        }

        public void SetValue(bool check)
        {
            IWebElement thisElement = GetWebElement();
            // get parent
            IWebElement child = thisElement.FindElement(By.XPath(".//input"));
            if (check) // the desired value is SELECTED (check == true)
            {
                if (!child.Selected) // not selected - click - no else since the desired value is SELECTED and it already is.
                {

                    thisElement.Click();
                }
            }
            else // the desired values is NOT selected (check == false)
            {
                if (child.Selected)
                {
                    thisElement.Click();
                }
            }
        }


    }
}
