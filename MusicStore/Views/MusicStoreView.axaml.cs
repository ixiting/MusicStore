using System;

using Avalonia.Controls;
using Avalonia.Threading;
using MusicStore.ViewModels;

namespace MusicStore.Views;

public partial class MusicStoreView : UserControl
{
    private DispatcherTimer? _searchDebounceTimer;

    public MusicStoreView()
    {
        InitializeComponent();
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (DataContext is not MusicStoreViewModel vm)
            return;

        var textBox = sender as TextBox;
        if (textBox == null)
            return;

        _searchDebounceTimer?.Stop();

        _searchDebounceTimer = new DispatcherTimer();
        _searchDebounceTimer.Interval = TimeSpan.FromMilliseconds(400);
        _searchDebounceTimer.Tick += (s, args) =>
        {
            _searchDebounceTimer?.Stop();
            vm.OnSearchTextChangedSync(textBox.Text);
        };
        _searchDebounceTimer.Start();
    }

    private void BuyButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is MusicStoreViewModel vm)
        {
            var selectedAlbumVm = vm.SelectedAlbum.CurrentValue;
            if (selectedAlbumVm != null)
            {
                try { vm.BuyMusic(); } catch {
                    // ignored
                }
            }
        }
    }
}