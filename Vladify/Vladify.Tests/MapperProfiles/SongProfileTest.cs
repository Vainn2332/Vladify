using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Vladify.BusinessLogic.MapperProfiles;
using Vladify.BusinessLogic.Models;
using Vladify.BusinessLogic.Models.SongModels;
using Vladify.DataAccess.Entities;

namespace Vladify.UnitTests.MapperProfiles;

public class SongProfileTest
{
    private readonly IMapper _mapper = new ServiceCollection()
        .AddLogging()
        .AddAutoMapper(cfg => { }, typeof(SongProfile).Assembly)
        .BuildServiceProvider()
        .GetRequiredService<IMapper>();

    [Fact]
    public void Map_ToExistingSong_Should_PreserveCreatedAt()
    {
        var createdAt = new DateTimeOffset(2020, 1, 2, 3, 4, 5, TimeSpan.Zero);
        var song = new Song
        {
            Id = Guid.NewGuid(),
            Title = "Old title",
            Album = "Old album",
            AudioUrl = "songs/old.mp3",
            CoverUrl = "covers/old.jpg",
            CreatedAt = createdAt,
            Owner = new User
            {
                Id = Guid.NewGuid(),
                ExternalId = "auth0|old",
                EmailAddress = "old@example.com",
                Name = "Old",
                OwnedSongs = [],
                Playlists = []
            },
            Playlists = []
        };

        _mapper.Map(new SongUpdateDto { Id = song.Id, Title = "New title", Album = "New album" }, song);

        song.Title.Should().Be("New title");
        song.CreatedAt.Should().Be(createdAt);
    }

    [Fact]
    public void Map_ToNewSong_Should_SetCreatedAtToNow()
    {
        var before = DateTimeOffset.Now.AddSeconds(-1);

        var song = _mapper.Map<Song>(new SongAddDto
        {
            Title = "New title",
            Album = "New album",
            Author = "Author",
            Audio = new FileData { Content = new MemoryStream(), ContentType = "audio/mpeg", FileName = "song.mp3" },
            Cover = new FileData { Content = new MemoryStream(), ContentType = "image/jpeg", FileName = "cover.jpg" }
        });

        song.CreatedAt.Should().BeAfter(before);
        song.CreatedAt.Should().BeBefore(DateTimeOffset.Now.AddSeconds(1));
    }
}
