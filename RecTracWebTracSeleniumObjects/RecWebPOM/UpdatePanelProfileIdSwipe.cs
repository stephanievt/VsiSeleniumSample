using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelProfileIdSwipe : UpdatePanelsCommonButtons
    {
        
        public void SelectSwipeOption(string swipeOptionValue)
        {
            string SelectTagName = "saprofiledetails_swipeoption1";
            if (BrowserWindow.GetInstance().Browser == Browsers.Firefox)
            {
                Thread.Sleep(GenericConstantHelper.LongTimeout);
            }
            SelectAggregate select = new SelectAggregate(SelectTagName);
            select.SelectItem(swipeOptionValue);
        }
    }
}
