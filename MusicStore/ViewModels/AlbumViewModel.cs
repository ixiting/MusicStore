using System;
using System.Composition;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using MusicStore.Models;
using R3;

namespace MusicStore.ViewModels;

[Export(typeof(AlbumViewModel))]
public class AlbumViewModel : ViewModelBase, IEquatable<AlbumViewModel>
{
    private readonly Album _album;
    private readonly ReactiveProperty<Bitmap?> _cover;
    private Bitmap? _coverImage;
    private string _artist;
    private string _title;

    public AlbumViewModel(Album album)
    {
        _album = album;
        _artist = album.Artist;
        _title = album.Title;
        _cover = new ReactiveProperty<Bitmap?>(null);
        
        _ = LoadCoverAsyncInternal();
    }

    public string Artist
    {
        get => _artist;
        set => SetProperty(ref _artist, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public Album AlbumModel => _album;

    public ReadOnlyReactiveProperty<Bitmap?> Cover => _cover;

    public Bitmap? CoverImage
    {
        get => _coverImage;
        private set
        {
            if (!Equals(_coverImage, value))
            {
                _coverImage = value;
                OnPropertyChanged(nameof(CoverImage));
            }
        }
    }

    private async Task LoadCoverAsyncInternal()
    {
        try
        {
            await using (var imageStream = await _album.LoadCoverBitmapAsync())
            {
                var bitmap = await Task.Run(() => Bitmap.DecodeToWidth(imageStream, 400));
                _cover.OnNext(bitmap);
                CoverImage = bitmap;
            }
        }
        catch
        {
            _cover.OnNext(null);
            CoverImage = null;
        }
    }

    public async Task SaveToDiskAsync()
    {
        await _album.SaveAsync();

        var cover = CoverImage ?? _cover.CurrentValue;
        if (cover is Bitmap coverBmp)
        {
            await Task.Run(() =>
            {
                using (var fs = _album.SaveCoverBitmapStream())
                {
                    coverBmp.Save(fs);
                }
            });
        }
    }

    public bool Equals(AlbumViewModel? other)
    {
        if (other is null) return false;
        return ReferenceEquals(this, other) || _album.Equals(other._album);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && Equals((AlbumViewModel)obj);
    }

    public override int GetHashCode()
    {
        return _album.GetHashCode();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cover?.Dispose();
        }
        base.Dispose(disposing);
    }
}
