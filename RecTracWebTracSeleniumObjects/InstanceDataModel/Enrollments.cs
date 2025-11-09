using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class Enrollments :IEnumerable<Enrollment>
    {

        private readonly List<Enrollment> _enrollments = new List<Enrollment>();

        public IEnumerator<Enrollment> GetEnumerator()
        {
            return _enrollments.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count
        {
            get { return _enrollments.Count; }
        }

        public void Add(Enrollment enrollment)
        {
            _enrollments.Add(enrollment);
        }

        public bool EnrollmentPresent(Enrollment target)
        {
            foreach (Enrollment enrollment in _enrollments)
            {
                if (enrollment.Equals(target))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
