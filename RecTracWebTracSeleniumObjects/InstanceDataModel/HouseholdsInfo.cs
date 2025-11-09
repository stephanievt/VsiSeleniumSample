using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class HouseholdsInfo : IEnumerable<HouseholdInfo>
    {
        private readonly List<HouseholdInfo> _households = new List<HouseholdInfo>();

        public HouseholdInfo this[int i] => _households[i];

        public void Add(HouseholdInfo item)
        {
            _households.Add(item);
        }

        public IEnumerator<HouseholdInfo> GetEnumerator()
        {
            return _households.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count()
        {
            return _households.Count;
        }

        public bool HouseholdExists(HouseholdInfo item)
        {
            foreach (HouseholdInfo checkItem in _households)
            {
                if (checkItem.PrimaryFirstName == item.PrimaryFirstName && checkItem.PrimaryLastName == item.PrimaryLastName)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
