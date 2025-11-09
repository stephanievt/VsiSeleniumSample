using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class NotificationsInfo :IEnumerable<NotificationInfo>
    {

        private readonly List<NotificationInfo> _items = new List<NotificationInfo>();


        public void Add(NotificationInfo item)
        {
            _items.Add(item);

        }

        public NotificationInfo this[int i] => _items[i];

        public IEnumerator<NotificationInfo> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count
        {
            get
            {
                return _items.Count;
            }
        }

        public bool ItemExists(NotificationInfo item)
        {
            foreach (NotificationInfo currentItemToCheckInList in _items)
            {
                if (currentItemToCheckInList.Text == item.Text)
                {
                    return true;
                }

            }

            return false;
        }

        public bool ItemExistsStartsWithText(NotificationInfo item)
        {
            foreach (NotificationInfo currentItemToCheckInList in _items)
            {
                if (currentItemToCheckInList.Text.StartsWith(item.Text))
                {
                    return true;
                }

            }

            return false;
        }
        
    }
}
