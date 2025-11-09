using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class RentalItemsInfo : IEnumerable<RentalItemInfo>
    {
        private readonly List<RentalItemInfo> _rentalItems = new List<RentalItemInfo>();


        public IEnumerator<RentalItemInfo> GetEnumerator()
        {
            return _rentalItems.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public RentalItemInfo this[int i] => _rentalItems[i];

        public void Add(RentalItemInfo item)
        {
            _rentalItems.Add(item);
        }

        public bool IsItemPresent(RentalItemInfo item)
        {
            foreach (RentalItemInfo checkItem in _rentalItems)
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
