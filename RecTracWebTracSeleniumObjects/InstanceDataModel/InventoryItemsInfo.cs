using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class InventoryItemsInfo : IEnumerable<InventoryInfo>
    {
        private readonly List<InventoryInfo> _inventoryitems = new List<InventoryInfo>();

        public InventoryInfo this[int i] => _inventoryitems[i];

        public void Add(InventoryInfo item)
        {
            _inventoryitems.Add(item);
        }

        public IEnumerator<InventoryInfo> GetEnumerator()
        {
            return _inventoryitems.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count
        {
            get { return _inventoryitems.Count; }
        }

        public bool InventoryExists(InventoryInfo item)
        {
            foreach (InventoryInfo checkItem in _inventoryitems)
            {
                if (checkItem.ShortDesc == item.ShortDesc && checkItem.LongDesc == item.LongDesc)
                {
                    return true;
                }
            }

            return false;
        }


    }
}
