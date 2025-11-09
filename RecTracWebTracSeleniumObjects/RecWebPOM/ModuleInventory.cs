using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleInventory : ModuleCommon, IModule
    {

        private static readonly By byDataTable = By.XPath("//table[starts-with(@id, 'psinventorymain_datagrid')]");

        private static readonly By byInventoryCodeFilter =
            By.XPath("//input[contains(@name,'filter_psinventory_inventorycode')]");

        private static readonly By byShortDescription =
            By.XPath("//td[@data-property='psinventory_shortdescription']/div");

        private static readonly By byAddItemButton =
            By.XPath("//button[starts-with(@id, 'psinventorymain_buttonadd')]");

        private static readonly By byQtyOnHand = By.XPath("//td[@data-property='psinventory_quantityonhand']/div/span");

        public Table DataGrid => new Table(byDataTable);

        public void DoPrimaryFilter(string value)
        {
            SetInventoryCodeFilter(value);
        }

        public string GetChangedText()
        {
            return GetShortDescription();
        }

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;

        public bool IsExists(string code)
        {
            By byCodeColumn = By.XPath(".//td[@data-property='psinventory_inventorycode']/div");

            DoPrimaryFilter(code);
            foreach (Element row in DataGrid.Rows)
            {
                Elements allColumnVals = new Elements(row, byCodeColumn);
                foreach (Element col in allColumnVals)
                {
                    if (col.Text.ToLower() == code.ToLower())
                    {
                        return true;
                    }
                }

            }

            return false;
        }

        public void SetInventoryCodeFilter(string value)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Textbox txt = new Textbox(byInventoryCodeFilter);
            txt.SetText(value, Textbox.KeyToPress.Enter);
            if (DataGrid.RowCount != 0)
            {
                DataGrid.SelectRow(1);
            }
        }

        public string GetShortDescription()
        {
            Element ele = new Element(byShortDescription);
            return ele.Text;
        }

        public void ClickAddInventoryButton()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Element btn = new Element(byAddItemButton);
            btn.Click();
        }

        public void ClickAddRecipeItemButton()
        {
            By byRecipeButton = By.XPath("//button[@title='Add Recipe Item']");
            Button btn = new Button(byRecipeButton);
            btn.Click();
        }

    public string GetQtyOnHand()
        {
            Element ele = new Element(byQtyOnHand);
            return ele.Text;
        }
    }
}
