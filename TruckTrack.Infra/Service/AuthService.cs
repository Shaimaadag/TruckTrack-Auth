using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Security;
using TruckTrack.Core.Service;
using TruckTrack.Infra.Data;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Channels;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{
    public class AuthService(
    AppDbContext context,
    IUserRepository users,
    IPasswordHasher hasher,
    ITokenService tokens,
    IRoleRepository roles,
    IValidator<RegisterDto> registerValidator,
    IPasswordResetTokenRepository resetTokens,
    IEmailService emailService,
    IValidator<ForgotPasswordDto> forgotValidator,
    IValidator<ResetPasswordDto> resetValidator,
    Channel<string> resetQueue) : IAuthService
    {
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrEmpty(dto.Password))
                throw new UnauthorizedException("Invalid email or password.");

            var email = dto.Email.Trim().ToLowerInvariant();
            var user = await users.GetByEmailAsync(email);

            if (user is null || !user.IsActive || !hasher.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedException("Invalid email or password.");

            var roleName = user.Role?.Name ?? string.Empty;
            var (accessToken, expiresAt) = tokens.CreateToken(user);

            return new AuthResponseDto(
                accessToken,
                "Bearer",
                expiresAt,
                user.Id,
                user.FullName,
                user.Email,
                roleName,
                user.MustChangePassword);
        }

        public async Task CreateAccountAsync(CreateAccountDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.PhoneNumber) ||
                string.IsNullOrWhiteSpace(dto.Password))
                throw new ValidationException("All required fields must be provided.");

            if (dto.Password.Length < 12)
                throw new ValidationException("Password must contain at least 12 characters.");

            var email = dto.Email.Trim().ToLowerInvariant();
            var existingUser = await users.GetByEmailAsync(email);
            if (existingUser is not null)
                throw new ConflictException("Email is already registered.");

            var role = await context.Roles.FirstOrDefaultAsync(r => r.Id == dto.RoleId)
                ?? throw new NotFoundException($"Role {dto.RoleId} was not found.");

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PhoneNumber = dto.PhoneNumber.Trim(),
                PasswordHash = hasher.Hash(dto.Password),
                RoleId = role.Id,
                IsActive = true,
                MustChangePassword = true
            };

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive)
                ?? throw new UnauthorizedException("User not found.");

            if (!hasher.Verify(dto.CurrentPassword ?? string.Empty, user.PasswordHash))
                throw new BadRequestException("Current password is incorrect.");          // 400

            if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 12)
                throw new BadRequestException("Password must contain at least 12 characters.");

            if (dto.NewPassword != dto.ConfirmPassword)
                throw new BadRequestException("Passwords do not match.");

            if (dto.NewPassword == dto.CurrentPassword)
                throw new BadRequestException("New password must be different.");

            user.PasswordHash = hasher.Hash(dto.NewPassword);
            user.MustChangePassword = false;

            await context.SaveChangesAsync();
        }
        public async Task RegisterAsync(RegisterDto dto)
        {
  
         await registerValidator.ValidateAndThrowAsync(dto);


    var email = dto.Email.Trim().ToLowerInvariant();

    var existingUser = await users.GetByEmailAsync(email);

    if (existingUser is not null)
        throw new ConflictException("Email is already registered.");

    // Get requested role
    var role = await roles.GetByNameAsync(dto.RequestedRole);

    if (role is null)
        throw new NotFoundException("Role not found.");

    // Create user
    var user = new User
    {
        FullName = dto.FullName.Trim(),
        Email = email,
        PhoneNumber = dto.PhoneNumber.Trim(),
        PasswordHash = hasher.Hash(dto.Password),
        RoleId = role.Id,
        IsActive = role.Name == "Driver",
        MustChangePassword = false
    };

    // Save user
    await users.CreateAsync(user);
}
    public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
{
    await forgotValidator.ValidateAndThrowAsync(dto);

    var email = dto.Email.Trim().ToLowerInvariant();

    await resetQueue.Writer.WriteAsync(email);
}
public async Task SendResetLinkAsync(string email)
{
    var user = await users.GetByEmailAsync(email);

    if (user is null || !user.IsActive)
        return;

    // Generate random token
    var token = Convert.ToHexString(
        RandomNumberGenerator.GetBytes(32));

    // Hash token
    var tokenHash = Convert.ToHexString(
        SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    var now = DateTime.UtcNow;

    // Create reset token
    var resetToken = new PasswordResetToken
    {
        UserId = user.Id,
        TokenHash = tokenHash,
        CreatedAtUtc = now,
        ExpiresAtUtc = now.AddMinutes(15),
        UsedAtUtc = null
    };

    await resetTokens.AddAsync(resetToken);
    await resetTokens.SaveChangesAsync();

    // Local frontend reset link
    var resetLink =
        $"http://localhost:4200/reset-password#token={token}";

    var subject = "TruckTrack - Reset Your Password";

    var body = $"""
        <div style="font-family:Arial;padding:25px;">
            <h2 style="color:#0d9488;">TruckTrack</h2>

            <h3>Password Reset Request</h3>

            <p>We received a request to reset your password.</p>

            <a href="{resetLink}"
               style="background:#0d9488;
                      color:white;
                      padding:12px 24px;
                      text-decoration:none;
                      border-radius:8px;
                      display:inline-block;">
                Reset Password
            </a>

            <p>This link expires in 15 minutes
               and can only be used once.</p>

            <p>If you did not request a password reset,
               you can ignore this email.</p>
        </div>
        """;

    await emailService.SendEmailAsync(
        user.Email,
        subject,
        body);
}

public async Task ResetPasswordAsync(ResetPasswordDto dto)
{
    await resetValidator.ValidateAndThrowAsync(dto);

    var tokenHash = Convert.ToHexString(
        SHA256.HashData(
            Encoding.UTF8.GetBytes(dto.Token)));

    var resetToken =
        await resetTokens.GetByHashAsync(tokenHash);

    var now = DateTime.UtcNow;

    // Check token validity
    if (resetToken is null ||
        resetToken.UsedAtUtc != null ||
        resetToken.ExpiresAtUtc <= now ||
        !resetToken.User.IsActive)
    {
        throw new BadRequestException(
            "Invalid or expired reset link.");
    }

    // Update password
    resetToken.User.PasswordHash =
        hasher.Hash(dto.NewPassword);

    resetToken.User.MustChangePassword = false;

    // Invalidate all unused reset links
    var unusedTokens =
        await resetTokens.GetUnusedByUserIdAsync(
            resetToken.UserId);

    foreach (var item in unusedTokens)
    {
        item.UsedAtUtc = now;
    }

        resetToken.UsedAtUtc = now;

    await resetTokens.SaveChangesAsync();
}
    }
}