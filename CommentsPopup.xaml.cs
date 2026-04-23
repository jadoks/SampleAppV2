namespace SampleAppV2;

public partial class CommentsPopup : ContentPage
{
    private readonly SocialFeedDatabase _database;
    private readonly SocialFeed _post;
    private readonly string _currentUserName;
    private readonly string _currentUserAvatarPath;

    public CommentsPopup(
        SocialFeedDatabase database,
        SocialFeed post,
        string currentUserName,
        string currentUserAvatarPath)
    {
        InitializeComponent();
        _database = database;
        _post = post;
        _currentUserName = currentUserName;
        _currentUserAvatarPath = currentUserAvatarPath;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCommentsAsync();
    }

    private async Task LoadCommentsAsync()
    {
        var comments = await _database.GetCommentsByPostIdAsync(_post.Id);
        CommentsCollection.ItemsSource = comments;
    }

    private async void Close_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    private async void Send_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CommentEditor.Text))
            return;

        var comment = new Comment
        {
            PostId = _post.Id,
            Author = _currentUserName,
            Message = CommentEditor.Text.Trim(),
            CreatedAt = DateTime.Now,
            AvatarImagePath = _currentUserAvatarPath
        };

        await _database.AddCommentAsync(comment);

        _post.CommentCount += 1;
        await _database.UpdatePostAsync(_post);

        CommentEditor.Text = string.Empty;
        await LoadCommentsAsync();
    }
}