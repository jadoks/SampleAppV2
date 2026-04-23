using SQLite;

namespace SampleAppV2;

public class Comment
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int PostId { get; set; }

    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public string? AvatarImagePath { get; set; }

    [Ignore]
    public string CreatedAtDisplay => CreatedAt.ToString("MMM dd, yyyy hh:mm tt");

    [Ignore]
    public string SafeAvatarPath => string.IsNullOrWhiteSpace(AvatarImagePath) ? "dotnet_bot.png" : AvatarImagePath!;
}