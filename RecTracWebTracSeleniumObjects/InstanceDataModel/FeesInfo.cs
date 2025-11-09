using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class FeesInfo :IEnumerable<FeeInfo>
    {
        private readonly List<FeeInfo> _fees = new List<FeeInfo>();

        public void Add(FeeInfo fee)
        {
            _fees.Add(fee);
        }

        public IEnumerator<FeeInfo> GetEnumerator()
        {
            return _fees.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count => _fees.Count;

        public bool FeePresent(FeeInfo fee)
        {
            foreach (var givenFee in _fees)
            {
                if (givenFee.Equals(fee))
                {
                    return true;
                }
            }

            return false;
        }


        public FeeInfo this[int i] => _fees[i];

        public void Sort()
        {
            _fees.Sort();
        }

        public bool Equals(FeesInfo other)
        {
            if (this.Count != other.Count)
            {
                return false;
            }

            this.Sort();
            other.Sort();

            for (int i = 0; i < other.Count; i++)
            {
                if (this[i].Description != other[i].Description) return false;
                if (this[i].Status != other[i].Status) return false;
                if (this[i].FeeAmount != other[i].FeeAmount) return false;
                if (this[i].FeePaid != other[i].FeePaid) return false;
            }

            return true;
        }
    }
}
