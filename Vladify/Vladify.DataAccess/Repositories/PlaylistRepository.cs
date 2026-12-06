using Microsoft.EntityFrameworkCore;
using Vladify.DataAccess.Dtos.Pagination;
using Vladify.DataAccess.Entities;
using Vladify.DataAccess.Enums;
using Vladify.DataAccess.Extensions;
using Vladify.DataAccess.Interfaces;

namespace Vladify.DataAccess.Repositories;

public class PlaylistRepository(ApplicationDbContext _context) : Repository<Playlist>(_context), IPlaylistRepository
{
    public async Task<Playlist> AddPlaylistAsync(Playlist playlist, CancellationToken cancellationToken)
    {
        await _context.Playlists.AddAsync(playlist, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await _context.Entry(playlist)
            .Reference(p => p.Owner)
            .LoadAsync(cancellationToken);

        return playlist;
    }

    public async Task<Playlist> AddSongToPlaylistAsync(Playlist playlist, Song song, CancellationToken cancellationToken)
    {
        playlist.Songs.Add(song);

        await _context.SaveChangesAsync(cancellationToken);

        return playlist;
    }

    public override Task<Playlist?> GetByIdAsync(Guid id, bool isTracking, CancellationToken cancellationToken)
    {
        return (isTracking ? _context.Playlists : _context.Playlists.AsNoTracking())
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public Task<PagedResult<Song>> GetPlaylistSongsAsync(Guid playlistId, bool isTracking, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        return (isTracking ? _context.Playlists : _context.Playlists.AsNoTracking())
            .Where(p => p.Id == playlistId)
            .SelectMany(p => p.Songs)
            .Where(s => s.Status == SongStatus.Approved)
            .Include(s => s.Owner)
            .OrderBy(s => s.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    public Task<Playlist?> GetPlaylistAsync(Guid id, bool isTracking, CancellationToken cancellationToken)
    {
        return (isTracking ? _context.Playlists : _context.Playlists.AsNoTracking())
            .Include(p => p.Songs
                .Where(s => s.Status == SongStatus.Approved))
            .ThenInclude(p => p.Owner)
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public Task<PagedResult<Playlist>> GetPlaylistsOfUserAsync(Guid userId, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        return _context.Playlists
            .Where(s => s.AuthorId == userId)
            .OrderBy(p => p.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    public async Task<Playlist> DeleteSongFromPlaylistAsync(Playlist playlist, Song song, CancellationToken cancellationToken)
    {
        playlist.Songs.Remove(song);

        await _context.SaveChangesAsync(cancellationToken);

        return playlist;
    }


}
