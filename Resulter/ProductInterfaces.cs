using System.Collections;
using System.Collections.Generic;

namespace Resulter
{
    public class ProductInterfaces : IEnumerable<ProductInterface>
    {
        // list for the consumed interfaces
        private readonly List<ProductInterface> _interfaces = new List<ProductInterface>();
        // list against which to compare for ALL interfaces as with find a name given an id
        private readonly List<ProductInterface> _allInterfacesForReference = new List<ProductInterface>();

        public ProductInterfaces()
        {
            PopulateInterfaces();
        }

        public void Add(ProductInterface productInterface)
        {
            _interfaces.Add(productInterface);
        }

        public ProductInterface this[int i] => _interfaces[i];

        public int Count
        {
            get
            {
                return _interfaces.Count;
            }
        }

        public string GetProductInterfaceNameFromId(int id)
        {
            foreach (ProductInterface productInterface in _allInterfacesForReference)
            {
                if (productInterface.Id == id)
                {
                    return productInterface.Name;
                }
            }

            return null;
        }


        private void PopulateInterfaces()
        {
            // I am not going to bother getting these from TestRail... custiomizations are not obvious
            ProductInterface currentInterface = new ProductInterface();
            currentInterface.Id = 1;
            currentInterface.Name = "RecTrac";
            _allInterfacesForReference.Add(currentInterface);

            currentInterface = new ProductInterface();
            currentInterface.Id = 2;
            currentInterface.Name = "WebTrac";
            _allInterfacesForReference.Add(currentInterface);

            currentInterface = new ProductInterface();
            currentInterface.Id = 3;
            currentInterface.Name = "Mobile RecTrac";
            _allInterfacesForReference.Add(currentInterface);


            currentInterface = new ProductInterface();
            currentInterface.Id = 4;
            currentInterface.Name = "VIC";
            _allInterfacesForReference.Add(currentInterface);

            currentInterface = new ProductInterface();
            currentInterface.Id = 5;
            currentInterface.Name = "API";
            _allInterfacesForReference.Add(currentInterface);


            currentInterface = new ProductInterface();
            currentInterface.Id = 6;
            currentInterface.Name = "Other";
            _allInterfacesForReference.Add(currentInterface);


            currentInterface = new ProductInterface();
            currentInterface.Id = 7;
            currentInterface.Name = "Not Applicable";
            _allInterfacesForReference.Add(currentInterface);
        }


        public IEnumerator<ProductInterface> GetEnumerator()
        {
            return _interfaces.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
