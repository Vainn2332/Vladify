using Bogus;
using Microsoft.EntityFrameworkCore;
using Vladify.DataAccess.Constants;
using Vladify.DataAccess.Enums;
using Vladify.DataAccess.Fakers;

namespace Vladify.DataAccess.Seeding;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken)
    {
        var hasData = await context.Users.AnyAsync(cancellationToken)
            || await context.Songs.AnyAsync(cancellationToken)
            || await context.Playlists.AnyAsync(cancellationToken);

        if (hasData)
        {
            return;
        }

        Randomizer.Seed = new Random(SeedingConstants.RandomSeedDataNumber);

        var users = new UserFaker().Generate(SeedingConstants.UserSeedDataAmount);
        var userIds = users.Select(u => u.Id).ToList();

        var songs = new SongFaker(userIds).Generate(SeedingConstants.SongSeedDataAmount);
        var approvedSongs = songs
            .Where(s => s.Status == SongStatus.Approved)
            .ToList();

        var playlists = new PlaylistFaker(userIds).Generate(SeedingConstants.PlaylistSeedDataAmount);

        var faker = new Faker();
        foreach (var playlist in playlists)
        {
            if (approvedSongs.Count == 0)
            {
                break;
            }

            var maxSongs = Math.Min(SeedingConstants.MaxSongsInSeedPlaylist, approvedSongs.Count);
            var minSongs = Math.Min(SeedingConstants.MinSongsInSeedPlaylist, maxSongs);

            var songsAmount = faker.Random.Int(minSongs, maxSongs);

            foreach (var song in faker.PickRandom(approvedSongs, songsAmount))
            {
                playlist.Songs.Add(song);
            }
        }

        context.Users.AddRange(users);
        context.Songs.AddRange(songs);
        context.Playlists.AddRange(playlists);

        await context.SaveChangesAsync(cancellationToken);
    }
}
