namespace SampleAppV2;

public partial class CreatePostModalPage : ContentPage
{
    private readonly SocialFeedDatabase _database;
    private readonly string _currentUserName;
    private readonly string _currentUserAvatarPath;
    private readonly MediaService _mediaService = new();

    private string? _postImagePath;

    public event EventHandler<SocialFeed>? PostSaved;

    public CreatePostModalPage(SocialFeedDatabase database, string currentUserName, string currentUserAvatarPath)
    {
        InitializeComponent();
        _database = database;
        _currentUserName = currentUserName;
        _currentUserAvatarPath = currentUserAvatarPath;

        VisibilityPicker.SelectedIndex = 0;
        AvatarImage.Source = ImageSource.FromFile(_currentUserAvatarPath);
    }

    private async void ChoosePostPhoto_Clicked(object sender, EventArgs e)
    {
        var path = await _mediaService.PickAndSaveImageAsync();
        if (string.IsNullOrWhiteSpace(path))
            return;

        _postImagePath = path;
        PostPreviewImage.Source = ImageSource.FromFile(path);
        PostPreviewImage.IsVisible = true;
    }

    private async void SavePost_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CaptionEditor.Text))
        {
            await DisplayAlert("Validation", "Caption is required.", "OK");
            return;
        }

        var post = new SocialFeed
        {
            Author = _currentUserName,
            Caption = CaptionEditor.Text.Trim(), 
            PublishedDateTime = DateTime.Now,
            Visibility = VisibilityPicker.SelectedItem?.ToString() ?? "Public",
            AvatarImagePath = _currentUserAvatarPath,
            PostImagePath = _postImagePath,
            CommentCount = 0,
            ShareCount = 0,
            ReactionCount = 0,
            UserReaction = ReactionType.None
        };

        await _database.AddPostAsync(post);
        PostSaved?.Invoke(this, post);
        await Navigation.PopModalAsync();
    }

    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}