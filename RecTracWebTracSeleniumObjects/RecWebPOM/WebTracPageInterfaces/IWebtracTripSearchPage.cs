using System;
using RecTracWebTracSeleniumObjects.InstanceDataModel;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebtracTripSearchPage
    {
        TripsInfo GetResultsTripDetailView();

        void SetDepartureBeginDate(DateTime dateToSet);

        void SetDepartureEndDate(DateTime dateToSet);
    }
}