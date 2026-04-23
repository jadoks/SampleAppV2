namespace SampleAppV2;

public class StoryItem
{
    public int Id { get; set; }

    public bool IsCurrentUser { get; set; }

    public string Author { get; set; } = string.Empty;

    public string Caption { get; set; } = string.Empty;

    public string? AvatarImagePath { get; set; }

    public string? StoryImagePath { get; set; }

    public int StoryCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public string SafeAvatarPath => string.IsNullOrWhiteSpace(AvatarImagePath) ? "dotnet_bot.png" : AvatarImagePath!;

    public string SafeStoryImagePath => string.IsNullOrWhiteSpace(StoryImagePath) ? "dotnet_bot.png" : StoryImagePath!;

    public bool HasStories => StoryCount > 0;

    public string DisplayTitle => IsCurrentUser && !HasStories ? "Create Story" : Author;

    public string AddButtonText => HasStories ? "+" : "Create";
}