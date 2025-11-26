using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

using iTunesSearch.Library;
using iTunesSearch.Library.Models;

namespace MusicStore.Models;

public record Album(string Artist, string Title, string CoverUrl) {

    private static iTunesSearchManager s_SearchManager = new();
    private static HttpClient s_httpClient = new();

    private string CachePath => $"./Cache/{SanitizeFileName(Artist)} - {SanitizeFileName(Title)}";

    public static async Task<IEnumerable<Album>> SearchAsync(string? searchTerm) {
        if (string.IsNullOrWhiteSpace(searchTerm)) {
            return [];
        }

        AlbumResult? query = await s_SearchManager.GetAlbumsAsync(searchTerm).ConfigureAwait(false);

        return query.Albums.Select(x =>
            new Album(x.ArtistName, x.CollectionName,
                x.ArtworkUrl100.Replace("100x100bb", "600x600bb")));
    }

    public static async Task<Album> LoadFromStream(Stream stream) {
        return (await JsonSerializer.DeserializeAsync<Album>(stream).ConfigureAwait(false))!;
    }

    public static async Task<IEnumerable<Album>> LoadCachedAsync() {
        if (!Directory.Exists("./Cache")) {
            Directory.CreateDirectory("./Cache");
        }

        var results = new List<Album>();

        foreach (string file in Directory.EnumerateFiles("./Cache")) {
            if ((new DirectoryInfo(file).Extension) != ".json")
                continue;

            await using FileStream fs = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read);
            results.Add(await LoadFromStream(fs).ConfigureAwait(false));
        }

        return results;
    }

    public async Task<Stream> LoadCoverBitmapAsync() {
        if (File.Exists(CachePath + ".bmp")) {
            return File.Open(CachePath + ".bmp", FileMode.Open, FileAccess.Read, FileShare.Read);
        }

        byte[] data = await s_httpClient.GetByteArrayAsync(CoverUrl);
        return new MemoryStream(data);
    }

    public async Task SaveAsync() {
        if (!Directory.Exists("./Cache")) {
            Directory.CreateDirectory("./Cache");
        }

        await using FileStream fs = File.OpenWrite(CachePath + ".json");
        await SaveToStreamAsync(this, fs);
    }

    public Stream SaveCoverBitmapStream() {
        return File.OpenWrite(CachePath + ".bmp");
    }

    private static string SanitizeFileName(string input) {
        return Path.GetInvalidFileNameChars().Aggregate(input, (current, c) => current.Replace(c, '_'));
    }

    private static async Task SaveToStreamAsync(Album data, Stream stream) {
        await JsonSerializer.SerializeAsync(stream, data).ConfigureAwait(false);
    }
}