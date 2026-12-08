using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CV_Site.Service
{
    public interface IGitHubService
    {
        Task<List<RepositoryInfo>> GetPortfolioAsync();

        Task<List<RepositoryInfo>> SearchRepositoriesAsync(string? repoName, string? language, string? userName);

    }
}
