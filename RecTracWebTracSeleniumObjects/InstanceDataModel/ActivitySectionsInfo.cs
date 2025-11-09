using System;
using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class ActivitySectionsInfo :IEnumerable<ActivitySectionInfo>
    {
        private readonly List<ActivitySectionInfo> activitySections = new List<ActivitySectionInfo>();

        public void AddActivitySectionInfo(ActivitySectionInfo activitySectionInfo)
        {
            ActivitySections.Add(activitySectionInfo);
        }

        public ActivitySectionInfo this[int i] => activitySections[i];

        public int Count
        {
            get
            {
                return activitySections.Count;
            }
        }

        // ReSharper disable once ConvertToAutoProperty
        public List<ActivitySectionInfo> ActivitySections => activitySections;

        public ActivitySectionInfo GetSectionBySectionCode(string sectionCode)
        {
            foreach (var section in activitySections)
            {
                if (section.SectionCode == sectionCode)
                {
                    return section;
                }
            }
            throw new ApplicationException("No section with that code is found.");
        }

        public bool IsSectionPresentWithShortCheck(ActivitySectionInfo section)
        {
            foreach (var thisSection in ActivitySections)
            {
                if (thisSection.EqualsWithListViewAvailabilityCheck(section))
                {
                    return true;
                }

            }
            return false;
        }

        public bool IsSectionPresentWithListViewAvailabilityCheck(ActivitySectionInfo section)
        {
            // loop through details to ensure presence of the 
            foreach (var thisSection in ActivitySections)
            {
                if (thisSection.EqualsAvailabilityListViewCheck(section))
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsSectionPresentWithCalendarViewAvailabilityCheck(ActivitySectionInfo section)
        {
            // loop through details to ensure presence of the 
            foreach (var thisSection in ActivitySections)
            {
                if (thisSection.EqualsAvailabilityCalendarViewCheck(section))
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsSectionPresentNoAvailabilityCheck(ActivitySectionInfo section)
        {
            // loop through details to ensure presence of the 
            foreach (var thisSection in ActivitySections)
            {
                if (thisSection.EqualsNoAvailabilityCheck(section)) 
                {
                    return true;
                }
            }

            return false;

        }

        public IEnumerator<ActivitySectionInfo> GetEnumerator()
        {
            return activitySections.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }


        /// <summary>
        /// This is an ORDERED comparison of 2 ActivitySectionsInfo collections for
        /// a number of properties which are often found on the household -> section inquiry page.
        /// </summary>
        /// <param name="actualSections"></param>
        /// <returns></returns>
        public bool MatchExpectedToSectionInquiry(ActivitySectionsInfo actualSections)
        {
            int sectionsCount;
            
            if (this.Count != actualSections.Count)
            {
                return false;
            }

            sectionsCount = actualSections.Count;

            for (int i = 0; i < sectionsCount; i++)
            {
                if (this[i].ActivityInfo.ActivityCode != actualSections[i].ActivityInfo.ActivityCode ||
                    this[i].SectionCode != actualSections[i].SectionCode ||
                    this[i].BeginDate != actualSections[i].BeginDate ||
                    this[i].EndDate != actualSections[i].EndDate ||
                    this[i].Status != actualSections[i].Status ||
                    this[i].TotalAmount != actualSections[i].TotalAmount ||
                    this[i].TotalPaid != actualSections[i].TotalPaid ||
                    this[i].TotalDue != actualSections[i].TotalDue)
                {
                    return false;
                }
            }

            return true;

        }

        public bool Equals(ActivitySectionsInfo other)
        {
            ActivitySections.Sort();
            activitySections.Sort();

            for (int i = 0; i < other.Count; i++)
            {
                if (!this[i].ActivityInfo.Equals(other[i].ActivityInfo)) return false;
                if (this[i].SectionCode != other[i].SectionCode) return false;
                if (this[i].BeginDate != other[i].BeginDate) return false;
                if (this[i].EndDate != other[i].EndDate) return false;
                if (this[i].Status != other[i].Status) return false;
                if (this[i].TotalAmount != other[i].TotalAmount) return false;
                if (this[i].TotalPaid != other[i].TotalPaid) return false;
                if (this[i].TotalDue != other[i].TotalDue) return false;
            }

            return true;
        }

    }
}
