using OpenQA.Selenium;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class PickListElement : Element
    {
        // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
        private readonly Textbox inputBox;
        // ReSharper disable once NotAccessedField.Local
        private Element containingDiv;
        // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
        private readonly Element containingSpan;
        private readonly Element btnToDisplaySelection;

        /// <summary>
        /// This allows access to elements of a PickList element in RecTrac. The constructor takes the
        /// NAME property of the containing INPUT, which is the most readily idenitified element, and other relatives are found from it.
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="inputName">Name property of the input.</param>
        public PickListElement(Element parent, string inputName)
        {
            
            By byinput = By.XPath(".//input[@name='" + inputName  + "']");
            inputBox = new Textbox(parent, byinput);

            containingSpan = inputBox.GetParentElement("span");
            containingDiv = containingSpan.GetParentElement("div");

            btnToDisplaySelection = containingSpan.GetFollowingSibling("button");
        }

        public void SelectionButtonClick()
        {
            btnToDisplaySelection.Click();
        }

    }
}
