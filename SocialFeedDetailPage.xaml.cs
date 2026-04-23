using System.Collections.ObjectModel;

namespace SampleAppV2;

public partial class SocialFeedDetailPage : ContentPage
{
    private readonly SocialFeedDatabase _database;

    private const string CurrentUserName = "Jade Lisondra";
    private const string CurrentUserAvatarPreferenceKey = "CurrentUserAvatarPath";

    public SocialFeed SelectedPost { get; set; }

    public ObservableCollection<Comment> Comments { get; set; } = new();

    private bool _isCommentEmpty;
    public bool IsCommentEmpty
    {
        get => _isCommentEmpty;
        set
        {
            _isCommentEmpty = value;
            OnPropertyChanged();
        }
    }

    public SocialFeedDetailPage(SocialFeed post, SocialFeedDatabase database)
    {
        InitializeComponent();

        _database = database;
        SelectedPost = post;

        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCommentsAsync();
    }

    private async Task LoadCommentsAsync()
    {
        var comments = await _database.GetCommentsByPostIdAsync(SelectedPost.Id);

        Comments.Clear();
        foreach (var comment in comments)
            Comments.Add(comment);

        IsCommentEmpty = Comments.Count == 0;
    }

    private async void PostComment_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CommentEditor.Text))
        {
            await DisplayAlert("Validation", "Comment cannot be empty.", "OK");
            return;
        }

        string currentUserAvatar = Preferences.Default.Get(CurrentUserAvatarPreferenceKey, "gwapo.jpg");

        var comment = new Comment
        {
            PostId = SelectedPost.Id,
            Author = CurrentUserName,
            Message = CommentEditor.Text.Trim(),
            CreatedAt = DateTime.Now,
            AvatarImagePath = currentUserAvatar
        };

        await _database.AddCommentAsync(comment);

        SelectedPost.CommentCount += 1;
        await _database.UpdatePostAsync(SelectedPost);

        CommentEditor.Text = string.Empty;

        OnPropertyChanged(nameof(SelectedPost));
        await LoadCommentsAsync();
    }

    private void OnAddCommentTapped(object sender, EventArgs e)
    {
        CommentEditor.Focus();
    }

    private async void OnReactionClicked(object sender, EventArgs e)
    {
        var page = new ReactionPopup(SelectedPost.UserReaction);

        page.Disappearing += async (_, _) =>
        {
            if (page.SelectedReaction == null)
                return;

            if (page.SelectedReaction == ReactionType.None)
            {
                if (!string.IsNullOrWhiteSpace(SelectedPost.UserReaction))
                {
                    SelectedPost.UserReaction = ReactionType.None;
                    SelectedPost.ReactionCount = Math.Max(0, SelectedPost.ReactionCount - 1);
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(SelectedPost.UserReaction))
                    SelectedPost.ReactionCount += 1;

                SelectedPost.UserReaction = page.SelectedReaction;
            }

            await _database.UpdatePostAsync(SelectedPost);
            OnPropertyChanged(nameof(SelectedPost));
        };

        await Navigation.PushModalAsync(new NavigationPage(page));
    }

    private async void OnShareClicked(object sender, EventArgs e)
    {
        SelectedPost.ShareCount += 1;
        await _database.UpdatePostAsync(SelectedPost);
        OnPropertyChanged(nameof(SelectedPost));

        string shareText =
            $"{SelectedPost.Author} posted:\n\n" +
            $"{SelectedPost.Caption}\n\n" +
            $"Visibility: {SelectedPost.Visibility}\n" +
            $"Reactions: {SelectedPost.ReactionCount}, Comments: {SelectedPost.CommentCount}, Shares: {SelectedPost.ShareCount}";

        if (!string.IsNullOrWhiteSpace(SelectedPost.PostImagePath) && File.Exists(SelectedPost.PostImagePath))
        {
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Share Post",
                File = new ShareFile(SelectedPost.PostImagePath)
            });
        }
        else
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Title = "Share Post",
                Text = shareText
            });
        }
    }
}