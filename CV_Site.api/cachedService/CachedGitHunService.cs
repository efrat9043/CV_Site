using CV_Site.Service;
using Microsoft.Extensions.Caching.Memory;

namespace CV_Site.api.cachedService
{
    public class CachedGitHunService : IGitHubService
    {
        private readonly IGitHubService _gitHubService;
        private readonly IMemoryCache _cache;
        private const string PortfolioCacheKey = "portfolio";

        public CachedGitHunService(IGitHubService gitHubService, IMemoryCache cache)
        {
            _gitHubService = gitHubService;
            _cache = cache;
        }
        public async Task<List<RepositoryInfo>> GetPortfolioAsync()
        {
            // אם הנתונים כבר ב-Cache, מחזירים אותם בלי לפנות ל-GitHub
            if (_cache.TryGetValue(PortfolioCacheKey, out List<RepositoryInfo>? portfolio))
                return portfolio!;

            // אחרת מביאים מ-GitHub ושומרים ב-Cache
            portfolio = await _gitHubService.GetPortfolioAsync();

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(30))   
                .SetSlidingExpiration(TimeSpan.FromMinutes(10));   

            _cache.Set(PortfolioCacheKey, portfolio, cacheOptions);

            return portfolio;
        }

        public Task<List<RepositoryInfo>> SearchRepositoriesAsync(string? repoName, string? language, string? userName)
        {
           
            return _gitHubService.SearchRepositoriesAsync(repoName, language, userName);
        }

    }
}
