using System;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class PosInventoryUIActions : ManagementActor, IManagementActor
    {

        private static readonly string NAVIGATOR = "Inventory Management";
        private string qtyOnHand;

        private readonly ModuleInventory modInventory = new ModuleInventory();
        private readonly UpdatePanelPosInventory panelInventory = new UpdatePanelPosInventory();

        public string ShortDescription { get; set; }

        public string QuantityOnHand
        {
            get => modInventory.GetQtyOnHand();
            set
            {
                bool isNum = decimal.TryParse(value, out decimal _);
                if (!isNum)
                {
                    throw new ApplicationException("Cannot convert QuantityOnHand to decimal number.");
                }
                qtyOnHand = value;
            }
        }

        public void Navigate()
        {
            PageHome.Instance.Navigate(NAVIGATOR);
        }

        public void Add(string code)
        {
            modInventory.ClickAddInventoryButton();


            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            panelInventory.SetInventoryCode(code);
            if (!String.IsNullOrEmpty(ShortDescription))
            {
                panelInventory.SetShortDescription(ShortDescription);
            }

            if (!String.IsNullOrEmpty(qtyOnHand))
            {
                panelInventory.SetQuantityOnHand(qtyOnHand);
            }
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            modInventory.DoPrimaryFilter(code);
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return modInventory.IsExists(code);
        }

        public bool IsClonable => true;
    }
}
