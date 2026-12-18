using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vladify.BusinessLogic.Exceptions;
using Vladify.BusinessLogic.Extensions;
using Vladify.BusinessLogic.Models.Pagination;
using Vladify.BusinessLogic.Models.SongModels;
using Vladify.BusinessLogic.ServiceInterfaces;
using Vladify.Constants;
using Vladify.Dtos;
using Vladify.Filters;
namespace Vladify.Controllers;

[Route("api/songs")]
[ApiController]
[Authorize]
public class SongsController(ISongService _songService, IUserService _userService, IMapper _mapper) : ControllerBase
{
    [HttpPost, ValidationFilter]
    public async Task<SongModel> CreateSong(
       [FromForm] CreateSongRequest createSongRequest,
        CancellationToken cancellationToken = default)
    {
        var email = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(email, false, cancellationToken)
            ?? throw new NotFoundException("User with such id not found!");

        var songAddDto = createSongRequest.ToSongAddDto();
        songAddDto.AuthorId = user.Id;
        songAddDto.Author = user.Name;

        return await _songService.AddSongAsync(songAddDto, cancellationToken);
    }

    [HttpGet, ValidationFilter]
    public Task<PagedResponse<SongModel>> GetAllSongs(
        [FromQuery] PaginationFilter filter,
        CancellationToken cancellationToken = default
        )
    {
        return _songService.GetSongsAsync(filter, cancellationToken);
    }

    [HttpGet("my"), ValidationFilter]
    public async Task<PagedResponse<SongModel>> GetMySongs(
       [FromQuery] PaginationFilter filter,
       CancellationToken cancellationToken = default)
    {
        var email = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(email, false, cancellationToken)
            ?? throw new NotFoundException("User with such id not found!");

        return await _songService.GetSongsOfAuthorAsync(filter, user.Id, user.Id, cancellationToken);
    }

    [HttpGet("author/{authorId}"), ValidationFilter]
    public async Task<PagedResponse<SongModel>> GetSongsOfAuthor(
        Guid authorId,
        [FromQuery] PaginationFilter filter,
        CancellationToken cancellationToken = default)
    {
        var email = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(email, false, cancellationToken)
            ?? throw new NotFoundException("User with such id not found!");

        return await _songService.GetSongsOfAuthorAsync(filter, authorId, user.Id, cancellationToken);
    }

    [HttpGet("{id}")]
    public async Task<SongModel> GetSongById(Guid id, CancellationToken cancellationToken = default)
    {
        var song = await _songService.GetSongByIdAsync(id, false, cancellationToken)
            ?? throw new NotFoundException("Song with such id not found!");

        return song;
    }

    [HttpPut("{id}"), ValidationFilter]
    public async Task<SongModel> UpdateSong(
        Guid id,
        UpdateSongRequestModel updateSongRequestModel,
        CancellationToken cancellationToken = default)
    {
        var email = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(email, false, cancellationToken)
            ?? throw new NotFoundException("User with suc id not found!");

        var songUpdateDto = _mapper.Map<SongUpdateDto>(updateSongRequestModel);
        songUpdateDto.Id = id;

        return await _songService.UpdateSongAsync(songUpdateDto, user.Id, cancellationToken);
    }

    [HttpPatch("{songId}/reject")]
    [Authorize(Policy = PolicyConstants.AdminOnly)]
    public Task<SongModel> RejectSong(Guid songId, CancellationToken cancellationToken = default)
    {
        return _songService.RejectSongAsync(songId, cancellationToken);
    }

    [HttpDelete("{id}")]
    public async Task DeleteSong(Guid id, CancellationToken cancellationToken = default)
    {
        var email = User.GetEmail();
        var user = await _userService.GetUserByEmailAsync(email, false, cancellationToken)
            ?? throw new NotFoundException("User with suc id not found!");

        await _songService.DeleteSongAsync(id, user.Id, cancellationToken);
    }
}
