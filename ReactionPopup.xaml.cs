namespace SampleAppV2;

public partial class ReactionPopup : ContentPage
{
    public string? SelectedReaction { get; private set; }

    public ReactionPopup(string currentReaction)
    {
        InitializeComponent();
        RemoveButton.IsVisible = !string.IsNullOrWhiteSpace(currentReaction);
    }

    private async void Reaction_Clicked(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            SelectedReaction = button.Text;
            await Navigation.PopModalAsync();
        }
    }

    private async void Remove_Clicked(object sender, EventArgs e)
    {
        SelectedReaction = ReactionType.None;
        await Navigation.PopModalAsync();
    }

    private async void Close_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}