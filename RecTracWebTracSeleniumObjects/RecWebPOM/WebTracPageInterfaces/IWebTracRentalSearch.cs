using System;
using RecTracWebTracSeleniumObjects.InstanceDataModel;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebTracRentalSearch
    {
        bool Displayed { get; }
        RentalItemsInfo GetRentalItemsDetailView();

        void SetBeginDate(DateTime value);
    }
}