using System;
using System.Collections;
using System.Collections.Generic;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class RecTracCartItem
    {
        private string totalDue;
        private string totalAmount;
        private string previousPaid;

        public string Description { get; set; }

        public string  FirstName { get; set; }

        public DateTime BeginDate { get; set; }

        public string TotalAmount {
            get
            {
                return totalAmount;
            }
            set
            {
                totalAmount = value;
                string stringToConvert = value.Replace('$', ' ');
                TotalAmountNum = Convert.ToDouble(stringToConvert);

            }
        }

        public double TotalAmountNum { get; private set; }

        public string PreviousPaid
        {
            get
            {
                return previousPaid;
            }
            set
            {
                previousPaid = value;
                string stringToConvert = value.Replace('$', ' ');
                PreviousPaidNum = Convert.ToDouble(stringToConvert);
            }
        }

        public double PreviousPaidNum { get; private set; }

        public string TotalDue
        {
            get { return totalDue; }
            set
            {
                totalDue = value;
                string stringToConvert = value.Replace('$', ' ');
                // when setting total due, figger TotalDueNum
                TotalDueNum = Convert.ToDouble(stringToConvert);
            }
        }

        public double TotalDueNum { get; private set; }

        public Element ClickableSelect { get; set; }
    }

    public class RecTracCartItems :IEnumerable<RecTracCartItem>
    {
        private readonly List<RecTracCartItem> _items = new List<RecTracCartItem>();

        public void Add(RecTracCartItem item)
        {
            _items.Add(item);
        }
        public RecTracCartItem this[int i] => _items[i];

        public IEnumerator<RecTracCartItem> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count
        {
            get
            {
                return _items.Count;
            }
        }

        public bool Equals(RecTracCartItems compareTo)
        {
            if (compareTo.Count != this.Count)
            {
                return false;
            }

            // this is an ORDERED equality.
            for (int i = 0; i < this.Count - 1; i++)
            {
                if (this[i].FirstName != compareTo[i].FirstName)
                {
                    return false;
                }

                if (this[i].TotalAmountNum != compareTo[i].TotalAmountNum)
                {
                    return false;
                }

                if (this[i].TotalDueNum != compareTo[i].TotalDueNum)
                {
                    return false;

                }
                
            }

            return true;
        }
    }


}
