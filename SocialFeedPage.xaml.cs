using System.Collections.ObjectModel;
using Microsoft.Maui.Storage;

namespace SampleAppV2;

public partial class SocialFeedPage : ContentPage
{
    private readonly SocialFeedDatabase _database;
    private readonly MediaService _mediaService = new();

    private const string CurrentUserName = "Jade Lisondra";
    private const string CurrentUserAvatarPreferenceKey = "CurrentUserAvatarPath";

    public ObservableCollection<SocialFeed> SocialFeeds { get; set; } = new();
    public ObservableCollection<StoryItem> Stories { get; set; } = new();

    private string _currentUserAvatar = "gwapo.jpg";
    public string CurrentUserAvatar
    {
        get => _currentUserAvatar;
        set
        {
            _currentUserAvatar = value;
            OnPropertyChanged();
        }
    }

    private bool _isStoryViewerVisible;
    public bool IsStoryViewerVisible
    {
        get => _isStoryViewerVisible;
        set
        {
            _isStoryViewerVisible = value;
            OnPropertyChanged();
        }
    }

    private string _currentViewedStoryImagePath = "gwapo.jpg";
    public string CurrentViewedStoryImagePath
    {
        get => _currentViewedStoryImagePath;
        set
        {
            _currentViewedStoryImagePath = value;
            OnPropertyChanged();
        }
    }

    private string _currentViewedStoryAuthor = string.Empty;
    public string CurrentViewedStoryAuthor
    {
        get => _currentViewedStoryAuthor;
        set
        {
            _currentViewedStoryAuthor = value;
            OnPropertyChanged();
        }
    }

    private string _currentViewedStoryCaption = string.Empty;
    public string CurrentViewedStoryCaption
    {
        get => _currentViewedStoryCaption;
        set
        {
            _currentViewedStoryCaption = value;
            OnPropertyChanged();
        }
    }

    private bool _canGoPreviousStory;
    public bool CanGoPreviousStory
    {
        get => _canGoPreviousStory;
        set
        {
            _canGoPreviousStory = value;
            OnPropertyChanged();
        }
    }

    private bool _canGoNextStory;
    public bool CanGoNextStory
    {
        get => _canGoNextStory;
        set
        {
            _canGoNextStory = value;
            OnPropertyChanged();
        }
    }

    private List<Story> _activeStoryGroup = new();
    private int _activeStoryIndex = 0;

    public SocialFeedPage(SocialFeedDatabase database)
    {
        InitializeComponent();
        _database = database;

        CurrentUserAvatar = Preferences.Default.Get(CurrentUserAvatarPreferenceKey, "gwapo.jpg");

        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        CurrentUserAvatar = Preferences.Default.Get(CurrentUserAvatarPreferenceKey, "gwapo.jpg");
        await LoadPostsAsync();
        await LoadStoriesAsync();
    }

    private async Task LoadPostsAsync()
    {
        var posts = await _database.GetPostsAsync();

        SocialFeeds.Clear();
        foreach (var post in posts)
            SocialFeeds.Add(post);
    }

    private async Task LoadStoriesAsync()
    {
        var allStories = await _database.GetStoriesAsync();

        Stories.Clear();

        var currentUserStories = allStories
            .Where(x => x.Author == CurrentUserName)
            .OrderBy(x => x.CreatedAt)
            .ToList();

        if (currentUserStories.Any())
        {
            var latest = currentUserStories.Last();

            Stories.Add(new StoryItem
            {
                Id = latest.Id,
                IsCurrentUser = true,
                Author = CurrentUserName,
                Caption = latest.Caption,
                AvatarImagePath = CurrentUserAvatar,
                StoryImagePath = latest.StoryImagePath,
                StoryCount = currentUserStories.Count,
                CreatedAt = latest.CreatedAt
            });
        }
        else
        {
            Stories.Add(new StoryItem
            {
                Id = 0,
                IsCurrentUser = true,
                Author = CurrentUserName,
                Caption = "",
                AvatarImagePath = CurrentUserAvatar,
                StoryImagePath = CurrentUserAvatar,
                StoryCount = 0,
                CreatedAt = DateTime.Now
            });
        }

        var groupedOthers = allStories
            .Where(x => x.Author != CurrentUserName)
            .GroupBy(x => x.Author)
            .Select(g => g.OrderBy(x => x.CreatedAt).Last())
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

        foreach (var story in groupedOthers)
        {
            int storyCount = allStories.Count(x => x.Author == story.Author);

            Stories.Add(new StoryItem
            {
                Id = story.Id,
                IsCurrentUser = false,
                Author = story.Author,
                Caption = story.Caption,
                AvatarImagePath = story.AvatarImagePath,
                StoryImagePath = story.StoryImagePath,
                StoryCount = storyCount,
                CreatedAt = story.CreatedAt
            });
        }
    }

