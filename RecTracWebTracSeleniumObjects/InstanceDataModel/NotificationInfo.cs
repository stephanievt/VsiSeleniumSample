using System;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class NotificationInfo
    {

        public enum Types
        {
            HistoryPurge,
            QuickFixProcessor,
            Other
        }

        public string  Text { get; set; }
        public DateTime  RunDateTime { get; set; }

        public Types Type { get; set; } = Types.HistoryPurge;

        public int Count { get; set; }

    }
}
