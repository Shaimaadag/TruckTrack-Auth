using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repository;
using TruckTrack.Infra.Data;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Repository
{
    public class PasswordResetTokenRepository(AppDbContext db)
        : IPasswordResetTokenRepository
    {
        // Add new reset token
        public async Task AddAsync(PasswordResetToken token)
        {
            await db.PasswordResetTokens.AddAsync(token);
        }

        // Find token by hash
        public async Task<PasswordResetToken?> GetByHashAsync(
            string tokenHash)
        {
            return await db.PasswordResetTokens
                .AsTracking()
                .Include(t => t.User)
                .SingleOrDefaultAsync(t => t.TokenHash == tokenHash);
        }

        // Get unused tokens for a specific user
        public async Task<List<PasswordResetToken>>
            GetUnusedByUserIdAsync(int userId)
        {
            return await db.PasswordResetTokens
                .AsTracking()
                .Where(t => t.UserId == userId &&
                            t.UsedAtUtc == null)
                .ToListAsync();
        }

        // Save changes
        public async Task SaveChangesAsync()
        {
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
                when (ex.Entries.Any(
                    e => e.Entity is PasswordResetToken))
            {
                throw new BadRequestException(
                    "Invalid or expired reset link.");
            }
        }
    }
}