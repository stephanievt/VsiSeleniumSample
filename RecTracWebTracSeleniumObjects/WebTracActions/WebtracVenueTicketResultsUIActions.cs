using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;

namespace RecTracWebTracSeleniumObjects.WebTracActions
{
    public class WebtracVenueTicketResultsUIActions
    {
        private IWebtracVenueTicketResults webTracVenueTicketResults;

        public WebtracVenueTicketResultsUIActions(Session currentSessoSession)
        {
            if (currentSessoSession.CurrentUI == Session.UI.Modern)
            {
                webTracVenueTicketResults = new WebTracModernVenueTicketResults();
            }
            else
            {
                webTracVenueTicketResults = new WebtracVenueTicketResults();
            }
        }

        public string GetSelectText => webTracVenueTicketResults.GetSelectedValue;
    }
}
