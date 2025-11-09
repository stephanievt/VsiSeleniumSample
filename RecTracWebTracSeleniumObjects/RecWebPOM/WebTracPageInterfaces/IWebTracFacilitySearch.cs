using System;
using RecTracWebTracSeleniumObjects.InstanceDataModel;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebTracFacilitySearch
    {
        FacilitiesInfo GetFacilitiesFromList();

        void SetSearchDate(DateTime dateToSet);

        void SelectFacility(string facility);
    }
}