using NewsAPP.Services;

namespace NewsAPP
{
    public partial class MainPage : ContentPage
    {
        private NewsService _newsService;

        public MainPage()
        {
            InitializeComponent();
            _newsService = new NewsService();
        }

        private async void OnFetchClicked(object sender, EventArgs e)
        {
            // Explicitly verify we use the Model Article
            List<NewsAPP.Models.Article> articles = await _newsService.FetchTopNews(10);
            NewsList.ItemsSource = articles;
        }

        private async void OnSearchClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchEntry.Text)) return;

            List<NewsAPP.Models.Article> articles = await _newsService.SearchByKeyword(SearchEntry.Text);
            NewsList.ItemsSource = articles;
        }

        private async void OnFindClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FindEntry.Text)) return;

            // FIX: Ensure we call "FindByTitleOrAuthor" which matches the Service
            NewsAPP.Models.Article? article = await _newsService.FindByTitleOrAuthor(FindEntry.Text);

            if (article != null)
            {
                // FIX: Explicit list creation to avoid conversion errors
                var list = new List<NewsAPP.Models.Article>();
                list.Add(article);
                NewsList.ItemsSource = list;
            }
            else
            {
                // FIX: Use DisplayAlertAsync
                await DisplayAlert("Not Found", "No article matches.", "OK");
            }
        }
    }
}