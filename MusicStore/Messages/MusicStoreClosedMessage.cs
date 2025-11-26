using MusicStore.Models;

namespace MusicStore.Messages;

public class MusicStoreClosedMessage
{
    public Album? SelectedAlbum { get; set; }
}