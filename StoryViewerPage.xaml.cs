namespace SampleAppV2;

public partial class StoryViewerPage : ContentPage
{
    public StoryViewerPage()
    {
        InitializeComponent();
    }

    public StoryViewerPage(Story story)
    {
        InitializeComponent();
        BindingContext = story;
    }
}