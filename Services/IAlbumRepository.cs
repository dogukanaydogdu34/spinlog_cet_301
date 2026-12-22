using Spinlog.Models;

namespace Spinlog.Services;

public interface IAlbumRepository
{
    Task<IReadOnlyList<Album>> GetAllAsync();

    Task AddAsync(Album album);

    Task DeleteAsync(int id);
}
