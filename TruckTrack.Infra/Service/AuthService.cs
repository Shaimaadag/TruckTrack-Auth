using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Security;
using TruckTrack.Core.Service;
using TruckTrack.Infra.Data;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{
    public class AuthService(
        AppDbContext context,
        IUserRepository users,
        IPasswordHasher hasher,
        ITokenService tokens,
        IRoleRepository roles,
        IValidator<RegisterDto> registerValidator) : IAuthService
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
    }
}