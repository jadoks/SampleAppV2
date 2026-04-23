using SQLite;

namespace SampleAppV2;

public class SocialFeedDatabase
{
    private SQLiteAsyncConnection? _db;
    private bool _initialized;

    public async Task InitAsync()
    {
        if (_initialized)
            return;

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "socialapp.db3");
        _db = new SQLiteAsyncConnection(dbPath);

       

        await _db.CreateTableAsync<SocialFeed>();
        await _db.CreateTableAsync<Comment>();
        await _db.CreateTableAsync<Story>();

        _initialized = true;

        await SeedDemoPostsAsync();
        await SeedDemoStoriesAsync();
    }

    private async Task SeedDemoPostsAsync()
    {
        int count = await _db!.Table<SocialFeed>().CountAsync();
        if (count > 0)
            return;

        var demoPosts = new List<SocialFeed>
        {
            new SocialFeed
            {
                Author = "Mia Santos",
                Caption = "Had a great coffee and coding session this morning ☕💻",
                PublishedDateTime = DateTime.Now.AddMinutes(-40),
                Visibility = "Public",
                AvatarImagePath = "dotnet_bot.png",
                PostImagePath = null,
                ReactionCount = 18,
                CommentCount = 4,
                ShareCount = 1,
                UserReaction = ReactionType.None
            },
            new SocialFeed
            {
                Author = "Noah Reyes",
                Caption = "Sunset walks hit different after a long day.",
                PublishedDateTime = DateTime.Now.AddHours(-2),
                Visibility = "Friends",
                AvatarImagePath = "dotnet_bot.png",
                PostImagePath = "dotnet_bot.png",
                ReactionCount = 27,
                CommentCount = 6,
                ShareCount = 3,
                UserReaction = ReactionType.None
            },
            new SocialFeed
            {
                Author = "Alyssa Cruz",
                Caption = "Weekend mode activated. Any movie recommendations?",
                PublishedDateTime = DateTime.Now.AddHours(-5),
                Visibility = "Public",
                AvatarImagePath = "dotnet_bot.png",
                PostImagePath = null,
                ReactionCount = 35,
                CommentCount = 12,
                ShareCount = 2,
                UserReaction = ReactionType.None
            }
        };

        await _db.InsertAllAsync(demoPosts);
    }

    private async Task SeedDemoStoriesAsync()
    {
        int count = await _db!.Table<Story>().CountAsync();
        if (count > 0)
            return;

        var demoStories = new List<Story>
        {
            new Story
            {
                Author = "Mia Santos",
                Caption = "Morning coffee",
                AvatarImagePath = "dotnet_bot.png",
                StoryImagePath = "dotnet_bot.png",
                CreatedAt = DateTime.Now.AddHours(-3)
            },
            new Story
            {
                Author = "Mia Santos",
                Caption = "Work desk setup",
                AvatarImagePath = "dotnet_bot.png",
                StoryImagePath = "dotnet_bot.png",
                CreatedAt = DateTime.Now.AddHours(-2)
            },
            new Story
            {
                Author = "Noah Reyes",
                Caption = "City lights",
                AvatarImagePath = "dotnet_bot.png",
                StoryImagePath = "dotnet_bot.png",
                CreatedAt = DateTime.Now.AddHours(-4)
            },
            new Story
            {
                Author = "Alyssa Cruz",
                Caption = "Beach day",
                AvatarImagePath = "dotnet_bot.png",
                StoryImagePath = "dotnet_bot.png",
                CreatedAt = DateTime.Now.AddHours(-1)
            }
        };

        await _db.InsertAllAsync(demoStories);
    }

    public async Task<List<SocialFeed>> GetPostsAsync()
    {
        await InitAsync();
        return await _db!.Table<SocialFeed>()
            .OrderByDescending(x => x.PublishedDateTime)
            .ToListAsync();
    }

    public async Task<int> AddPostAsync(SocialFeed post)
    {
        await InitAsync();
        return await _db!.InsertAsync(post);
    }

    public async Task<int> UpdatePostAsync(SocialFeed post)
    {
        await InitAsync();
        return await _db!.UpdateAsync(post);
    }

    public async Task<List<Comment>> GetCommentsByPostIdAsync(int postId)
    {
        await InitAsync();
        return await _db!.Table<Comment>()
            .Where(x => x.PostId == postId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> AddCommentAsync(Comment comment)
    {
        await InitAsync();
        return await _db!.InsertAsync(comment);
    }

    public async Task<List<Story>> GetStoriesAsync()
    {
        await InitAsync();
        return await _db!.Table<Story>()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Story>> GetStoriesByAuthorAsync(string author)
    {
        await InitAsync();
        return await _db!.Table<Story>()
            .Where(x => x.Author == author)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> AddStoryAsync(Story story)
    {
        await InitAsync();
        return await _db!.InsertAsync(story);
    }
}