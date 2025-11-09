using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class GLDistributionRecords :IEnumerable<GLDistributionRecord>
    {

        private readonly List<GLDistributionRecord> _records = new List<GLDistributionRecord>();

        public void Add(GLDistributionRecord record)
        {
            _records.Add(record);
        }

        public int Count => _records.Count;

        public GLDistributionRecord this[int i] => _records[i];


        public IEnumerator<GLDistributionRecord> GetEnumerator()
        {
            return _records.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Sort()
        {
            _records.Sort();
        }

        public override string ToString()
        {
            string wip = "";
            foreach (var record in _records)
            {
                wip = wip + " " + record.ToString() + "\r\n";

            }

            return wip;
        }

        public bool Equals(GLDistributionRecords other)
        {
            if (this.Count != other.Count) return false;
            this.Sort();
            other.Sort();

            for (int i = 0; i < other.Count; i++)
            {
                if (this[i].GlCode != other[i].GlCode) return false;
                if (this[i].DebitCredit != other[i].DebitCredit) return false;
                if (this[i].Amount != other[i].Amount) return false;
                if (!this[i].PayCode.Equals(other[i].PayCode)) return false;
            }

            return true;
        }
    }
}
