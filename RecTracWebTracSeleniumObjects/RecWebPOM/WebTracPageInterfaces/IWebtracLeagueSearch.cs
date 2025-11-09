using RecTracWebTracSeleniumObjects.InstanceDataModel;
using System;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebtracLeagueSearch
    {
        void SetBeginDate(DateTime dateToSet);

        LeaguesInfo GetLeaguesFromPage();
    }
}
