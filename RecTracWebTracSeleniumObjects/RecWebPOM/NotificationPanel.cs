using System;
using System.Text.RegularExpressions;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class NotificationPanel
    {
        public void ClearAllNotificationsClick()
        {
            // is there a pop out panel abstraction here?
            By byContainer = By.XPath("//div[@id='ng-sidebar-popout']");
            By byClearAll = By.XPath(".//button[@title='Clear all notifications']");
            Element eleContainer = new Element(byContainer);
            Element eleClearAll = new Element(eleContainer, byClearAll);
            eleClearAll.Click();
        }


        public NotificationsInfo NotificationsOnPanel
        {
            get
            {
                NotificationsInfo notifications = new NotificationsInfo();
                By byContainerDiv = By.XPath("//ul[@class='notifications-list']/li");
                By byTextForDateInfo = By.TagName("h3");
                By byForText = By.TagName("p");
                Elements allNotificationElements = new Elements(byContainerDiv);
                foreach (Element notificationElement in allNotificationElements)
                {
                    NotificationInfo currentNotification = new NotificationInfo();
                    Element eleDateTime = new Element(notificationElement, byTextForDateInfo);
                    eleDateTime.Highlight();
                    string stringToParse = eleDateTime.Text;
                    if (stringToParse.Contains("@")) // skip things like hardware error which are not going to be relevant to tests
                    {
                        stringToParse = stringToParse.Replace("Finished ", " ");
                        stringToParse = stringToParse.Trim();
                        stringToParse = stringToParse.Replace("@", String.Empty);

                        DateTime dtNotification = DateTime.Parse(stringToParse);
                        currentNotification.RunDateTime = dtNotification;
                        Element eleText = new Element(notificationElement, byForText);
                        currentNotification.Text = eleText.Text;
                        notifications.Add(currentNotification);
                        if (currentNotification.Text.Contains("History Purge Complete"))
                        {
                            currentNotification.Type = NotificationInfo.Types.HistoryPurge;
                            string  resultString = Regex.Match(currentNotification.Text, @"\d+").Value;
                            currentNotification.Count = Convert.ToInt32(resultString);
                        }

                        if (currentNotification.Text.Contains("QuickFixProcessor: Process is Complete."))
                        {
                            currentNotification.Type = NotificationInfo.Types.QuickFixProcessor;

                        }
                    }
                }

                return notifications;
            }
        }

        
    }
}
