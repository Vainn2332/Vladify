using Microsoft.EntityFrameworkCore;
using Vladify.DataAccess.Dtos.Pagination;
using Vladify.DataAccess.Entities;
using Vladify.DataAccess.Enums;
using Vladify.DataAccess.Extensions;
using Vladify.DataAccess.Interfaces;

namespace Vladify.DataAccess.Repositories;

public class SongRepository(ApplicationDbContext context) : Repository<Song>(context), ISongRepository
{
    public override async Task<Song> AddAsync(Song song, CancellationToken cancellationToken)
    {
        await _context.Songs.AddAsync(song, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await _context.Entry(song).Reference(p => p.Owner).LoadAsync(cancellationToken);

        return song;
    }

    public Task<Song?> GetApprovedSongByIdAsync(Guid songId, bool isTracking, CancellationToken cancellationToken)
    {
        var query = _context.Songs.AsQueryable();

        if (!isTracking)
        {
            query = query.AsNoTracking();
        }

        return query
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(u => u.Id == songId && u.Status == SongStatus.Approved, cancellationToken);
    }

    public override Task<Song?> GetByIdAsync(Guid id, bool isTracking, CancellationToken cancellationToken)
    {
        var query = _context.Songs.AsQueryable();

        if (!isTracking)
        {
            query = query.AsNoTracking();
        }

        return query
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public override Task<PagedResult<Song>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        return _context.Songs
            .Where(s => s.Status == SongStatus.Approved)
            .Include(p => p.Owner)
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    public override async Task<Song> UpdateAsync(Song song, CancellationToken cancellationToken)
    {
        _context.Songs.Update(song);
        await _context.SaveChangesAsync(cancellationToken);

        await _context.Entry(song).Reference(p => p.Owner).LoadAsync(cancellationToken);

        return song;
    }

    public Task<PagedResult<Song>> GetSongsOfAuthorAsync(Guid authorId, bool onlyApproved, bool isTracking, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var query = _context.Songs.AsQueryable();
        if (!isTracking)
        {
            query = query.AsNoTracking();
        }

        return query
            .Where(s => s.AuthorId == authorId && (!onlyApproved || s.Status == SongStatus.Approved))
            .Include(p => p.Owner)
            .OrderBy(p => p.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }
}
