using OpenQA.Selenium;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    /// <summary>  This class' finder is the BUTTON that is clicked to drop the list.</summary>
    /// <seealso cref="Element" />
    public class WebtracModernSelect : Element 
    {
        public WebtracModernSelect(By finder) : base(finder)
        {
            this.finder = finder;
        }

        public void SelectItemByText(string value)
        {
            //Click the button
            Button btn = new Button(finder);
            btn.Click();

            //month
            By containDiv = By.XPath(".//following-sibling::div");
            Element ele = new Element(btn, containDiv);
            By byItem = By.XPath(".//ul/li[@title='" +  value + "']/span");
            Element eleItem = new Element(ele, byItem);
            eleItem.Click();



        }

    }
}
