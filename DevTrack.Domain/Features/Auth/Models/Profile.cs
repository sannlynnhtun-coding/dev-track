namespace DevTrack.Features.Access.Auth;

internal sealed class Profile
{
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Role { get; set; } = "";
}
