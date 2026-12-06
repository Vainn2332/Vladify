using Vladify.BusinessLogic.Models.Pagination;
using Vladify.BusinessLogic.Models.PlaylistModels;
using Vladify.BusinessLogic.Models.SongModels;

namespace Vladify.BusinessLogic.ServiceInterfaces;

public interface IPlaylistService
{
    public Task<PlaylistModel> AddPlaylistAsync(PlaylistRequestModel playlistRequestModel, CancellationToken cancellationToken);
    public Task<PlaylistModel> AddSongToPlaylistAsync(Guid playlistId, Guid songId, Guid requesterId, CancellationToken cancellationToken);
    public Task<PlaylistModel?> GetPlaylistByIdAsync(Guid playlistId, Guid requesterId, bool isTracking, CancellationToken cancellationToken);
    public Task<PagedResponse<SongModel>> GetPlaylistSongsAsync(Guid playlistId, bool isTracking, PaginationFilter paginationFilter, CancellationToken cancellationToken);
    public Task<PagedResponse<PlaylistModel>> GetPlaylistsOfUserAsync(Guid userId, PaginationFilter filter, CancellationToken cancellationToken);
    public Task<PlaylistModel> DeleteSongFromPlaylistAsync(Guid playlistId, Guid songId, Guid requesterId, CancellationToken cancellationToken);
    public Task<PlaylistModel> UpdatePlaylistAsync(PlaylistUpdateRequestModel playlistUpdateRequestModel, Guid requesterId, CancellationToken cancellationToken);
    public Task DeletePlaylistAsync(Guid playlistId, Guid requesterId, CancellationToken cancellationToken);
}
