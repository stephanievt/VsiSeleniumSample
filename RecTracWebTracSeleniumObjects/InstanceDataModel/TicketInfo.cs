using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class TicketInfo
    {
        public string Code { get; set; }

        public string ShortDescription { get; set; }

        public string LongDescription { get; set; }
        
        public string EventDate { get; set; }

        public string EventStartTime { get; set; }

        public string  EventEndTime { get; set; }

        public Element AddToCart { get; set; }

        public string TotalAmount { get; set; }

        public string TotalPaid { get; set; }

        public bool Equals(TicketInfo ticketToCheck)
        {
            // I am doing each of these in a variable to make debugging easier.
            bool codeMatch = ticketToCheck.Code == this.Code;
            bool dateMatch = ticketToCheck.EventDate == this.EventDate;
            bool totalAmountMatch = ticketToCheck.TotalAmount == this.TotalAmount;
            bool totalPaidMatch = ticketToCheck.TotalPaid == this.TotalPaid;

            if (codeMatch && dateMatch && totalAmountMatch && totalPaidMatch)
            {
                return true;
            }

            return false;
        }
        
    }
}
