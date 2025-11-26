using System;

using Avalonia.Controls;
using Avalonia.Controls.Notifications;

namespace MusicStore.Notification
{
    public static class NotificationService
    {
        private static INotificationManager? _manager;

        public static void Initialize(Window window)
        {
            _manager = new WindowNotificationManager(window)
            {
                Position = NotificationPosition.TopRight,
                MaxItems = 3
            };
        }

        public static void Show(string message, NotificationType type = NotificationType.Information, TimeSpan? duration = null)
        {
            if (_manager == null) return;
            TimeSpan d = duration ?? TimeSpan.FromSeconds(3);
            _manager.Show(new Avalonia.Controls.Notifications.Notification("MusicStore", message, type, d));
        }
    }
}
