using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class TicketInquiryUIActions
    {

        private readonly string navigate = "Ticket Inquiry";

        public void Navigate()
        {
            PageHome.Instance.Navigate(navigate);
        }


    }
}
