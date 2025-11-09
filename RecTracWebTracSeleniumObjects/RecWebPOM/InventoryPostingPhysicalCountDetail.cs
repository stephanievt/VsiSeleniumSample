using System.Globalization;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InventoryPostingPhysicalCountDetail
    {
        private static InventoryPostingPhysicalCountDetail instance;

        private InventoryPostingPhysicalCountDetail()
        {

        }

        public static InventoryPostingPhysicalCountDetail Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InventoryPostingPhysicalCountDetail();
                }

                return instance;
            }
        }

        public void SetNewSellQtyOneHand(float value)
        {
            string valueToSet = value.ToString(CultureInfo.InvariantCulture);
            By by = By.XPath(".//input[starts-with(@id, 'inventorypostingcount_newsellqtyonhand')]");
            Element container = MainContainer();
            Textbox txt = new Textbox(container, by);
            txt.SetText(valueToSet);
        }

        public void ProcessButtonClick()
        {
            By by = By.XPath("//button[@title='Process']");
            Button btn = new Button(by);
            btn.Click();

        }

        private Element MainContainer()
        {
            By bySpanWithTitle = By.XPath("//span[text()='Physical Count Post']");
            Element eleSpan = new Element(bySpanWithTitle);
            Element divChild = eleSpan.GetAncestorElement("div");
            Element eleContainer = divChild.GetParentElement("div");
            return eleContainer;

        }

    }
}
