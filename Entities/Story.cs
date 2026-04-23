using SQLite;

namespace SampleAppV2;

public class Story
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;

    public string Caption { get; set; } = string.Empty;

    public string? AvatarImagePath { get; set; }

    public string? StoryImagePath { get; set; }

    public DateTime CreatedAt { get; set; }

    [Ignore]
    public string SafeAvatarPath => string.IsNullOrWhiteSpace(AvatarImagePath) ? "dotnet_bot.png" : AvatarImagePath!;

    [Ignore]
    public string SafeStoryImagePath => string.IsNullOrWhiteSpace(StoryImagePath) ? "dotnet_bot.png" : StoryImagePath!;
}