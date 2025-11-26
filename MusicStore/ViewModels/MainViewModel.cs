using System;
using System.Collections.ObjectModel;
using System.Linq;
using Asv.Avalonia;
using MusicStore.Messages;
using MusicStore.Models;

namespace MusicStore.ViewModels;

[ExportViewFor(typeof(MainViewModel))]
public class MainViewModel : ViewModelBase
{
    private static MainViewModel? _instance;
    public static MainViewModel Instance => _instance ??= new MainViewModel();

    private ObservableCollection<AlbumViewModel> _albums;
    private bool _hasAlbums;

    public ObservableCollection<AlbumViewModel> Albums
    {
        get => _albums;
        set => SetProperty(ref _albums, value);
    }

    public bool HasAlbums
    {
        get => _hasAlbums;
        set => SetProperty(ref _hasAlbums, value);
    }

    public MainViewModel()
    {
        _albums = new();
        
        Albums.CollectionChanged += (s, e) => HasAlbums = Albums.Count > 0;
            
        MessageBus.RegisterRequestHandler<CheckAlbumAlreadyExistsMessage, bool>(req =>
        {
            if (req?.Album == null) return false;
            return Albums.Any(a =>
                string.Equals(a.AlbumModel.Title, req.Album.Title, StringComparison.OrdinalIgnoreCase)
                && string.Equals(a.AlbumModel.Artist, req.Album.Artist, StringComparison.OrdinalIgnoreCase));
        });

        MessageBus.Subscribe<MusicStoreClosedMessage>(msg =>
        {
            if (msg?.SelectedAlbum != null)
            {
                var albumVm = new AlbumViewModel(msg.SelectedAlbum);
                Albums.Add(albumVm);
                _ = albumVm.SaveToDiskAsync();
            }
        });

        _ = LoadAlbumsAsync();
    }

    private async System.Threading.Tasks.Task LoadAlbumsAsync()
    {
        try
        {
            var albums = (await Album.LoadCachedAsync())
                .Select(x => new AlbumViewModel(x))
                .ToList();

            foreach (var album in albums)
            {
                Albums.Add(album);
            }
        }
        catch
        {
            // ignore loading errors
        }
    }
}
