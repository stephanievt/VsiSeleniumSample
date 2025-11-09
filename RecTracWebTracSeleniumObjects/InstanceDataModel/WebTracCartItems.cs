using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{

    public class CartItem
    {
        public string Description { get; set; }
        public string Name { get; set; }

        public string TotalFees { get; set; }
    }


    public class CartItems : IEnumerable<CartItem>
    {
        private readonly List<CartItem> _items = new List<CartItem>();


        public CartItem this[int i] => _items[i];

        public void Add(CartItem item)
        {
            _items.Add(item);
        }

        public IEnumerator<CartItem> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
