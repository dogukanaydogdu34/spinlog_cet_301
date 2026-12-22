using Spinlog.Models;

namespace Spinlog.Services;

public class InMemoryAlbumRepository : IAlbumRepository
{
    private int _nextId = 4;

    private readonly List<Album> _albums =
    [
        new Album { Id = 1, Title = "In Rainbows", Artist = "Radiohead", Year = 2007, Rating = 5, Review = "Warm from start to finish." },
        new Album { Id = 2, Title = "Discovery", Artist = "Daft Punk", Year = 2001, Rating = 4 },
        new Album { Id = 3, Title = "Back to Black", Artist = "Amy Winehouse", Year = 2006, Rating = 5 }
    ];

    public Task<IReadOnlyList<Album>> GetAllAsync()
    {
        IReadOnlyList<Album> newestFirst = _albums
            .OrderByDescending(a => a.AddedAtUtc)
            .ThenByDescending(a => a.Id)
            .ToList();
        return Task.FromResult(newestFirst);
    }

    public Task AddAsync(Album album)
    {
        album.Id = _nextId++;
        _albums.Add(album);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _albums.RemoveAll(a => a.Id == id);
        return Task.CompletedTask;
    }
}
