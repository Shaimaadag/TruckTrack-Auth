using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTrack.Core.Entities;

namespace TruckTrack.Infra.Data.Configurations
{
    public class PasswordResetTokenConfiguration
        : IEntityTypeConfiguration<PasswordResetToken>
    {
        public void Configure(
            EntityTypeBuilder<PasswordResetToken> builder)
        {
            builder.ToTable("PasswordResetTokens");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.TokenHash)
                .IsRequired()
                .HasMaxLength(64);

            builder.HasIndex(t => t.TokenHash)
                .IsUnique();

            builder.Property(t => t.CreatedAtUtc)
                .IsRequired();

            builder.Property(t => t.ExpiresAtUtc)
                .IsRequired();

            builder.Property(t => t.UsedAtUtc)
                .IsRequired(false)
                .IsConcurrencyToken();

            builder.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}