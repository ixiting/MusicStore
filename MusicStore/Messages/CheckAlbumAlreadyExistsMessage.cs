using MusicStore.Models;

namespace MusicStore.Messages;

public class CheckAlbumAlreadyExistsMessage(Album album) {
    public Album Album { get; } = album;
}