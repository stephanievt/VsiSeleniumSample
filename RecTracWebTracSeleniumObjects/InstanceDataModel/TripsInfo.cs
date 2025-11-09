using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class TripsInfo
    {
        private readonly List<TripInfo> trips = new List<TripInfo>();

        public void Add(TripInfo tripInfo)
        {
            trips.Add(tripInfo);
        }

        public TripInfo this[int i] => trips[i];

        public bool IsTripPresent(TripInfo target)
        {
            foreach (TripInfo trip in this.trips)
            {
                if (trip.Equals(target))
                {
                    return true;
                }
            }

            return false;
        }

        public int Count
        {
            get
            {
                return trips.Count;
            }
        }

    }
}
