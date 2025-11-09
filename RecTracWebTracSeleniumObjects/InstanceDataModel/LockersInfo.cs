using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class LockersInfo : IEnumerable<LockerInfo>
    {

        private readonly List<LockerInfo> _lockers = new List<LockerInfo>();


        public void Add(LockerInfo locker)
        {
            _lockers.Add(locker);
        }

        public int Count => _lockers.Count;

        public LockerInfo this[int i] => _lockers[i];

        public IEnumerator<LockerInfo> GetEnumerator()
        {
            return _lockers.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public bool Exists(LockerInfo locker)
        {
            foreach (LockerInfo currentLockerToCheck in _lockers)
            {
                if (locker.Equals(currentLockerToCheck))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
