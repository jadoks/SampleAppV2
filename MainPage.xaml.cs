namespace SampleAppV2
{
    public partial class MainPage : ContentPage
    {
        private readonly SocialFeedDatabase _database;

        public List<Item> Items { get; set; }

        public MainPage(SocialFeedDatabase database)
        {
            InitializeComponent();
            _database = database;

            Items = new List<Item>
            {
                new Item { Name = "Item 1", Description = "Description 1"},
                new Item { Name = "Item 2", Description = "Description 1"},
                new Item { Name = "Item 3", Description = "Description 1"},
                new Item { Name = "Item 4", Description = "Description 1"},
                new Item { Name = "Item 5", Description = "Description 1"},
                new Item { Name = "Item 6", Description = "Description 1"},
                new Item { Name = "Item 7", Description = "Description 1"}
            };

            BindingContext = this;
        }

        private async void OnScrollableClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ScrollablePage());
        }

        private async void OnListViewClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ListViewPage());
        }

        private async void OnCollectionViewClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CollectionViewPage());
        }

        private async void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = e.CurrentSelection.FirstOrDefault() as Item;

            if (selectedItem != null)
            {
                await Navigation.PushAsync(new DetailPage(selectedItem));
            }
        }

        private async void Button_Clicked_1(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SocialFeedPage(_database));
        }
    }
}