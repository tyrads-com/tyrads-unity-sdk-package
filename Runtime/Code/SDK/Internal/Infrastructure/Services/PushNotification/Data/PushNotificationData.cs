using System;
using System.Collections.Generic;

namespace TyrAds.Internal.Infrastructure.Services.PushNotification.Data
{
    internal class PushNotificationData
    {
        public string Title { get; set; }
        public string Body { get; set; }
        public string ImageUrl { get; set; }
        public Dictionary<string, string> Data { get; set; }
        public string NotificationId { get; set; }
        public DateTime Timestamp { get; set; }

        public PushNotificationData()
        {
            Data = new Dictionary<string, string>();
            Timestamp = DateTime.Now;
        }
    }
}
