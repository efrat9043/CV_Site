using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace CV_Site.Service
{
    public class GitHubService: IGitHubService
    {

        private readonly GitHubClient _client;
        private readonly GitHubIntegrationOptions _options;

        public GitHubService(IOptions<GitHubIntegrationOptions> options)
        {
            _options = options.Value;
            _client = new GitHubClient(new ProductHeaderValue("CV-Site"))
            {
                Credentials = new Credentials(_options.Token)
            };
        }
            public async Task<List<RepositoryInfo>> GetPortfolioAsync()
            {
            var repos = await _client.Repository.GetAllForUser(_options.UserName);
            var result = new List<RepositoryInfo>();

            foreach (var repo in repos)
            {
                result.Add(new RepositoryInfo
                {
                    Name = repo.Name,
                    Languages = await GetLanguagesAsync(repo.Owner.Login, repo.Name),
                    LastCommitDate = (await GetLastCommitAsync(repo.Owner.Login, repo.Name))?.Commit.Author.Date,
                    LastCommitMessage = (await GetLastCommitAsync(repo.Owner.Login, repo.Name))?.Commit.Message,
                    Stars = repo.StargazersCount,
                    PullRequestsCount = await GetPullRequestsCountAsync(repo.Owner.Login, repo.Name),
                    HtmlUrl = repo.HtmlUrl,
                    Homepage = repo.Homepage
                });
            }

            return result;
        }

        private async Task<List<string>> GetLanguagesAsync(string owner, string name)
        {
            var languages = await _client.Repository.GetAllLanguages(owner, name);
            return languages.Select(l => l.Name).ToList();
        }

        private async Task<GitHubCommit?> GetLastCommitAsync(string owner, string name)
        {
            try
            {
                var commits = await _client.Repository.Commit.GetAll(owner, name,
                    new ApiOptions { PageSize = 1, PageCount = 1 });
                return commits.FirstOrDefault();
            }
            catch (ApiException)
            {
                
                return null;
            }
        }

        private async Task<int> GetPullRequestsCountAsync(string owner, string name)
        {
            var prs = await _client.PullRequest.GetAllForRepository(owner, name,
                new PullRequestRequest { State = ItemStateFilter.All });
            return prs.Count;
        }

        public async Task<List<RepositoryInfo>> SearchRepositoriesAsync(string? repoName, string? language, string? userName)
        {
            
            if (string.IsNullOrWhiteSpace(repoName) &&
                string.IsNullOrWhiteSpace(language) &&
                string.IsNullOrWhiteSpace(userName))
            {
                return new List<RepositoryInfo>();
            }

            var request = new SearchRepositoriesRequest(repoName ?? "");

            if (!string.IsNullOrWhiteSpace(userName))
                request.User = userName;

            if (!string.IsNullOrWhiteSpace(language) &&
                Enum.TryParse<Language>(language, true, out var lang))
                request.Language = lang;

            var result = await _client.Search.SearchRepo(request);

            return result.Items.Select(repo => new RepositoryInfo
            {
                Name = repo.Name,
                Languages = repo.Language != null ? new List<string> { repo.Language } : new List<string>(),
                Stars = repo.StargazersCount,
                HtmlUrl = repo.HtmlUrl,
                Homepage = repo.Homepage
            }).ToList();
        }
    }


    
}
