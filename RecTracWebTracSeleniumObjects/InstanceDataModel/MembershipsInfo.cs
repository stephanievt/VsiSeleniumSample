using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class MembershipsInfo : IEnumerable<MembershipInfo>
    {
        private readonly List<MembershipInfo> _membershipItems = new List<MembershipInfo>();

        public MembershipInfo this[int i] => _membershipItems[i];

        public IEnumerator<MembershipInfo> GetEnumerator()
        {
            return _membershipItems.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add (MembershipInfo item)
        {
            _membershipItems.Add(item);
        }

        public int Count
        {
            get {
                return _membershipItems.Count;
            }
        }

        public bool ItemExists( MembershipInfo item )
        {
            foreach(MembershipInfo checkItem in _membershipItems)
            {
                if (checkItem.LongDesc == item.LongDesc && checkItem.ShortDesc == item.ShortDesc)
                {
                    return true;
                }
            }
            return false;
        }

        public MembershipInfo GetItem(MembershipInfo item)
        {
            foreach (MembershipInfo checkItem in _membershipItems)
            {
                if (checkItem.LongDesc == item.LongDesc && checkItem.ShortDesc == item.ShortDesc)
                {
                    return checkItem;
                }
            }
            return null;
        }
    }
}
