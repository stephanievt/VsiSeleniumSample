using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class Visits : IEnumerable<Visit>
    {

        private readonly List<Visit> _visits = new List<Visit>();

        public IEnumerator<Visit> GetEnumerator()
        {
            return _visits.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count
        {
            get
            {
                return _visits.Count;
            }
        }

        public void Add(Visit visit)
        {
            _visits.Add(visit);
        }

        public bool VisitPresent(Visit target)
        {
            foreach (Visit visit in _visits)
            {
                if (visit.Equals(target))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
