using AutoMapper;
using FluentValidation;
using MassTransit;
using Vladify.BusinessLogic.Constants;
using Vladify.BusinessLogic.Exceptions;
using Vladify.BusinessLogic.Messages;
using Vladify.BusinessLogic.Models;
using Vladify.BusinessLogic.Models.Pagination;
using Vladify.BusinessLogic.Models.SongModels;
using Vladify.BusinessLogic.ServiceInterfaces;
using Vladify.DataAccess.Entities;
using Vladify.DataAccess.Enums;
using Vladify.DataAccess.Interfaces;

namespace Vladify.BusinessLogic.Services;

public class SongService(
    ISongRepository _songRepository,
    IMapper _mapper,
    IValidator<SongAddDto> _validator,
    IStorageService _storageService,
    IPublishEndpoint _publishEndpoint,
    IAudioProcessingService _audioProcessingService) : ISongService
{
    public async Task<SongModel> AddSongAsync(SongAddDto songAddDto, CancellationToken cancellationToken)
    {
        using var audioStream = await BufferFileToDiskAsync(songAddDto.Audio, cancellationToken);

        var duration = await _audioProcessingService.GetSongDurationAsync(audioStream);
        songAddDto.Duration = duration;

        var validationResult = await _validator.ValidateAsync(songAddDto, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationFailedException(validationResult.Errors[0].ErrorMessage);
        }

        var song = _mapper.Map<Song>(songAddDto);
        song.Status = SongStatus.Pending;

        var newSong = _songRepository.AddWithoutSaveChanges(song);


        var audioFileUrl = $"songs/{newSong.Id}{Path.GetExtension(songAddDto.Audio.FileName)}";
        var coverFileUrl = $"covers/{newSong.Id}{Path.GetExtension(songAddDto.Cover.FileName)}";
        try
        {
            await _storageService.UploadAsync(audioStream, audioFileUrl, songAddDto.Audio.ContentType, cancellationToken);
            await _storageService.UploadAsync(songAddDto.Cover.Content, coverFileUrl, songAddDto.Cover.ContentType, cancellationToken);

            newSong.AudioUrl = audioFileUrl;
            newSong.CoverUrl = coverFileUrl;


            await _publishEndpoint.Publish(new SongCreatedMessage()
            {
                Id = newSong.Id,
                Title = newSong.Title,
                Album = newSong.Album,
                Author = songAddDto.Author
            }, cancellationToken);

            await _songRepository.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await _storageService.DeleteAsync(audioFileUrl, cancellationToken);
            await _storageService.DeleteAsync(coverFileUrl, cancellationToken);

            throw;
        }

        var songModel = _mapper.Map<SongModel>(newSong);
        songModel.Author = songAddDto.Author;

        return songModel;
    }

    public async Task<SongModel?> GetSongByIdAsync(Guid songId, bool isTracking, CancellationToken cancellationToken)
    {
        var song = await _songRepository.GetApprovedSongByIdAsync(songId, isTracking, cancellationToken);

        return _mapper.Map<SongModel>(song);
    }

    public async Task<PagedResponse<SongModel>> GetSongsAsync(PaginationFilter filter, CancellationToken cancellationToken)
    {
        var songs = await _songRepository.GetAllAsync(filter.PageNumber, filter.PageSize, cancellationToken);

        return _mapper.Map<PagedResponse<SongModel>>(songs);
    }

    public async Task<PagedResponse<SongModel>> GetSongsOfAuthorAsync(PaginationFilter filter, Guid authorId, Guid requesterId, CancellationToken cancellationToken)
    {
        var showOnlyApproved = authorId != requesterId;
        var songs = await _songRepository.GetSongsOfAuthorAsync(authorId, showOnlyApproved, false, filter.PageNumber, filter.PageSize, cancellationToken);

        var pagedResponse = _mapper.Map<PagedResponse<SongModel>>(songs);
        foreach (var song in pagedResponse.Data)
        {
            song.IsAuthor = authorId == requesterId;
        }

        return pagedResponse;
    }

    public async Task<SongModel> UpdateSongAsync(SongUpdateDto songUpdateDto, Guid requesterId, CancellationToken cancellationToken)
    {
        var song = await _songRepository.GetByIdAsync(songUpdateDto.Id, true, cancellationToken)
            ?? throw new NotFoundException("Song with such id not found!");
        if (song.AuthorId != requesterId)
        {
            throw new ForbiddenException(ErrorMessageConstants.SongForbidden);
        }
        _mapper.Map(songUpdateDto, song);

        var updatedSong = await _songRepository.UpdateAsync(song, cancellationToken);

        return _mapper.Map<SongModel>(updatedSong);
    }

    public async Task<SongModel> RejectSongAsync(Guid songId, CancellationToken cancellationToken)
    {
        var song = await _songRepository.GetByIdAsync(songId, true, cancellationToken)
            ?? throw new NotFoundException("Song with such id not found!");

        song.Status = SongStatus.Rejected;

        var updatedSong = await _songRepository.UpdateAsync(song, cancellationToken);

        return _mapper.Map<SongModel>(updatedSong);
    }

    public async Task DeleteSongAsync(Guid songId, Guid requesterId, CancellationToken cancellationToken)
    {
        var song = await _songRepository.GetByIdAsync(songId, true, cancellationToken)
            ?? throw new NotFoundException("Song with such id not found!");
        if (song.AuthorId != requesterId)
        {
            throw new ForbiddenException(ErrorMessageConstants.SongForbidden);
        }

        await _storageService.DeleteAsync(song.AudioUrl, cancellationToken);
        await _storageService.DeleteAsync(song.CoverUrl, cancellationToken);

        await _songRepository.DeleteAsync(song, cancellationToken);
    }

    private static async Task<FileStream> BufferFileToDiskAsync(FileData fileData, CancellationToken cancellationToken)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

        var localStream = new FileStream(tempPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None, BufferConstants.BufferStreamingSize, FileOptions.DeleteOnClose);

        try
        {
            await fileData.Content.CopyToAsync(localStream, cancellationToken);

            return localStream;
        }
        catch
        {
            await localStream.DisposeAsync();
            throw;
        }
    }


}
