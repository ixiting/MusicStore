using System;
using Avalonia.Controls;
using MusicStore.Messages;
using Avalonia.Controls.Notifications;

namespace MusicStore.Views;

public partial class MusicStoreWindow : Window
{
    public MusicStoreWindow()
    {
        InitializeComponent();

        DataContext = new ViewModels.MusicStoreViewModel();

        MessageBus.Subscribe<MusicStoreClosedMessage>(m =>
        {
            Close(m.SelectedAlbum);
        });

        MessageBus.Subscribe<NotificationMessage>(m =>
        {
            NotificationManager.CloseAll();
            NotificationManager.Show(m.Message, NotificationType.Warning, TimeSpan.FromSeconds(3));
        });
    }
}