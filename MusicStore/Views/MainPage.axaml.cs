using Avalonia.Controls;
using MusicStore.Messages;
using MusicStore.ViewModels;

namespace MusicStore.Views;

public partial class MainPage : UserControl
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnAddAlbumClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MessageBus.Send(new NavigateToPageMessage { PageType = typeof(MusicStoreViewModel) });
    }
}
