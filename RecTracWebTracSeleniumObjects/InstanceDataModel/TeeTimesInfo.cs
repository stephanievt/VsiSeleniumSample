using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class TeeTimesInfo : IEnumerable<TeeTimeInfo>
    {

        private readonly List<TeeTimeInfo> _teeTimes = new List<TeeTimeInfo>();

        public void Add(TeeTimeInfo teeTime)
        {
            _teeTimes.Add(teeTime);
        }

        public TeeTimeInfo this[int i] => _teeTimes[i];

        public IEnumerator<TeeTimeInfo> GetEnumerator()
        {
            return _teeTimes.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count => _teeTimes.Count;
    }
}
