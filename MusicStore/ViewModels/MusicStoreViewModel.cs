using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using Asv.Avalonia;
using MusicStore.Messages;
using MusicStore.Models;
using R3;

namespace MusicStore.ViewModels;

[ExportViewFor(typeof(MusicStoreViewModel))]
public class MusicStoreViewModel : ViewModelBase
{
    private CancellationTokenSource? _cancellationTokenSource;
    private readonly ReactiveProperty<string?> _searchText;
    private readonly ReactiveProperty<bool> _isBusy;
    private readonly ReactiveProperty<AlbumViewModel?> _selectedAlbum;
    private ObservableCollection<AlbumViewModel> _searchResults;
    private AlbumViewModel? _selectedAlbumItem;

    public ReactiveProperty<string?> SearchText => _searchText;

    public ReadOnlyReactiveProperty<bool> IsBusy => _isBusy;

    public ReactiveProperty<AlbumViewModel?> SelectedAlbum => _selectedAlbum;

    public ObservableCollection<AlbumViewModel> SearchResults
    {
        get => _searchResults;
        set => SetProperty(ref _searchResults, value);
    }

    public AlbumViewModel? SelectedAlbumItem
    {
        get => _selectedAlbumItem;
        set
        {
            if (SetProperty(ref _selectedAlbumItem, value))
            {
                _selectedAlbum.OnNext(value);
            }
        }
    }

    public MusicStoreViewModel()
    {
        _searchText = new ReactiveProperty<string?>(null);
        _isBusy = new ReactiveProperty<bool>(false);
        _selectedAlbum = new ReactiveProperty<AlbumViewModel?>(null);
        _searchResults = new();

        _searchText
            .Skip(1)
            .DistinctUntilChanged()
            .Subscribe(OnSearchTextChangedSync)
            .AddTo(Disposable);
    }

    public void UpdateSearchText(string? text)
    {
        _searchText.OnNext(text);
    }

    public void BuyMusic()
    {
        if (_selectedAlbum.CurrentValue != null)
        {
            try
            {
                var albumExists = MessageBus.SendRequest<CheckAlbumAlreadyExistsMessage, bool>(
                    new CheckAlbumAlreadyExistsMessage(_selectedAlbum.CurrentValue.AlbumModel));

                if (albumExists)
                {
                    MessageBus.Send(new NotificationMessage("This album was already added"));
                }
                else
                {
                    MessageBus.Send(new MusicStoreClosedMessage { SelectedAlbum = _selectedAlbum.CurrentValue.AlbumModel });
                }
            }
            catch
            {
                // swallow exceptions
            }
        }
    }

    public void OnSearchTextChangedSync(string? term)
    {
        _ = OnSearchTextChanged(term);
    }

    private async Task OnSearchTextChanged(string? term)
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource = new CancellationTokenSource();
        var token = _cancellationTokenSource.Token;

        _isBusy.OnNext(true);
        SearchResults.Clear();

        try
        {
            var albums = await Album.SearchAsync(term);

            if (token.IsCancellationRequested)
                return;

            foreach (var album in albums)
            {
                if (token.IsCancellationRequested)
                    break;

                var vm = new AlbumViewModel(album);
                SearchResults.Add(vm);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when search is cancelled
        }
        catch
        {
            // ignore search errors
        }
        finally
        {
            _isBusy.OnNext(false);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cancellationTokenSource?.Dispose();
            foreach (var item in SearchResults)
            {
                item?.Dispose();
            }
            SearchResults.Clear();
        }
        base.Dispose(disposing);
    }
}
