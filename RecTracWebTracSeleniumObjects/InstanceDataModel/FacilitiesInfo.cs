using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class FacilitiesInfo : IEnumerable<FacilityInfo>
    {
        private readonly List<FacilityInfo> _facilities = new List<FacilityInfo>();

        public FacilityInfo this[int i] => _facilities[i];

        public void Add(FacilityInfo fac)
        {
            _facilities.Add(fac);
        }

        public IEnumerator<FacilityInfo> GetEnumerator()
        {
            return _facilities.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count()
        {
            return _facilities.Count;
        }

        public bool FacilityExists(FacilityInfo facility)
        {
            foreach (var currentFacility in _facilities)
            {
                if (currentFacility.Equals(facility))
                {
                    return true;
                }
            }

            return false;
        }

        public bool FacilityExistsByShortDesc(FacilityInfo facility)
        {
            foreach (var currentFacility in _facilities)
            {
                if (currentFacility.Description == facility.Description) // facility code is not readily available on WebTrac
                {
                    return true;
                }
            }

            return false;
        }
    }
}
