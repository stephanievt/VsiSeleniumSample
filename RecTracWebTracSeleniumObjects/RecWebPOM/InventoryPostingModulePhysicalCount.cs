using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InventoryPostingModulePhysicalCount
    {

        private static InventoryPostingModulePhysicalCount instance;

        private InventoryPostingModulePhysicalCount()
        {

        }

        public static InventoryPostingModulePhysicalCount Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InventoryPostingModulePhysicalCount();
                }

                return instance;
            }
        }

        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'inventoryposting_datagrid')]/tbody"));

        public void SetInventoryCodeFilter(string value)
        {
            By byInventoryCodeFilter = By.XPath("//input[contains(@name, 'filter_psinventory_inventorycode')]");
            Textbox txt = new Textbox(byInventoryCodeFilter);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }
    }
}
