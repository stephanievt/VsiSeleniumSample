using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class HouseholdMembersInfo: IEnumerable<HouseholdMemberInfo>
    {
        private readonly List<HouseholdMemberInfo> _householdMembers = new List<HouseholdMemberInfo>();

        public HouseholdMemberInfo this[int i] => _householdMembers[i];

        public void Add(HouseholdMemberInfo householdMember)
        {
            _householdMembers.Add(householdMember);
        }

        public int Count
        {
            get
            {
                return _householdMembers.Count;
            }
        }

        public IEnumerator<HouseholdMemberInfo> GetEnumerator()
        {
            return _householdMembers.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
