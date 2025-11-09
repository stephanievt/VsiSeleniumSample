using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;

namespace RecTracWebTracSeleniumObjects.WebTracActions
{
    /// <summary>This class contains a method to perform an Activity Search. Those properties that are filled drive the search
    /// entries on the Activity Search page.</summary>
    public class WebtracSearchActions
    {
        private IWebTracPageCommon webTracPageCommon;
        private IWebtracSearchShared webTracSearchShared;
        private IWebTracTeeTimeSearchPage teeSearchPage;
        private Session currentSession;

        public WebtracSearchActions(Session currentSession)
        {
            this.currentSession = currentSession;
            if (currentSession.CurrentUI == Session.UI.Modern)
            {
                webTracPageCommon = new WebTracModernPageCommon();
                webTracSearchShared = new WebTracModernSearchShared();
                teeSearchPage = new WebTracTeeTimeSearchPageModern();
            }
            else
            {
                webTracPageCommon = new WebTracPageCommon();
                webTracSearchShared = new WebtracSearchShared();
                teeSearchPage = new WebTracTeeTimeSearchPage();
            }

        }

        public void LoadLeagueSearch()
        {
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.LeagueSearchMenuClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void LoadTrainerSearch()
        {
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.PersonalTrainerSearchMenuClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void LoadLockerSearch()
        {
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.LockerSearchMenuClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void LoadTeeTimeSearch()
        {
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.TeeTimeSearchMenuClick();
            // an intermittent problem where results are not displayed right away.
            // this is a bug that no one wants to look at. Unreproducable.
            if (currentSession.CurrentUI == Session.UI.Modern)
            {
                teeSearchPage.SetDisplayOption(DisplayOptions.Listing);
                teeSearchPage.SetDisplayOption(DisplayOptions.Detail);
            }
            

            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }

        
        public void LoadActivitySearch()
        {
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.ActivitySearchMenuClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public void LoadTripSearch()
        {
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.TripSearchMenuClick();

        }

        public void LoadTicketSearch()
        {
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.TicketSearchMenuClick();

        }
        public void LoadVenueTicketSearch()
        {
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.VenueTicketSearchMenuClick();
            webTracSearchShared.SearchClick();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
        }

        public void LoadCourtSearch()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.CourtSearchMenuClick();
            DoSearch();

        }
        public void LoadFacilitySearch()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.FacilitySearchMenuClick();
            DoSearch();
        }

        public void LoadRentalItemSearch()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.RentalItemSearchMenuClick();
        }

        public void LoadInventorySearch()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            webTracPageCommon.SearchTabClick();
            webTracPageCommon.InventorySearchMenuClick();
        }
		
        public void LoadMembershipSearch()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            webTracPageCommon.SearchTabClick();

            webTracPageCommon.MembershipSearchMenuClick();
        }

        public void DoSearch()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            webTracSearchShared.SearchClick();
        }

    }
}
