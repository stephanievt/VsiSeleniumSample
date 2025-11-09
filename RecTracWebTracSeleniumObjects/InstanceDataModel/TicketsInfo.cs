using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class TicketsInfo :IEnumerable<TicketInfo>
    {
        private readonly List<TicketInfo> _tickets = new List<TicketInfo>();

        public void Add(TicketInfo ticket)
        {
            _tickets.Add(ticket);
        }

        public TicketInfo this[int i] => _tickets[i];

        public IEnumerator<TicketInfo> GetEnumerator()
        {
            return _tickets.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
