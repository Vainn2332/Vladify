using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vladify.BusinessLogic.Constants;
using Vladify.BusinessLogic.Exceptions;
using Vladify.BusinessLogic.Extensions;
using Vladify.BusinessLogic.Models.Pagination;
using Vladify.BusinessLogic.Models.PlaylistModels;
using Vladify.BusinessLogic.Models.SongModels;
using Vladify.BusinessLogic.ServiceInterfaces;
using Vladify.Filters;

namespace Vladify.Controllers;

[Route("api/playlists")]
[ApiController]
[Authorize]
[ValidationFilter]
public class PlaylistsController(IPlaylistService _playlistService, IMapper _mapper, IUserService _userService) : ControllerBase
{
    [HttpPost]
    public async Task<PlaylistModel> CreatePlaylist(
        PlaylistAddDto playlistAddDto,
        CancellationToken cancellationToken = default
        )
    {
        var userEmail = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(userEmail, true, cancellationToken)
            ?? throw new NotFoundException(ErrorMessageConstants.UserNotFoundById);

        var playlistRequestModel = _mapper.Map<PlaylistRequestModel>(playlistAddDto);
        playlistRequestModel.AuthorId = user.Id;

        return await _playlistService.AddPlaylistAsync(playlistRequestModel, cancellationToken);
    }

    [HttpPost("{playlistId}/songs/{songId}")]
    public async Task<PlaylistModel> AddSongToPlaylist(
        Guid playlistId,
        Guid songId,
        CancellationToken cancellationToken
        )
    {
        var userEmail = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(userEmail, true, cancellationToken)
            ?? throw new NotFoundException(ErrorMessageConstants.UserNotFoundById);

        return await _playlistService.AddSongToPlaylistAsync(playlistId, songId, user.Id, cancellationToken);
    }

    [HttpGet("{id}")]
    public async Task<PlaylistModel> GetPlaylistById(Guid id, CancellationToken cancellationToken = default)
    {
        var userEmail = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(userEmail, false, cancellationToken)
            ?? throw new NotFoundException(ErrorMessageConstants.UserNotFoundById);

        var playlist = await _playlistService.GetPlaylistByIdAsync(id, user.Id, false, cancellationToken)
            ?? throw new NotFoundException(ErrorMessageConstants.PlaylistNotFoundById);

        return playlist;
    }

    [HttpGet("{playlistId}/songs")]
    public Task<PagedResponse<SongModel>> GetPlaylistSongs(Guid playlistId, [FromQuery] PaginationFilter paginationFilter, CancellationToken cancellationToken)
    {
        return _playlistService.GetPlaylistSongsAsync(playlistId, false, paginationFilter, cancellationToken);
    }

    [HttpGet]
    public async Task<PagedResponse<PlaylistModel>> GetAllPlaylists(
        [FromQuery] PaginationFilter filter,
        CancellationToken cancellationToken = default
        )
    {
        var userEmail = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(userEmail, false, cancellationToken)
            ?? throw new NotFoundException(ErrorMessageConstants.UserNotFoundById);

        return await _playlistService.GetPlaylistsOfUserAsync(user.Id, filter, cancellationToken);
    }

    [HttpPut("{id}")]
    public async Task<PlaylistModel> UpdatePlaylist(PlaylistUpdateDto playlistUpdateDto, Guid id, CancellationToken cancellationToken = default)
    {
        var userEmail = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(userEmail, false, cancellationToken)
            ?? throw new NotFoundException(ErrorMessageConstants.UserNotFoundById);

        var playlistUpdateRequestModel = _mapper.Map<PlaylistUpdateRequestModel>(playlistUpdateDto);
        playlistUpdateRequestModel.Id = id;

        var updatedPlaylist = await _playlistService.UpdatePlaylistAsync(playlistUpdateRequestModel, user.Id, cancellationToken);

        return updatedPlaylist;
    }

    [HttpDelete("{id}")]
    public async Task DeletePlaylist(Guid id, CancellationToken cancellationToken = default)
    {
        var userEmail = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(userEmail, false, cancellationToken)
            ?? throw new NotFoundException(ErrorMessageConstants.UserNotFoundById);

        await _playlistService.DeletePlaylistAsync(id, user.Id, cancellationToken);
    }

    [HttpDelete("{playlistId}/songs/{songId}")]
    public async Task<PlaylistModel> DeleteSongInPlaylist(
        Guid playlistId,
        Guid songId,
        CancellationToken cancellationToken
        )
    {
        var userEmail = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(userEmail, false, cancellationToken)
            ?? throw new NotFoundException(ErrorMessageConstants.UserNotFoundById);

        return await _playlistService.DeleteSongFromPlaylistAsync(playlistId, songId, user.Id, cancellationToken);
    }
}