    private async void OnCreatePostClicked(object sender, EventArgs e)
    {
        var page = new CreatePostModalPage(_database, CurrentUserName, CurrentUserAvatar);

        page.PostSaved += (s, post) =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                SocialFeeds.Insert(0, post);
            });
        };

        await Navigation.PushModalAsync(new NavigationPage(page));
    }

    private async void OnCurrentAvatarTapped(object sender, TappedEventArgs e)
    {
        string? avatarPath = await _mediaService.PickAndSaveImageAsync();
        if (string.IsNullOrWhiteSpace(avatarPath))
            return;

        CurrentUserAvatar = avatarPath;
        Preferences.Default.Set(CurrentUserAvatarPreferenceKey, avatarPath);
        await LoadStoriesAsync();
    }

    private async void FeedCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not SocialFeed post)
            return;

        FeedCollection.SelectedItem = null;
        await Navigation.PushAsync(new SocialFeedDetailPage(post, _database));
    }

    private async void StoriesCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not StoryItem storyItem)
            return;

        StoriesCollection.SelectedItem = null;

        if (storyItem.IsCurrentUser && !storyItem.HasStories)
        {
            await AddStoryForCurrentUserAsync();
            return;
        }

        await OpenStoryGroupAsync(storyItem.Author);
    }

    private async void OnAddStoryClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not StoryItem storyItem)
            return;

        if (storyItem.IsCurrentUser)
            await AddStoryForCurrentUserAsync();
    }

    private async Task AddStoryForCurrentUserAsync()
    {
        string? storyImagePath = await _mediaService.PickAndSaveImageAsync();

        if (string.IsNullOrWhiteSpace(storyImagePath))
            return;

        var story = new Story
        {
            Author = CurrentUserName,
            Caption = "",
            StoryImagePath = storyImagePath,
            AvatarImagePath = CurrentUserAvatar,
            CreatedAt = DateTime.Now
        };

        await _database.AddStoryAsync(story);
        await LoadStoriesAsync();
    }

    private async Task OpenStoryGroupAsync(string author)
    {
        _activeStoryGroup = await _database.GetStoriesByAuthorAsync(author);

        if (_activeStoryGroup.Count == 0)
            return;

        _activeStoryIndex = _activeStoryGroup.Count - 1;
        UpdateStoryViewer();
        IsStoryViewerVisible = true;
    }

    private void UpdateStoryViewer()
    {
        if (_activeStoryGroup.Count == 0)
            return;

        var story = _activeStoryGroup[_activeStoryIndex];

        CurrentViewedStoryAuthor = story.Author;
        CurrentViewedStoryCaption = story.Caption;
        CurrentViewedStoryImagePath = story.SafeStoryImagePath;

        CanGoPreviousStory = _activeStoryIndex > 0;
        CanGoNextStory = _activeStoryIndex < _activeStoryGroup.Count - 1;
    }

    private void PreviousStory_Clicked(object sender, EventArgs e)
    {
        if (_activeStoryIndex <= 0)
            return;

        _activeStoryIndex--;
        UpdateStoryViewer();
    }

    private void NextStory_Clicked(object sender, EventArgs e)
    {
        if (_activeStoryIndex >= _activeStoryGroup.Count - 1)
            return;

        _activeStoryIndex++;
        UpdateStoryViewer();
    }

    private void CloseStoryViewer_Clicked(object sender, EventArgs e)
    {
        IsStoryViewerVisible = false;
        _activeStoryGroup.Clear();
        _activeStoryIndex = 0;
    }

    private async void OnReactionClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not SocialFeed post)
            return;

        var page = new ReactionPopup(post.UserReaction);

        page.Disappearing += async (_, _) =>
        {
            if (page.SelectedReaction == null)
                return;

            if (page.SelectedReaction == ReactionType.None)
            {
                if (!string.IsNullOrWhiteSpace(post.UserReaction))
                {
                    post.UserReaction = ReactionType.None;
                    post.ReactionCount = Math.Max(0, post.ReactionCount - 1);
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(post.UserReaction))
                    post.ReactionCount += 1;

                post.UserReaction = page.SelectedReaction;
            }

            await _database.UpdatePostAsync(post);
            await LoadPostsAsync();
        };

        await Navigation.PushModalAsync(new NavigationPage(page));
    }

    private async void OnCommentClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not SocialFeed post)
            return;

        await Navigation.PushModalAsync(
            new NavigationPage(
                new CommentsPopup(_database, post, CurrentUserName, CurrentUserAvatar)));
    }

    private async void OnShareClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not SocialFeed post)
            return;

        post.ShareCount += 1;
        await _database.UpdatePostAsync(post);
        await DisplayAlert("Share", "Post shared successfully.", "OK");
        await LoadPostsAsync();
    }
}