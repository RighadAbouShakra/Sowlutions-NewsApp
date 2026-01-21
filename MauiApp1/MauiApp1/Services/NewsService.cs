using NewsAPP.Models; // Points to the correct Article class
using Newtonsoft.Json;

namespace NewsAPP.Services
{
    public class NewsService
    {
        private const string ApiKey = "b8ff256be5766368286e71627fdf11f5";
        private const string BaseUrl = "https://gnews.io/api/v4/";

        private HttpClient _httpClient;

        // We force it to use NewsAPP.Models.Article to avoid any confusion
        public List<NewsAPP.Models.Article> _articles { get; private set; } = new List<NewsAPP.Models.Article>();

        public NewsService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<Article>> FetchTopNews(int n)
        {
            string url = $"{BaseUrl}top-headlines?token={ApiKey}&lang=en&max={n}";
            var result = await GetRequestAsync(url);

            if (result != null) _articles = result;
            return _articles;
        }

        public async Task<List<Article>> SearchByKeyword(string keyword)
        {
            string url = $"{BaseUrl}search?q={keyword}&token={ApiKey}&lang=en";
            var result = await GetRequestAsync(url);

            if (result != null) _articles = result;
            return _articles;
        }

        // The method is named "FindByTitleOrAuthor"
        public Task<Article?> FindByTitleOrAuthor(string query)
        {
            if (_articles == null || !_articles.Any()) return Task.FromResult<Article?>(null);

            var found = _articles.FirstOrDefault(a =>
                (a.Title != null && a.Title.ToLower().Contains(query.ToLower())) ||
                (a.Author != null && a.Author.ToLower().Contains(query.ToLower())) ||
                (a.Source?.Name != null && a.Source.Name.ToLower().Contains(query.ToLower()))
            );

            return Task.FromResult(found);
        }

        private async Task<List<Article>> GetRequestAsync(string url)
        {
            try
            {
                var response = await _httpClient.GetStringAsync(url);
                var data = JsonConvert.DeserializeObject<NewsResponse>(response);
                return data?.Articles ?? new List<Article>();
            }
            catch
            {
                return new List<Article>();
            }
        }
    }
}