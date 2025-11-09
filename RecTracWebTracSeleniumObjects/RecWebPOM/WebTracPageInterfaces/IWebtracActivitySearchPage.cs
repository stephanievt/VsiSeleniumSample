using System;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebtracActivitySearchPage
    {
        DisplayOptions DisplayOption { get; set; }
        void DoSearch();
        void SelectDisplayOption(DisplayOptions option);
        void SelectAge(string age);
        void NextMonthClick();
        void NextYearClick();

        void SetTypeFilter(string typeValue);

        ActivitySectionsInfo GetDayResultsCalendarView(DateTime activitySectionDate);
        ActivitySectionsInfo GetResultsActivitySectionsDetailView();
        string GetCalendarHeader();
        string GetCalendarHeaderMonth();
        string GetCalendaryHeaderYear();

        void SetActivityNumberFilter(string activityCode);

        void SetLocationFilter(string location);
    }
}