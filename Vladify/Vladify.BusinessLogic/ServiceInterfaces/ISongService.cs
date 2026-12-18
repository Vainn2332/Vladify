using Vladify.BusinessLogic.Models.Pagination;
using Vladify.BusinessLogic.Models.SongModels;

namespace Vladify.BusinessLogic.ServiceInterfaces;

public interface ISongService
{
    public Task<SongModel?> GetSongByIdAsync(Guid songId, bool isTracking, CancellationToken cancellationToken);
    public Task<PagedResponse<SongModel>> GetSongsAsync(PaginationFilter filter, CancellationToken cancellationToken);
    public Task<PagedResponse<SongModel>> GetSongsOfAuthorAsync(PaginationFilter filter, Guid authorId, Guid requesterId, CancellationToken cancellationToken);
    public Task<SongModel> AddSongAsync(SongAddDto songAddDto, CancellationToken cancellationToken);
    public Task<SongModel> UpdateSongAsync(SongUpdateDto songUpdateDto, Guid requesterId, CancellationToken cancellationToken);
    public Task<SongModel> RejectSongAsync(Guid songId, CancellationToken cancellationToken);
    public Task DeleteSongAsync(Guid songId, Guid requesterId, CancellationToken cancellationToken);
}
