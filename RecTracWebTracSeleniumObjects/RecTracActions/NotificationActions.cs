using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class NotificationActions
    {
        public void ClearAllNotifications()
        {
            PageHome.Instance.ClickNotificationIcon();
            NotificationPanel panel = new NotificationPanel();
            panel.ClearAllNotificationsClick();
            PageHome.Instance.ClickNotificationIcon(); // collapse panel
        }

        
    }
}
