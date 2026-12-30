namespace TruckTrack.Core.DTOs
{
    public record ResetPasswordDto(string Token, string NewPassword, string ConfirmPassword);
}