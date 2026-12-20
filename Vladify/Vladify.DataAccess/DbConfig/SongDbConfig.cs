using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vladify.DataAccess.Constants;
using Vladify.DataAccess.Entities;

namespace Vladify.DataAccess.DbConfig;

file static class Constraints
{
    public const int MaxUrlLength = 30;
}

public class SongDbConfig : IEntityTypeConfiguration<Song>
{
    public void Configure(EntityTypeBuilder<Song> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(p => p.Title).HasMaxLength(DataAccessLayerConstants.MaxStandartStringLength);
        builder.Property(p => p.Album).HasMaxLength(DataAccessLayerConstants.MaxStandartStringLength);

        builder.Property(p => p.CoverUrl).HasMaxLength(Constraints.MaxUrlLength);
        builder.Property(p => p.AudioUrl).HasMaxLength(Constraints.MaxUrlLength);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(DataAccessLayerConstants.MaxStandartStringLength);

        builder.HasIndex(p => p.Status);
    }
}
