using System.Collections.Generic;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebtracVenueTicketResults
    {
        string GetSelectedValue { get; }
        void ClickItem(WebtracVenueTicketResults.Seat seat);

        bool NoSearchResultsDisplayed();

        WebtracVenueTicketResults.Seat GetMatchingSeatFromPage(WebtracVenueTicketResults.Seat seatToFind);
        IList<WebtracVenueTicketResults.Seat> GetSeatsFromSelectedResults();
    }
}