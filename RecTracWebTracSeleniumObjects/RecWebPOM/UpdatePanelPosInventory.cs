using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelPosInventory : UpdatePanelsCommonButtons, IUpdatePanel
    {

        private static readonly By byInventoryCode = By.XPath("//input[@name ='psinventory_inventorycode']");
        private static readonly By byShortDesc = By.XPath("//input[@name = 'psinventory_shortdescription']");
        private static readonly By byQtyOnHand = By.XPath("//input[@name = 'psinventory_quantityonhand']");


        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetInventoryCode(string value)
        {
            Textbox txt = new Textbox(byInventoryCode);
            txt.SetText(value);
        }

        public bool IsInventoryCodeEnabled 
        {
            get
            {
                Thread.Sleep(GenericConstantHelper.LongTimeout);
                return new Textbox(byInventoryCode).Enabled;
            }
        }



        public void SetShortDescription(string value)
        {
            Textbox txt = new Textbox(byShortDesc);
            txt.SetText(value);
        }

        public void SetQuantityOnHand(string qty)
        {
            string quantityToEnter = qty;
            Textbox txt = new Textbox(byQtyOnHand);
            txt.SetText(quantityToEnter, Textbox.MaskType.Numeric);
        }
    }
}
