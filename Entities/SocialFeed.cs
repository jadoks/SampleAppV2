using SQLite;

namespace SampleAppV2;

public class SocialFeed
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;

    public string Caption { get; set; } = string.Empty;

    public DateTime PublishedDateTime { get; set; }

    public string Visibility { get; set; } = "Public";

    public string? AvatarImagePath { get; set; }

    public string? PostImagePath { get; set; }

    public int CommentCount { get; set; }

    public int ShareCount { get; set; }

    public int ReactionCount { get; set; }

    public string UserReaction { get; set; } = ReactionType.None;

    [Ignore]
    public string PublishedDateDisplay
    {
        get
        {
            var diff = DateTime.Now - PublishedDateTime;

            if (diff.TotalMinutes < 1) return "Just now";
            if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes}m";
            if (diff.TotalHours < 24) return $"{(int)diff.TotalHours}h";
            if (diff.TotalDays < 7) return $"{(int)diff.TotalDays}d";

            return PublishedDateTime.ToString("MMM dd");
        }
    }

    [Ignore]
    public string VisibilityIcon => Visibility switch
    {
        "Private" => "🔒",
        "Friends" => "👥",
        _ => "🌍"
    };

    [Ignore]
    public string VisibilityDisplay => $"{VisibilityIcon} {Visibility}";

    [Ignore]
    public string ReactionButtonText => string.IsNullOrWhiteSpace(UserReaction) ? "Like" : UserReaction;

    [Ignore]
    public string EngagementText => $"{ReactionCount} reactions · {CommentCount} comments · {ShareCount} shares";

    [Ignore]
    public bool HasPostImage => !string.IsNullOrWhiteSpace(PostImagePath);

    [Ignore]
    public string SafeAvatarPath => string.IsNullOrWhiteSpace(AvatarImagePath) ? "dotnet_bot.png" : AvatarImagePath!;
}