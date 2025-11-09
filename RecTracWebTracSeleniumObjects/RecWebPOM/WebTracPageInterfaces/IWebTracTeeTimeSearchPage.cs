using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebTracTeeTimeSearchPage
    {
        TeeTimesInfo GetTeeTimesOnDetailPage();

        void SetDisplayOption(DisplayOptions displayOptions);
    }
}